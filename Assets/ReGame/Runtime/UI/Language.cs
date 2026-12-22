using ReGame.Core;
using UnityEngine;

namespace ReGame
{
    [System.Serializable]
    internal sealed class Preferences
    {
        private const string Name = "Windrest.Preferences.1";
        private readonly bool isolated;
        private readonly bool han;
        public bool English, Hints = true;
        [SerializeField] private string letters;
        public KeyMap Keyboard { get; private set; } = KeyMap.Standard;
        public int Volume = 7, Music = 5, Look = 5, Fov = 68, Sway = 5, Quality = 2;

        public Preferences(bool test, bool chinese)
        {
            isolated = test;
            han = chinese;
            if (!isolated && PlayerPrefs.HasKey(Name))
            {
                try
                {
                    Restore(PlayerPrefs.GetString(Name));
                }
                catch (System.ArgumentException) { Debug.LogWarning("Resetting unreadable preferences."); }
            }
            if (!han) English = true;
            Volume = Mathf.Clamp(Volume,0,10);
            Music = Mathf.Clamp(Music,0,10);
            Look = Mathf.Clamp(Look,1,12);
            Fov = Mathf.Clamp(Fov,55,92);
            Sway = Mathf.Clamp(Sway,0,10);
            Quality = Mathf.Clamp(Quality,0,2);
        }

        internal void Restore(string json)
        {
            JsonUtility.FromJsonOverwrite(json,this);
            Keyboard = KeyMap.Restore(letters);
        }

        public void SetLayout(KeyMap next)
        {
            Keyboard = next;
            letters = next.Letters;
            Store();
        }

        public void Change(ActionKey key)
        {
            int d = key.Value;
            switch (key.Id)
            {
                case ActionId.Language: English = !han || !English; break;
                case ActionId.Volume: Volume = Mathf.Clamp(Volume + d,0,10); break;
                case ActionId.Music: Music = Mathf.Clamp(Music + d,0,10); break;
                case ActionId.Sensitivity: Look = Mathf.Clamp(Look + d,1,12); break;
                case ActionId.ViewAngle: Fov = Mathf.Clamp(Fov + 2*d,55,92); break;
                case ActionId.Motion: Sway = Mathf.Clamp(Sway + d,0,10); break;
                case ActionId.Quality: Quality = (Quality + d + 3) % 3; break;
                case ActionId.Window:
                    if (!isolated)
                    {
                        if (Screen.fullScreen)
                            Screen.SetResolution(Mathf.Min(1600,Screen.currentResolution.width * 4 / 5),
                                Mathf.Min(900,Screen.currentResolution.height * 4 / 5),FullScreenMode.Windowed);
                        else Screen.SetResolution(Screen.currentResolution.width,Screen.currentResolution.height,
                            FullScreenMode.FullScreenWindow);
                    }
                    break;
                case ActionId.Hints: Hints = !Hints; break;
            }
        }

        public void Apply(Hero hero, Atmosphere sky)
        {
            hero.Sensitivity = .045f + .014f * Look;
            hero.FieldOfView = Fov;
            hero.Motion = Sway * .125f;
            sky.Quality(Quality);
            if (!isolated) AudioListener.volume = Volume * .10f;
        }

        public void Store()
        {
            if (isolated) return;
            PlayerPrefs.SetString(Name,JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }
    }

    public sealed partial class GameApp
    {
        private string Hot(Bind key) => prefs.Keyboard.Label(key);
        private string MoveKeys => prefs.Keyboard.Move;
        private bool En => prefs.English;
        private string T(string chinese, string english) => En ? english : chinese;

        private string NameOf(Region location) => location switch
        {
            Region.Home => T("风栖岛","Windrest"),
            Region.Harbor => T("晚霞港","Emberport"),
            Region.Wilds => T("鸣晶林地","Chiming Wilds"),
            Region.Tideforge => T("潮汐铸炉","Tideforge"),
            _ => T("星坠神殿","Starfall Vault")
        };

        private string NameOf(Item item) => item switch
        {
            Item.Wood => T("杉木","Timber"),
            Item.Stone => T("青石","Stone"),
            Item.Iron => T("赤铁矿","Iron"),
            Item.Crystal => T("鸣晶","Chime crystal"),
            Item.Amber => T("灵珀","Amber"),
            Item.Heart => T("星核","Star heart"),
            Item.Berry => T("红莓","Sunberry"),
            _ => T("焕生药剂","Vital tonic")
        };

