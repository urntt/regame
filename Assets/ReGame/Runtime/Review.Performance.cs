#if REGAME_QA
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using ReGame.Core;
using UnityEngine;
using static ReGame.Art;
using Clock = System.Diagnostics.Stopwatch;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private readonly List<string> timings = new List<string>();
        private double lastUiMs;
        private static readonly CultureInfo Numbers = CultureInfo.InvariantCulture;

        private void Metric(FormattableString value)
        {
            string text = value.ToString(Numbers);
            timings.Add(text);
            Debug.Log("ReGame: metric "+text);
        }

        private IEnumerator LetteringReview()
        {
            Require(ui.Han && !En && ui.Prepared > 0 && ui.Prepared < interfaceCharacters.Length,
                "prepare characters progressively");
            yield return Click(ActionId.Language);
            for (int i = 0; i < 50; i++) yield return null;
            int prepared = ui.Prepared;
            for (int i = 0; i < 12; i++) yield return null;
            Require(En && ui.Prepared == prepared && prepared < interfaceCharacters.Length,
                "suspend Chinese preloading in English");
            yield return Click(ActionId.Language);
            int frames = 0;
            double maximum = 0;
            while (ui.Prepared < interfaceCharacters.Length && frames < 1800)
            {
                yield return null;
                if (!ui.PositionOf(ActionId.Begin,out _))
                    throw new InvalidOperationException("The start button disappeared while preparing text.");
                maximum = Math.Max(lastUiMs,maximum);
                frames++;
            }
            Require(!En && ui.Prepared == interfaceCharacters.Length,"finish preparing the available character set");
            Metric($"glyphs={ui.Prepared} start={prepared} frames={frames} warm_max_ms={maximum:F2}");
            yield return Click(ActionId.Begin);
            Ticks(30);
            yield return null;
            Metric($"first_hud_ms={lastUiMs:F2}");
            OpenMap();
            yield return null;
            Metric($"first_map_ms={lastUiMs:F2}");
            yield return Snap("map");
            Back();
            OpenJournal(0);
            yield return null;
            Metric($"first_journal_ms={lastUiMs:F2}");
            yield return Snap("bag");
            Back();
            yield return TrialReview();
        }

        private void BenchmarkTown()
        {
            Supply();
            for (int i = 0; i < 110; i++)
            {
                game.Gather(Item.Wood);
                game.Gather(Item.Stone);
            }
            for (int i = 0; i < 14; i++)
            {
                game.Gather(Item.Berry);
                game.Loot(Beast.Moss,out _,out _,out _);
            }
            game.Loot(Beast.Guard,out _,out _,out _);
            game.Loot(Beast.Warden,out _,out _,out _,new VaultFinish(false,6000));
            int index = 0;
            void Install(Piece piece, int x, int z, int face = 0)
            {
                var fixture = new Structure(piece,x,z,face,(Finish)(index%Rules.Finishes.Count));
                Result state = game.Place(fixture,Now,out var placed);
                if (state != Result.Ok) throw new InvalidOperationException($"Load fixture {piece} at {x},{z}: {state}");
                level.Install(game,placed);
            }
            for (int x = -4; x <= 4; x += 2)
            for (int z = -3; z <= 3; z += 2)
            {
                if (x == 0) continue;
                int door = x < 0 ? 1 : 3;
                Install(Piece.Floor,x,z);
                for (int side = 0; side < 4; side++)
                    Install(side == door ? Piece.Door : Piece.Wall,x,z,side);
                Install(Piece.Roof,x,z,door);
                Install(Piece.Lantern,x,z);
                index++;
            }
            Install(Piece.Forester,-1,4);
            Install(Piece.Driller,-1,-4);
            Install(Piece.Gardener,1,4);
            Install(Piece.Gardener,1,-4);
            Install(Piece.Bench,-1,0);
            Install(Piece.Chest,1,0);
            level.ClearPlots(game);
            RefreshStats();
            notices.Clear();
            Travel(Region.Home);
            Require(game.Buildings.Count == 118 && level.Houses.Count == game.Buildings.Count,
                "16 cottages, 16 lamps, four helpers, two stations");
            foreach (var id in new[] { Recipe.IronBlade,Recipe.IronCoat,Recipe.WindBlade,Recipe.WindCoat })
                Require(game.Craft(id) == Result.Ok,"prepare "+id);
            for (int i = 0; i < 10; i++) game.Craft(Recipe.Tonic);
            OutfitChanged();
            life.Restore();
        }

        private static float ManagedMiB => GC.GetTotalMemory(false)/1048576f;

        private IEnumerator Measure(string name, bool trial)
        {
            var samples = new double[trial ? 12000 : 720];
            int frames = 0, slow = 0, stalls = 0;
            int renderedBefore = rendered, beforeGc = GC.CollectionCount(0);
            double total = 0;
            double peakInputMs = 0, lastInputMs = 0, peakUiMs = 0;
            long previous = Clock.GetTimestamp();
            float turn = 0;
            while (frames < samples.Length && page == Page.Play)
            {
                float dt = Mathf.Min(MaximumStep,Time.unscaledDeltaTime);
                PlayerInput frame;
                if (trial)
                {
                    frame = encounter.Wave == 0 ? new PlayerInput { Move = Vector2.up } :
                        Duel(encounter.Nearest(hero.Position));
                }
                else
                {
                    turn += dt;
                    frame = new PlayerInput
                    {
                        Look = new Vector2(52*dt,Mathf.Sin(turn*3)*dt*19)/hero.Sensitivity,
                        Rotate = frames%96 == 0
                    };
                }
                profiles.Tick(Now);
                Step(frame,dt);
                lastInputMs = (Clock.GetTimestamp()-previous)*1000d/Clock.Frequency;
                peakInputMs = Math.Max(peakInputMs,lastInputMs);
                yield return null;
                long stamp = Clock.GetTimestamp();
                peakUiMs = Math.Max(peakUiMs,lastUiMs);
                double ms = (stamp-previous)*1000d/Clock.Frequency;
                previous = stamp;
                total += ms;
                if (ms > 1000d/60) slow++;
                if (ms > 1000d/30) stalls++;
                samples[frames++] = ms;
            }
            int gcs = GC.CollectionCount(0)-beforeGc;
            int draws = rendered-renderedBefore;
            if (frames == 0) throw new InvalidOperationException("No timing samples.");
            var csv = new StringBuilder("frame,interval_ms\n");
            for (int i = 0; i < frames; i++)
                csv.Append(i+1).Append(',').Append(samples[i].ToString("F4",Numbers)).Append('\n');
            File.WriteAllText(Path.Combine(reviewFolder,name+".csv"),csv.ToString());
            Array.Sort(samples,0,frames);
            double P(double fraction) => samples[(int)Math.Ceiling(frames*fraction)-1];
            Metric($"{name} frames={frames} rendered={draws} fps={frames*1000/total:F1} p50_ms={P(.5):F2} p95_ms={P(.95):F2} p99_ms={P(.99):F2} max_ms={P(1):F2} over_16ms67={slow} over_33ms33={stalls} collections={gcs} managed_mib={ManagedMiB:F1}");
            Require(draws >= frames-1 && frames >= 180,"sample actual frames "+name);
            Metric($"{name} peak_simulation_ms={peakInputMs:F2} last_simulation_ms={lastInputMs:F2} peak_ui_ms={peakUiMs:F2} last_ui_ms={lastUiMs:F2}");
        }

        private IEnumerator MeshCycles()
        {
            Wield(Tool.Sword);
            hero.Third = false;
            Ticks(12);
            for (int i = 0; i < 10; i++) yield return null;
            int homeMeshes = level.Root.GetComponentsInChildren<RuntimeMesh>(true).Length;
            int active = GetComponentsInChildren<RuntimeMesh>().Length;
            foreach (var island in new[] { Region.Harbor,Region.Wilds,Region.Vault })
            {
                long stamp = Clock.GetTimestamp();
                Travel(island);
                double away = (Clock.GetTimestamp()-stamp)*1000d/Clock.Frequency;
                for (int i = 0; i < 9; i++) yield return null;
                stamp = Clock.GetTimestamp();
                Travel(Region.Home);
                double home = (Clock.GetTimestamp()-stamp)*1000d/Clock.Frequency;
                Ticks(12);
                for (int i = 0; i < 14; i++) yield return null;
                Metric($"first={island} travel_ms={away:F2} home_ms={home:F2} managed_mib={ManagedMiB:F1}");
            }
            int initial = Resources.FindObjectsOfTypeAll<Mesh>().Length;
            int owned = GetComponentsInChildren<RuntimeMesh>(true).Length;
            Metric($"start meshes={initial} owned={owned} managed_mib={ManagedMiB:F1}");
            foreach (var island in new[] { Region.Harbor,Region.Wilds,Region.Vault,Region.Harbor,Region.Wilds,Region.Vault })
            {
                for (int i = 1; i <= 30; i++)
                {
                    Wield((Tool)(i%3));
                    if (i%3 == 0) yield return null;
                }
                long stamp = Clock.GetTimestamp();
                Travel(island);
                double away = (Clock.GetTimestamp()-stamp)*1000d/Clock.Frequency;
                for (int i = 0; i < 9; i++) yield return null;
                stamp = Clock.GetTimestamp();
                Travel(Region.Home);
                double home = (Clock.GetTimestamp()-stamp)*1000d/Clock.Frequency;
                Ticks(12);
                for (int i = 0; i < 14; i++) yield return null;
                int count = Resources.FindObjectsOfTypeAll<Mesh>().Length;
                int live = GetComponentsInChildren<RuntimeMesh>(true).Length;
                int tools = 0;
                foreach (Mesh mesh in Resources.FindObjectsOfTypeAll<Mesh>()) if (mesh.name == "Weapon") tools++;
                Metric($"trip={island} travel_ms={away:F2} home_ms={home:F2} meshes={count} owned={live} tools={tools} managed_mib={ManagedMiB:F1}");
                Require(count == initial && live == owned && tools == 1 &&
                    level.Root.GetComponentsInChildren<RuntimeMesh>(true).Length == homeMeshes &&
                    GetComponentsInChildren<RuntimeMesh>().Length == active,"reclaim geometry after "+island);
            }
        }

        private IEnumerator PerformanceReview()
        {
            Application.targetFrameRate = TargetFrameRate;
            rolls = new System.Random(217);
            Metric($"Unity={Application.unityVersion} quality={prefs.Quality} target={Application.targetFrameRate} vsync={QualitySettings.vSyncCount} window={Screen.width}x{Screen.height} gpu={SystemInfo.graphicsDeviceName} api={SystemInfo.graphicsDeviceType} cpu={SystemInfo.processorType} ram_mib={SystemInfo.systemMemorySize}");
            BenchmarkTown();
            worldClock = DayAt(2);
            hero.Third = false;
            hero.Warp(V(0,0,-9),14,7);
            Ticks(24);
            Simulate(new PlayerInput { Build = true });
            Ticks(7,new PlayerInput { Slot = 3 });
            for (int i = 0; i < 85; i++) yield return null;
            Require(building && preview != null && sky.Night,"night build preview");
            yield return Snap("town");
            for (int i = 0; i < 24; i++) yield return null;
            yield return Measure("building",false);
            BuildMode(false);
            yield return MeshCycles();
            Travel(Region.Vault,true);
            hero.Third = true;
            life.Restore();
            Ticks(60);
            for (int i = 0; i < 60; i++) yield return null;
            yield return Measure("eclipse",true);
            Require(page == Page.Victory && game.Clears(true) == 1,"timed fight reaches victory");
            yield return Snap("end");
            File.WriteAllLines(Path.Combine(reviewFolder,"timings.txt"),timings);
        }
    }
}
#endif
