using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal enum Lesson { Keys, Gathering, Cabin, Workshop, Combat }

    /// <summary>Isolated models for the field guide. Only the guide owns these transforms.</summary>
    internal sealed class StudyTable
    {
        public readonly Transform Root;
        private readonly Transform stand;
        private readonly Palette paint;
        private readonly Adventure player;
        private Transform group, traveler, arm, grip, warning, ring;
        private Monster opponent;
        private Building display;
        private Building[] parts;
        private float swing, lunge, hurt, dodge, started;
        private float clock, yaw;
        private bool gathering;
        private readonly Effects sparks;
        public readonly Lesson Topic;
        public static readonly Item[] Materials = { Item.Wood, Item.Stone, Item.Berry, Item.Iron, Item.Crystal };
        public static readonly Piece[] Equipment = { Piece.Bench, Piece.Chest, Piece.Forester, Piece.Driller, Piece.Gardener, Piece.Relay };
        public static readonly CabinProgress House = new Adventure(1).Survey(new CabinPlan(2,0,2));
        public int Index { get; private set; }
        public int Rank { get; private set; } = 1;
        public Finish Style { get; private set; }
        public DodgeLesson Fight { get; }
        public Site Resource { get; private set; }
        public int Quantity => player.Yield(Resource.Kind);
        public int Choices => Topic switch
        {
            Lesson.Cabin => CabinPlan.Steps,
            Lesson.Gathering => Materials.Length,
            Lesson.Workshop => Equipment.Length,
            _ => 1
        };

        public StudyTable(Lesson topic, Transform scene, Palette palette, Camera eyes, Adventure game)
        {
            Topic = topic;
            player = game;
            paint = palette;
            Root = Node(scene,"Field guide",Y(935));
            // Effect batches take world coordinates.
            var effects = Node(Root,"Lesson effects");
            effects.position = Vector3.zero;
            sparks = new Effects(effects,eyes,paint);
            var m = new MeshDraft();
            m.Quad(V(-150,-49,6),V(150,-49,6),V(150,54,6),V(-150,54,6),Ink);
            m.Spawn(Root,"Blue chart",paint.Atelier,shadow:false);
            stand = Node(Root,"Diorama");
            LessonIsland.Make(stand,paint);
            if (Topic == Lesson.Combat) Fight = new DodgeLesson(game);
            Select(0);
        }

        private void Rebuild()
        {
            if (group)
            {
                group.gameObject.SetActive(false);
                Object.Destroy(group.gameObject);
            }
            group = Node(stand,"Lesson");
            swing = 0;
            gathering = false;
            switch (Topic)
            {
                case Lesson.Gathering:
                    var m = new MeshDraft();
                    var kind = Materials[Index];
                    bool wood = kind == Item.Wood;
                    if (wood) Landscape.Broadleaf(m,24,true);
                    else if (kind == Item.Berry) Level.Sunberries(m);
                    else Landscape.Ore(m,47,kind == Item.Iron,kind == Item.Crystal);
                    var model = m.Spawn(group,"Gathering sample",paint.Surface);
                    model.localScale = wood ? V(.354f,.489f,.354f) : Vector3.one;
                    model.localPosition = V(wood ? .86f : .69f,0,-.07f);
                    Resource = new Site(kind,model);
                    traveler = LessonIsland.Traveler(group,paint,player,Resource.Tool,out arm,out grip);
                    traveler.localPosition = V(wood ? -.56f : -1.31f,0,.34f);
                    traveler.localRotation = Turn(108);
                    break;
                case Lesson.Cabin:
                    group.localPosition = Y(.014f);
                    group.localScale = Vector3.one*.755f;
                    parts = new Building[CabinPlan.Steps];
                    for (int i = 0; i < parts.Length; i++)
                    {
                        var part = House.Plan.Step(i,Style);
                        var item = parts[i] = new Building(part,group,paint.Surface,true);
                        item.Root.localRotation = Turn(part.Face*90);
                        item.Root.localPosition = Y(part.Kind is Piece.Stairs or Piece.Floor ? 0 : Cabin.Deck);
                    }
                    break;
                case Lesson.Workshop:
                    var example = new Structure(Equipment[Index],0,0,2,Style) { Rank = Rank };
                    display = new Building(example,group,paint.Surface,true);
                    group.localScale = Vector3.one*1.45f;
                    display.Root.localRotation = Turn(180);
                    break;
                case Lesson.Combat:
                    opponent = new Monster(group,paint,Beast.Moss);
                    opponent.Root.localRotation = Turn(-79);
                    traveler = LessonIsland.Traveler(group,paint,player,Tool.Sword,out arm,out grip);
                    traveler.localRotation = Turn(104);
                    warning = LessonIsland.Warning(group,paint,Fight.Attack.Radius,false);
                    ring = LessonIsland.Warning(group,paint,Fight.Attack.Radius,true);
                    warning.localPosition = V(-.78f,.024f,.12f);
                    ring.localPosition = warning.localPosition+Y(.007f);
                    break;
            }
        }

        public void Select(int index)
        {
            if (index < 0 || index >= Choices) return;
            if (index != Index) Rank = 1;
            Index = index;
            started = clock;
            if (!group || Topic != Lesson.Cabin) Rebuild();
            if (Topic != Lesson.Cabin) return;
            for (int i = 0; i < parts.Length; i++) parts[i].Root.gameObject.SetActive(i <= index);
        }

        public void StyleNext()
        {
            if (Topic is not (Lesson.Cabin or Lesson.Workshop)) return;
            Style = (Finish)(((int)Style+1)%Rules.Finishes.Count);
            Rebuild();
            if (Topic == Lesson.Cabin) Select(Index);
        }

        public void Promote()
        {
            if (Topic != Lesson.Workshop || !Rules.Helper(Equipment[Index])) return;
            Rank = Rank%Rules.MaxHelperLevel+1;
            Rebuild();
        }

        public void Pose(Camera eyes, float viewHeight, float motion)
        {
            // Keep a constant model size in the UI's coordinate system on wide and tall screens.
            const float distance = 12.75f;
            Vector3 focus = Root.position+Y(Topic switch { Lesson.Combat => .63f, Lesson.Cabin => 1.18f, _ => 1.03f });
            eyes.transform.position = focus+Rot(Topic == Lesson.Combat ? 27 : 19,0,0)*V(0,0,-distance);
            eyes.transform.LookAt(focus);
            eyes.fieldOfView = 2*Mathf.Rad2Deg*Mathf.Atan(4.36f/distance*viewHeight/800);
            float angle = Topic switch { Lesson.Cabin => -26, Lesson.Workshop => -18, _ => 0 };
            stand.localRotation = Turn(angle+yaw+motion*Mathf.Sin(clock*.74f)*4);
        }

        public void Advance(float dt, float turn)
        {
            clock += dt;
            swing = Mathf.Max(0,swing-dt);
            yaw = Mathf.Repeat(yaw+turn+180,360)-180;
            if (display != null) display.Animate(clock,dt);
            if (parts != null)
            {
                for (int i = 0; i <= Index; i++)
                {
                    var part = parts[i];
                    part.Animate(clock,dt);
                    float lift = i == Index ? .37f*Mathf.Pow(1-Mathf.Clamp01((clock-started)*3.6f),2) : 0;
                    part.Root.localPosition = Y(lift+(part.Kind is Piece.Stairs or Piece.Floor ? 0 : Cabin.Deck));
                }
            }
            if (Resource != null) Resource.Animate(dt,clock,Vector3.zero);
            if (opponent != null) PoseDuel(dt);
            if (arm)
            {
                float stroke = Mathf.Sin(Mathf.Clamp01(swing/.34f)*Mathf.PI);
                arm.localRotation = Rot(-21-47*stroke,-18*stroke,12+stroke*14);
                var blade = Rot(15+stroke*83,-8*stroke,3+stroke*6);
                grip.localRotation = Quaternion.Inverse(arm.localRotation)*blade*Turn(90);
            }
            sparks.Update(dt);
        }

        public Cue? Gather(bool begin, bool hold)
        {
            if (!hold && !begin) gathering = false;
            if (begin) gathering = true;
            if (!gathering || swing > 0) return null;
            if (!Resource.Available)
            {
                if (!begin) return null;
                Resource.Revisit(Resource.Deadline);
            }
            int rank = player.Skill(Adventure.TradeSkill(Resource.Kind));
            swing = Site.StrikeDelay(rank);
            bool done = Resource.Strike(Site.Strength(rank));
            sparks.Scatter(Resource.Model.position+Y(.89f),done ? Gold : Cream,done ? 22 : 9,.87f);
            if (!done) return Resource.Sound;
            Resource.Deplete(clock);
            sparks.Pulse(Resource.Model.position+Y(.11f),Aqua,1.45f);
            gathering = false;
            return Cue.Take;
        }

        public void StartDuel()
        {
            if (Fight == null || !Fight.CanStart) return;
            Fight.Start();
            dodge = lunge = hurt = swing = 0;
        }

        public Cue? Duel(float dt, bool dodgeKey, bool strike)
        {
            DrillPhase before = Fight.Phase;
            float dash = Fight.Dash;
            Fight.Advance(dt,dodgeKey,strike);
            bool dodged = dash < Fight.Dash;
            if (dodged)
            {
                dodge = .43f;
                sparks.Scatter(traveler.position+Y(.58f),Aqua,16,.67f,0);
            }
            if (before == Fight.Phase) return dodged ? Cue.Dash : null;
            switch (Fight.Phase)
            {
                case DrillPhase.Charge: return Cue.Warning;
                case DrillPhase.Counter:
                    lunge = .42f;
                    sparks.Pulse(traveler.position+Y(.26f),Gold,1.23f);
                    return Cue.Parry;
                case DrillPhase.Hit:
                case DrillPhase.Early:
                    hurt = .45f;
                    lunge = .42f;
                    sparks.Scatter(traveler.position+Y(.92f),Coral,18,1);
                    return Cue.Impact;
                case DrillPhase.Success:
                    swing = .34f;
                    sparks.Slash(traveler.position+Y(.97f),traveler.forward,Gold,1,1.57f);
                    sparks.Scatter(opponent.Root.position+Y(.92f),Gold,26,1.14f);
                    return Cue.Critical;
                default: return null;
            }
        }

        private void PoseDuel(float dt)
        {
            dodge = Mathf.Max(0,dodge-dt);
            lunge = Mathf.Max(0,lunge-dt);
            hurt = Mathf.Max(0,hurt-dt);
            float slip = Mathf.Sin(dodge/.43f*Mathf.PI);
            float thrust = Mathf.Sin(swing/.34f*Mathf.PI);
            traveler.localPosition = V(-.78f-.67f*slip-hurt+.48f*thrust,0,.12f-.23f*slip);
            traveler.localRotation = Rot(24*slip-32*hurt+9*thrust,104-24*thrust,0);
            opponent.Root.localPosition = V(1.15f-1.07f*Mathf.Sin(lunge/.42f*Mathf.PI)+.42f*thrust,0,-.24f);
            opponent.Pose(clock,dt,0,Fight.Charge,lunge,swing,false);
            bool show = Fight.Phase == DrillPhase.Charge;
            warning.gameObject.SetActive(show);
            ring.gameObject.SetActive(show);
            ring.localScale = Vector3.one*Mathf.Max(.01f,Fight.Charge);
        }

        public void Release()
        {
            Root.gameObject.SetActive(false);
            Object.Destroy(Root.gameObject);
        }
    }
}
