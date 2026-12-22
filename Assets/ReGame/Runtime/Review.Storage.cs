#if REGAME_QA
using System;
using System.Collections;
using System.IO;
using System.Threading;
using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private IEnumerator StorageReview()
        {
            string slot = Path.Combine(reviewIslands,"Island-1");
            string file = Path.Combine(slot,"island.json");
            string gate = slot+".lock";
            Require(profiles.Active == 0 && File.Exists(file) && File.Exists(gate),"isolated review island");
            int failed = 0;
            for (int i = 0; i < 420; i++)
            {
                game.Gather(i%2 == 0 ? Item.Wood : Item.Stone);
                if (!profiles.Flush(Now)) failed++;
                if (i%16 == 0) yield return null;
            }
            Require(failed == 0,"save 420 consecutive revisions under normal conditions");
            game.Gather(Item.Iron);
            // A second file handle holds the exact same gate as another game process.
            using (var gateHandle = new FileStream(gate,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            {
                var release = new Thread(() => { Thread.Sleep(5); gateHandle.Dispose(); });
                release.Start();
                bool saved = profiles.Flush(Now);
                release.Join();
                Require(saved && !profiles.Failed,"recover during a brief sharing violation");
            }
            Profile OnDisk() => JsonUtility.FromJson<Profile>(File.ReadAllText(file));
            Require(OnDisk().Bag[(int)Item.Iron] == game.Bag(Item.Iron),"commit once after a brief lock");
            int previous = game.Bag(Item.Berry);
            game.Gather(Item.Berry);
            int expected = game.Bag(Item.Berry);
            expectedStorageBlock = true;
            using (new FileStream(gate,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            {
                Back();
                Require(page == Page.Pause && profiles.Failed && OnDisk().Bag[(int)Item.Berry] == previous,
                    "permanent lock keeps prior save and warns the player");
                Dispatch(ActionId.ReturnToTitle);
                Require(page == Page.Pause && game != null && game.Bag(Item.Berry) == expected,
                    "blocked close retains unsaved progress");
                yield return Snap("blocked");
            }
            expectedStorageBlock = false;
            profiles.Tick(Now+3);
            Require(!profiles.Failed && OnDisk().Bag[(int)Item.Berry] == expected,"automatically retry after release");
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Begin);
            Require(game.Bag(Item.Berry) == expected,"restore exactly one berry harvest");
            Back();

            var other = new IslandStore(slot,p => JsonUtility.ToJson(p),JsonUtility.FromJson<Profile>);
            Require(other.Load(out var fresh) == LoadState.Ready,"load parallel save");
            var visitor = new Adventure(fresh);
            visitor.Gather(Item.Crystal);
            other.Save(visitor.Snapshot(Now));
            byte[] alternate = File.ReadAllBytes(file);
            expectedStorageBlock = true;
            Dispatch(ActionId.ReturnToTitle);
            profiles.Tick(Now+90);
            Require(profiles.Failed && game != null && page == Page.Pause &&
                alternate.AsSpan().SequenceEqual(File.ReadAllBytes(file)),"never overwrite another session");
            expectedStorageBlock = false;
            Require(profiles.ChangedElsewhere && profiles.Spare == 1,"distinguish conflicting writes from temporary locks");
            yield return Snap("conflict");
            string next = Path.Combine(reviewIslands,"Island-2");
            var second = new IslandStore(next,p => JsonUtility.ToJson(p),JsonUtility.FromJson<Profile>);
            Require(second.Load(out _) == LoadState.Empty,"reserve an empty slot in another session");
            second.Save(new Adventure(Now).Snapshot(Now));
            yield return Click(new ActionKey(ActionId.SaveCopy,1));
            Require(profiles.Active == 0 && profiles.Failed && profiles.Spare == 2 &&
                second.Load(out var occupied) == LoadState.Ready && occupied.Bag[(int)Item.Wood] == 0,
                "never overwrite a slot filled while paused");
            Dispatch(new ActionKey(ActionId.Language,1));
            Require(En,"switch language on the recovery panel");
            yield return Snap("conflict-en");
            yield return Click(new ActionKey(ActionId.SaveCopy,2));
            Require(profiles.Active == 2 && game != null && game.Bag(Item.Berry) == expected &&
                !profiles.Failed && alternate.AsSpan().SequenceEqual(File.ReadAllBytes(file)),
                "continue in an empty slot without overwriting either island");
            int wood = game.Bag(Item.Wood);
            yield return Snap("switched");
            yield return Click(ActionId.ReturnToTitle);
            yield return Click(ActionId.Slots);
            yield return Click(new ActionKey(ActionId.EnterSlot,2));
            Require(game.Bag(Item.Wood) == wood && game.Bag(Item.Crystal) == 0,"resume the new copy independently");
            string last = Path.Combine(reviewIslands,"Island-3.lock");
            expectedStorageBlock = true;
            using (new FileStream(last,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            {
                Back();
                yield return Snap("full");
                Require(profiles.Failed && profiles.Spare == -1 && !ui.PositionOf(new ActionKey(ActionId.SaveCopy,-1),out _),
                    "disabled copy when all three slots are in use");
                yield return Click(ActionId.Quit);
                yield return null;
                Require(!ui.PositionOf(ActionId.ConfirmQuit,out _) &&
                    ui.PositionOf(new ActionKey(ActionId.ConfirmQuit,1),out _),
                    "unsaved quit requires a distinct confirmation");
                yield return Click(ActionId.Back);
            }
            expectedStorageBlock = false;
            yield return Click(ActionId.RetrySave);
            Require(!profiles.Failed && profiles.Active == 2,"manual retry after releasing the lock");
        }
    }
}
#endif
