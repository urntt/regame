using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private ChimeStand chime;
        private Chime readingBell, wantedBell;
        private bool guidingSong, atNavigator;
        private Region SongRegion => game.SongComplete ? Region.Harbor : WindChimes.Island(wantedBell);

        private Chime? NextBell(Region here)
        {
            Chime? first = null;
            foreach (Chime id in WindChimes.All)
            {
                if (game.HasChime(id)) continue;
                if (WindChimes.Island(id) == here) return id;
                first ??= id;
            }
            return first;
        }

        private void PlayNote(Chime id) => sounds.Sound(Cue.Bell,1,0,SoundDesign.BellPitch(id));

        private void RingBell(ChimeStand stand)
        {
            Result result = game.Ring(stand.Id,level.Zone);
            if (result != Result.Ok && result != Result.AlreadyOwned) return;
            stand.Light(true);
            PlayNote(stand.Id);
            fx.Pulse(stand.Root.position+Y(.35f),Aqua,2.3f,.67f);
            fx.Scatter(stand.Target,Gold,25,1.11f,1);
            if (result != Result.Ok) return;

            Notice(Icon.Chime,BellName(stand.Id)+"   "+SongProgress,Sea);
            if (game.SongComplete)
                Notify(T("旋律已完整   ·   回晚霞港找弥拉","Song complete   ·   Find Mira in Emberport"),Honey,5);
            else if (game.ChimeCount == 1)
                Notify(T($"风铃记录已开启   ·   按 {Hot(Bind.Chimes)} 查看线索",$"Wind chimes   ·   Press {Hot(Bind.Chimes)} for clues"),Honey,5);
            if (guidingSong && game.HasChime(wantedBell)) wantedBell = NextBell(level.Zone) ?? stand.Id;
            readingBell = wantedBell;
            profiles.Flush(Now);
        }

        private void GuideSong()
        {
            if (page != Page.Journal || journalTab != 4 || game.HasRay) return;
            waypoint = null;
            if (guidingSong && (wantedBell == readingBell || game.SongComplete)) guidingSong = false;
            else
            {
                tracking = null;
                guidingSong = true;
                wantedBell = game.HasChime(readingBell) ? NextBell(level.Zone) ?? readingBell : readingBell;
            }
            Go(Page.Play);
        }

        private void Companion()
        {
            if (page != Page.Journal || journalTab != 4 || !game.SongComplete) return;
            bool first = !game.HasRay;
            if (first && (!atNavigator || !level.Navigator || level.Zone != Region.Harbor)) return;
            Result result = first ? game.WelcomeRay() : game.ToggleRay();
            if (result != Result.Ok) { Notify(Reason(result),Sunset); return; }
            guidingSong = false;
            profiles.Flush(Now);
            Go(Page.Play);
            if (first)
            {
                sounds.Sound(Cue.Melody);
                fx.Scatter(hero.Head+hero.Facing,Gold,34,1.36f,1);
                Notify(T($"小满加入了旅程   ·   {Hot(Bind.View)} 切换视角看看它",$"Pip joins you   ·   Switch to third person with {Hot(Bind.View)}"),Honey,5);
            }
            else Notify(game.RayFollowing ? T("小满飞回来了","Pip is back") : T("小满在云层里歇息","Pip is resting in the clouds"),Sea);
        }
    }
}