        private string NameOf(Piece piece) => piece switch
        {
            Piece.Floor => T("木地基","Foundation"),
            Piece.Wall => T("榫木墙","Wall"),
            Piece.Door => T("木门","Doorway"),
            Piece.Roof => T("瓦屋顶","Roof"),
            Piece.Stairs => T("台阶","Stairs"),
            Piece.Bench => T("工作台","Workbench"),
            Piece.Chest => T("储物箱","Storage chest"),
            Piece.Forester => T("伐木助手","Forester"),
            Piece.Driller => T("采矿助手","Driller"),
            Piece.Bed => T("云绒床","Cloud bed"),
            Piece.Lantern => T("花灯","Lantern"),
            Piece.Gardener => T("花圃助手","Gardener"),
            Piece.Relay => T("星核台","Star relay"),
            _ => T("栏杆","Railing")
        };

        private string NameOf(Finish style) => style switch
        {
            Finish.Hearth => T("炉火","Hearth"),
            Finish.Lagoon => T("浅湾","Lagoon"),
            Finish.Orchard => T("果园","Orchard"),
            _ => T("暮色","Twilight")
        };

        private string NameOf(Beast type) => type switch
        {
            Beast.Moss => T("苔团兽","Mossling"),
            Beast.Wisp => T("晶灯灵","Glimmer"),
            Beast.Guard => T("遗迹守卫","Stonewatch"),
            Beast.Leviathan => T("黄铜海龙","Brass Leviathan"),
            _ => T("星冕守望者","Astral Warden")
        };

        private string NameOf(Profession skill) => skill switch
        {
            Profession.Woodcutting => T("伐木","Woodcutting"),
            Profession.Mining => T("采矿","Mining"),
            _ => T("战斗","Combat")
        };

        private string NameOf(Gear gear, int rank)
        {
            if (gear == Gear.Blade) return rank switch
            {
                0 => T("旅人短剑","Traveler’s sword"),
                1 => T("赤铁剑","Iron blade"),
                2 => T("鸣风刃","Windcutter"),
                _ => T("破晓之锋","Dawnbreaker")
            };
            return rank switch
            {
                0 => T("旅人斗篷","Traveler’s cape"),
                1 => T("赤铁胸甲","Iron mail"),
                2 => T("风痕铠","Gale mantle"),
                _ => T("破晓圣铠","Dawnplate")
            };
        }

        private string NameOf(Recipe recipe)
        {
            var plan = Rules.Plan(recipe);
            return recipe == Recipe.Tonic ? NameOf(Item.Tonic) : NameOf(plan.Slot,plan.Tier);
        }

        private string NameOf(Relic relic) => relic switch
        {
            Relic.Falcon => T("隼羽","Falcon plume"),
            Relic.Turtle => T("玄甲","Shell ward"),
            Relic.Sparrow => T("云雀","Skylark"),
            Relic.Eclipse => T("蚀日指环","Eclipse ring"),
            _ => T("未佩戴","Unequipped")
        };

        private string Reason(Result result) => result switch
        {
            Result.Ok => T("就绪","Ready"),
            Result.LowMana => T("魔力不足","Not enough mana"),
            Result.Cooldown => T("正在冷却","On cooldown"),
            Result.Locked => T("尚未解锁","Not unlocked yet"),
            Result.NeedItems => T("材料不足","Not enough items"),
            Result.TooFull => T("空间不足，请先腾出位置","Not enough room for the result"),
            Result.AlreadyOwned => T("已拥有","Already owned"),
            Result.NeedsCoins => T("金币不足","Not enough coins"),
            Result.OffGrid => T("请选择中央小路两侧的草地","Choose a plot beside the central path"),
            Result.Occupied => T("此处已有建筑","This space is occupied"),
            Result.NeedsFloor => T("先放置地基","Place a foundation first"),
            Result.NeedsWall => T("需要墙或门支撑","Needs a wall or a doorway"),
            Result.Supporting => T("请先拆除上方构件","Remove supported parts first"),
            Result.NotEmpty => T("请先取走库存","Empty the storage first"),
            Result.NothingReady => T("尚无产物","Nothing ready yet"),
            Result.Limit => T("已达上限","Limit reached"),
            Result.FullHealth => T("生命已满","Already at full health"),
            Result.OutOfRange => T("靠近些再试","Move a little closer"),
            Result.Blocked => T("请移开障碍或让出空间","Clear the area or step aside"),
            Result.NeedBench => T("先建造工作台","Build a workbench first"),
            Result.NeedHelper => T("先部署助手","Place a helper first"),
            Result.NeedHome => T("请先回到风栖岛","Return to Windrest first"),
            _ => T("此处暂时不可用","Unavailable here")
        };
    }
}
