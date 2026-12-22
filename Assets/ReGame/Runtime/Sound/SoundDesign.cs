using System;
using static ReGame.Wave;

namespace ReGame
{
    internal enum Cue
    {
        Tap, Turn, Toggle, Denied, Boots, Paving, Jump, Land, Dash, Parry, Swing, Burst,
        Impact, Critical, Hurt, Down, Alert, Warning, Shot, Quake, Vanish, Win, Travel,
        Chop, Chip, Mine, Bush, Take, Place, Salvage, Door, Forge, Exchange, Upgrade, Heal,
        Progress, Wind, Birds, Cricket, Fire, Spring, Gate, Bell, Melody, Toll, Firework, Roar, Lance
    }

    internal static class SoundDesign
    {
        private static readonly int[] Notes = { 81,78,76,74,78,81,83,86 };
        public static float BellPitch(Core.Chime chime) => Wave.Pitch(Notes[(int)chime])/Wave.Pitch(81);

        // The effects share the D–A–E motif with the island score.
        public static float[] Effect(Cue cue)
        {
            float length = cue switch
            {
                Cue.Wind or Cue.Spring => 8,
                Cue.Fire => 5,
                Cue.Gate => 4,
                Cue.Win => 3.15f,
                Cue.Bell => 2.4f,
                Cue.Melody => 4.6f,
                Cue.Toll => 9.58f,
                Cue.Roar or Cue.Lance or Cue.Firework => 1.45f,
                Cue.Down or Cue.Travel or Cue.Progress or Cue.Upgrade or Cue.Birds => 1.85f,
                Cue.Alert or Cue.Burst or Cue.Cricket or Cue.Warning or Cue.Forge => 1.1f,
                Cue.Tap or Cue.Boots or Cue.Paving or Cue.Land or Cue.Jump or Cue.Chop => .28f,
                _ => .77f
            };
            var w = new Wave(length);
            switch (cue)
            {
                case Cue.Toll:
                    for (int i = 0; i < 7; i++)
                    {
                        float at = i*.871f;
                        w.Thud(at,102,.039f);
                        w.Air(at,.26f,270,2150,.13f);
                        w.Tone(at,3.13f,146.83f,.101f,3.29f,0,.017f,.46f);
                        w.Tone(at,2.86f,293.66f,.129f,3,0,.012f,.56f);
                        w.Tone(at,2.19f,296.21f,.062f,4.87f);
                        w.Tone(at,1.86f,352.19f,.071f,5.46f);
                        w.Tone(at,2.19f,442.79f,.074f,4.77f);
                        w.Tone(at,2.43f,587.66f,.041f,4.14f);
                        w.Tone(at,1.36f,872.66f,.049f,5);
                        w.Tone(at,.842f,1254.6f,.057f,5.26f);
                        w.Tone(at,.914f,1756.4f,.044f,6);
                        w.Tone(at,1.62f,633.1f,.052f,4.39f);
                        w.Tone(at+.216f,2.67f,296.5f,.033f,2.88f,0,.031f,.61f);
                        w.Tone(at+.337f,2.5f,438.76f,.027f,3.7f,0,.053f,.81f);
                    }
                    Flourish(w,6.032f,.252f,.062f,76,78,81,83,86,90,93);
                    break;
                case Cue.Roar:
                    w.Air(0,1.36f,74,1391,.79f,2,.089f,.48f);
                    for (int i = 1; i <= 5; i++)
                        w.Tone(.01f*i,1.22f,99*i,.26f/i,1.76f,48*i,.14f,.36f,.105f);
                    w.Tone(.13f,1.18f,418,.066f,2,114,.21f,.32f,.052f);
                    break;
                case Cue.Lance:
                    w.Air(0,.21f,351,5084,.56f,1.44f,.026f,.042f);
                    w.Air(.095f,1.24f,125,2575,.66f,2,.043f,.38f);
                    w.Thud(.098f,93,.24f);
                    w.Tone(0,.12f,214,.098f,1,1182,.015f);
                    w.Tone(.104f,.99f,266,.19f,2.8f,65,.012f,.24f,.035f);
                    w.Tone(.11f,.67f,425,.11f,3.16f,123,.032f,.28f);
                    w.Chime(.129f,90,.081f,.82f);
                    break;
                case Cue.Firework:
                    w.Thud(.033f,84,.189f);
                    w.Air(.074f,1.27f,67,534,.424f,3,.054f);
                    w.Air(.004f,.481f,450,2643,.203f,5,.021f);
                    for (int i = 0; i < 19; i++)
                        w.Air(.217f+i*.041f,.026f,691,3579,.062f,4);
                    break;
                case Cue.Bell:
                    w.Chime(0,81,.163f,2.29f);
                    w.Tone(.007f,1.77f,Wave.Pitch(69),.096f,3);
                    w.Tone(.008f,2.04f,Wave.Pitch(81)*1.003f,.048f,4);
                    w.Chime(.121f,93,.062f,1.61f);
                    break;
                case Cue.Melody:
                    Flourish(w,.074f,.338f,.128f,Notes);
                    w.Chime(2.514f,74,.092f,1.98f);
                    w.Tone(.03f,4.54f,146.83f,.085f,1.2f,0,.34f,.88f);
                    w.Tone(2.14f,2.29f,220,.068f,1.2f,0,.33f,.67f);
                    break;
                case Cue.Tap:
                    w.Tone(0,.072f,830,.105f,5,673);
                    w.Tone(.017f,.11f,1169,.054f);
                    w.Air(0,.048f,650,6300,.11f);
                    break;
                case Cue.Turn:
                    w.Air(0,.21f,370,2460,.28f,2,.038f);
                    w.Chime(.04f,74,.081f,.31f);
                    w.Chime(.084f,81,.065f,.34f);
                    break;
                case Cue.Toggle:
                    w.Air(0,.16f,170,2312,.38f,2,.04f);
                    w.Tone(.032f,.21f,2192,.044f,4,2684);
                    w.Tone(.042f,.15f,3432,.027f,4,3813);
                    break;
                case Cue.Denied:
                    w.Tone(.01f,.14f,184,.11f,4,160);
                    w.Tone(.082f,.2f,147,.13f,4,121);
                    break;
                case Cue.Paving:
                case Cue.Boots:
                    bool soft = cue == Cue.Boots;
                    w.Thud(0,soft ? 119 : 153,.061f);
                    w.Air(.012f,.154f,soft ? 660 : 310,soft ? 4500 : 2268,soft ? .118f : .077f,4,.014f);
                    w.Air(.073f,.11f,290,1281,.064f);
                    if (!soft) w.Tone(.003f,.104f,563,.031f);
                    break;
                case Cue.Jump:
                    w.Thud(0,106,.104f);
                    w.Air(.023f,.23f,143,1974,.308f,1.8f,.056f);
                    break;
                case Cue.Land:
                    w.Thud(0,103,.19f);
                    w.Air(.019f,.211f,315,3115,.29f,4,.018f);
                    break;
                case Cue.Dash:
                    w.Air(0,.42f,200,2350,.57f,3,.09f,.12f);
                    w.Tone(.022f,.29f,408,.11f,2,88,.058f,.09f);
                    w.Tone(.07f,.37f,102,.14f,3,52,.055f);
                    break;
                case Cue.Parry:
                    w.Chime(.006f,86,.134f);
                    w.Chime(.046f,93,.09f);
                    w.Air(0,.3f,236,2450,.3f,4);
                    break;
                case Cue.Swing:
                    w.Air(0,.244f,175,2850,.545f,3,.053f);
                    w.Air(.04f,.16f,1190,6120,.186f,2,.042f);
                    w.Tone(.021f,.185f,363,.148f,2.7f,97,.041f);
                    break;
                case Cue.Burst:
                    w.Air(0,.68f,90,4800,.46f,3,.07f,.24f);
                    w.Tone(.004f,.28f,304,.16f,2,1174,.047f);
                    w.Tone(.062f,.6f,172,.21f,4,59);
                    for (int i = 0; i < 6; i++)
                        w.Chime(.07f+i*.043f,81+i*2,.076f,.76f);
                    break;
                case Cue.Critical:
                case Cue.Impact:
                    w.Thud(.045f,137,.273f);
                    w.Air(.039f,.164f,836,5541,.408f,6);
                    w.Tone(.046f,.35f,1324,.098f,6,1027);
                    w.Tone(.061f,.17f,2113,.063f,6,2017);
                    if (cue == Cue.Critical)
                    {
                        w.Chime(.065f,86,.158f);
                        w.Chime(.116f,93,.099f);
                    }
                    break;
                case Cue.Hurt:
                    w.Thud(0,72,.294f);
                    w.Air(0,.28f,86,1150,.61f,3.1f);
                    w.Tone(.024f,.306f,238,.193f,3.6f,47);
                    w.Tone(.039f,.32f,243,.1f,4.3f,51);
                    break;
                case Cue.Down:
                    w.Thud(.001f,81,.29f);
                    w.Air(0,1.53f,126,736,.39f,2.3f,.17f,.41f);
                    w.Tone(.04f,1.31f,147,.145f,2.5f,70,.121f,.39f);
                    w.Tone(.26f,1.44f,220,.108f,3,103,.15f,.49f);
                    break;
                case Cue.Warning:
                case Cue.Alert:
                    // Rising and falling edges differ from the player's short slashes.
                    bool huge = cue == Cue.Alert;
                    w.Tone(0,.325f,huge ? 183 : 292,.113f,2,huge ? 395 : 547,.03f);
                    w.Tone(.094f,.434f,huge ? 275 : 438,.097f,2,huge ? 596 : 822,.042f);
                    w.Air(0,.54f,310,1530,.36f,2,.137f);
                    if (huge) w.Tone(0,1.06f,80,.18f,1.8f,135,.117f,.38f);
                    break;
                case Cue.Shot:
                    w.Air(0,.24f,245,2361,.41f,2.3f,.022f);
                    w.Tone(0,.23f,996,.113f,4,196,.006f);
                    w.Tone(.016f,.266f,1476,.056f,4,303);
                    break;
                case Cue.Quake:
                    w.Thud(0,91,.26f);
                    w.Thud(.11f,71,.19f);
                    w.Air(0,.74f,50,1823,.63f);
                    w.Tone(.058f,.621f,94,.13f,3,46);
                    break;
                case Cue.Vanish:
                    w.Tone(.068f,.407f,258,.125f,3,676);
                    w.Air(.03f,.49f,412,3783,.27f,3,.073f);
                    w.Chime(.121f,81,.086f);
                    break;
                case Cue.Win:
                    Flourish(w,.14f,.168f,.148f,62,69,74,78,81,86,88,90);
                    w.Tone(.6f,2.49f,146.83f,.125f,2,0,.22f,.66f);
                    w.Tone(1.12f,1.99f,220,.087f,1,0,.25f,.64f);
                    break;
                case Cue.Travel:
                    w.Air(0,1.61f,275,1861,.46f,1.8f,.42f,.55f);
                    w.Tone(.09f,.72f,188,.09f,2,419,.18f);
                    Flourish(w,.04f,.077f,.105f,62,69,76,81,86);
                    break;
                case Cue.Chop:
                    w.Thud(.029f,153,.197f);
                    w.Tone(.032f,.153f,398,.156f,6,284);
                    w.Air(.028f,.122f,1273,5476,.306f,6,.001f);
                    w.Air(.081f,.18f,986,3345,.221f);
                    break;
                case Cue.Mine:
                case Cue.Chip:
                    w.Thud(.023f,208,.174f);
                    w.Air(.014f,.234f,923,5179,.353f,6);
                    w.Tone(.023f,.38f,1103,.106f,7);
                    w.Tone(.023f,.27f,1774,.078f,6);
                    w.Tone(.026f,.193f,2437,.06f,7);
                    if (cue == Cue.Mine) w.Chime(.066f,88,.084f);
                    break;
                case Cue.Bush:
                    w.Air(0,.19f,450,5436,.298f,3,.021f);
                    w.Air(.088f,.231f,453,3428,.245f,4,.058f);
                    break;
                case Cue.Take:
                    w.Chime(.017f,76,.084f,.32f);
                    w.Chime(.081f,81,.112f,.42f);
                    break;
                case Cue.Place:
                    w.Thud(.004f,102,.227f);
                    w.Thud(.091f,164,.18f);
                    w.Tone(.094f,.24f,530,.095f,6);
                    w.Chime(.152f,74,.103f,.52f);
                    break;
                case Cue.Salvage:
                    w.Thud(.001f,176,.204f);
                    w.Air(.036f,.466f,230,4140,.328f,4,.048f);
                    w.Tone(.047f,.215f,531,.082f,3,169);
                    break;
                case Cue.Door:
                    w.Thud(.003f,185,.162f);
                    w.Tone(.082f,.274f,278,.087f,2,163,.058f);
                    w.Tone(.082f,.281f,554,.05f,2,327,.05f);
                    w.Thud(.34f,115,.094f);
                    break;
                case Cue.Forge:
                    w.Thud(0,148,.223f);
                    w.Tone(.002f,.56f,1240,.13f);
                    w.Tone(.004f,.68f,1871,.103f);
                    w.Air(.003f,.14f,543,5291,.347f,5);
                    w.Chime(.206f,83,.123f,.78f);
                    w.Chime(.258f,90,.078f,.79f);
                    break;
                case Cue.Exchange:
                    w.Chime(.014f,88,.106f,.38f);
                    w.Chime(.093f,93,.098f,.47f);
                    w.Chime(.163f,95,.068f,.42f);
                    break;
                case Cue.Upgrade:
                    Flourish(w,0,.083f,.129f,66,71,76,81,83,88);
                    break;
                case Cue.Progress:
                    Flourish(w,.16f,.107f,.116f,74,78,81,88,86);
                    break;
                case Cue.Heal:
                    w.Air(0,.14f,403,4256,.27f);
                    w.Tone(.021f,.26f,367,.079f,3,979,.017f);
                    w.Chime(.118f,78,.094f);
                    w.Chime(.187f,83,.086f);
                    break;
                case Cue.Wind:
                    w.Air(0,8,56,527,.59f,0,.78f,1.44f);
                    w.Air(.8f,4.16f,83,873,.36f,0,1.42f,1.76f);
                    w.Air(4.6f,3.34f,92,1353,.21f,0,1.8f,1.19f);
                    break;
                case Cue.Birds:
                    w.Tone(.014f,.19f,1834,.081f,1.3f,2710,.052f,.063f);
                    w.Tone(.193f,.12f,2793,.043f,1.2f,2109,.021f,.048f);
                    for (int i = 0; i < 3; i++)
                        w.Tone(.468f+i*.157f,.14f,2419-i*103,.06f,1,3278-i*123,.024f,.087f,.015f);
                    break;
                case Cue.Cricket:
                    for (int i = 0; i < 15; i++)
                        w.Tone(.019f+i*.054f,.041f,3562,.027f,1,3338,.012f,.018f);
                    break;
                case Cue.Spring:
                    w.Air(0,length,212,3943,.267f,0,.14f,.18f);
                    w.Air(.03f,length-.1f,77,590,.46f,0,.23f,.25f);
                    for (int i = 0; i < 65; i++)
                        w.Tone(i*.12f,.075f,671+61*(i*i%17),.042f,3,1773+53*(i%9));
                    break;
                case Cue.Fire:
                    w.Air(0,length,87,914,.622f,0,.33f,.26f);
                    var rng = new Random(632);
                    for (int i = 0; i < 157; i++)
                        w.Air((float)rng.NextDouble()*4.9f,.046f,600,5600,.039f+(float)rng.NextDouble()*.26f,6,.001f);
                    break;
                case Cue.Gate:
                    w.Air(0,length,58,1355,.36f,0,1.21f,1.31f);
                    w.Tone(0,length,146.83f,.089f,0,149,1.49f,1.51f);
                    w.Tone(.48f,3.44f,220,.048f,0,216,1.34f,1.33f);
                    w.Chime(1.61f,86,.043f,1.74f);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(cue));
            }
            w.Limit(.36f);
            return w.Data;
        }

        private static void Flourish(Wave w, float at, float interval, float gain, params int[] notes)
        {
            foreach (int note in notes)
            {
                w.Chime(at,note,gain,1.21f);
                w.Tone(at,.77f,Pitch(note-12),gain*.63f,2.6f,0,.066f,.124f);
                at += interval;
            }
        }
    }
}
