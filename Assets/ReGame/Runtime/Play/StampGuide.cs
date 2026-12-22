using ReGame.Core;
using static ReGame.Interface;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private Stamp readingStamp;
        private int passportRevision;
        private readonly bool[] seenStamps = new bool[Passport.All.Count];
        private Region? stampZone;
        private Landmark stampLandmark;

        private void ResetPassport()
        {
            stampZone = null;
            readingStamp = Stamp.Hearth;
            passportRevision = game.Revision;
            bool found = false;
            foreach (var stamp in Passport.All)
            {
                seenStamps[(int)stamp] = game.Progress(stamp).Earned;
                if (found || seenStamps[(int)stamp]) continue;
                readingStamp = stamp;
                found = true;
            }
        }

        // Catch rewards earned on any screen once the player returns to the island.
        private void CheckStamps()
        {
            if (passportRevision == game.Revision) return;
            passportRevision = game.Revision;
            for (int i = 0; i < seenStamps.Length; i++)
            {
                var stamp = (Stamp)i;
                if (seenStamps[i] || !game.Progress(stamp).Earned) continue;
                seenStamps[i] = true;
                readingStamp = stamp;
                Notice(StampIcon(stamp),T("印章   ","Stamp   ")+StampName(stamp)+$"    ·   {Hot(Bind.Journey)}  6",Honey);
                sounds.Sound(Cue.Melody,.57f);
            }
        }

        private void StampRoute(Region zone, Landmark target, bool eclipse = false)
        {
            if (level.Zone == zone)
            {
                PlaceStampMarker(target);
                Go(Page.Play);
                return;
            }
            OpenMap();
            stampLandmark = target;
            stampZone = destination = zone;
            chartEclipse = eclipse;
        }

        private void PlaceStampMarker(Landmark target)
        {
            foreach (var mark in ChartPoint.Inspect(level,encounter))
            {
                if (mark.Kind != target || target == Landmark.Facility && mark.Facility.Kind != Piece.Bench) continue;
                SetMark(mark);
                break;
            }
        }

        private void ReadGoal(Goal goal)
        {
            OpenJournal(3);
            reading = goal;
        }

        private void FollowStamp()
        {
            switch (readingStamp)
            {
                case Stamp.Hearth: ReadGoal(game.Done(Goal.Bench) ? Goal.Roof : Goal.Bench); break;
                case Stamp.Helpers: ReadGoal(game.Done(Goal.Helper) ? Goal.Collect : Goal.Helper); break;
                case Stamp.Journey: OpenJournal(3); break;
                case Stamp.Skills: OpenJournal(2); break;
                case Stamp.Chimes: OpenJournal(4); break;
                case Stamp.Festival:
                    if (!game.Repaired(ClockSite.Tower)) StampRoute(Region.Harbor,Landmark.Clock);
                    else if (!game.Repaired(ClockSite.Camp)) StampRoute(Region.Wilds,Landmark.Camp);
                    else if (!game.Repaired(ClockSite.Quarry)) StampRoute(Region.Wilds,Landmark.Mine);
                    else StampRoute(Region.Harbor,Landmark.Clock);
                    break;
                case Stamp.Courier: StampRoute(Region.Harbor,Landmark.School); break;
                case Stamp.Beacon:
                case Stamp.Freight:
                    if (game.VaultCleared) StampRoute(Region.Home,Landmark.Beacon);
                    else VaultGuide();
                    break;
                case Stamp.Forge:
                    if (game.Exists(Piece.Bench)) StampRoute(Region.Home,Landmark.Facility);
                    else ReadGoal(Goal.Bench);
                    break;
                case Stamp.Treasures:
                case Stamp.Eclipse: VaultGuide(); break;
            }
        }

        private void VaultGuide()
        {
            if (!game.VaultOpen) StampRoute(Region.Wilds,Landmark.Ruins);
            else if (level.Zone == Region.Vault) ReadGoal(Goal.Vault);
            else StampRoute(Region.Vault,Landmark.Altar,readingStamp == Stamp.Eclipse && game.EclipseOpen);
        }
    }
}
