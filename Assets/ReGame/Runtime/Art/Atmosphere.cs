using ReGame.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static ReGame.Art;

namespace ReGame
{
    internal sealed class Atmosphere
    {
        private readonly Light sun;
        private readonly VolumeProfile grading;
        private readonly Bloom bloom;
        private readonly Vignette vignette;
        private readonly ColorAdjustments color;
        private readonly Camera camera;
        private readonly UniversalAdditionalCameraData options;
        public const float DayLength = 840f;
        public bool Night { get; private set; }
        private float lastPhase = -1;

        public Atmosphere(Transform root, Camera camera, Palette palette)
        {
            this.camera = camera;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.nearClipPlane = 0.040f;
            camera.farClipPlane = 460;
            camera.allowMSAA = true;
            camera.allowHDR = true;
            options = camera.GetUniversalAdditionalCameraData();
            options.renderPostProcessing = true;
            options.renderShadows = true;

            RenderSettings.skybox = palette.Sky;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.60f, 0.77f, 0.86f);
            RenderSettings.fog = false;
            sun = Node(root, "Sun").gameObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.86f;
            sun.shadowBias = 0.8f;
            sun.shadowNormalBias = 0.43f;
            sun.shadowNearPlane = 0.18f;
            RenderSettings.sun = sun;

            var volume = Node(root, "Air").gameObject.AddComponent<Volume>();
            volume.isGlobal = true;
            grading = volume.profile;
            bloom = grading.Add<Bloom>();
            bloom.intensity.Override(0.21f);
            bloom.threshold.Override(1.00f);
            bloom.scatter.Override(0.55f);
            vignette = grading.Add<Vignette>();
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.45f);
            color = grading.Add<ColorAdjustments>();
            color.saturation.Override(6);
            color.contrast.Override(5);
            gradeTone = grading.Add<Tonemapping>();
            gradeTone.mode.Override(TonemappingMode.Neutral);
        }

        private readonly Tonemapping gradeTone;

        public void Set(Region region, bool eclipse = false, bool festival = false)
        {
            Shader.SetGlobalFloat("_WindEclipse",eclipse ? 1 : 0);
            switch (region)
            {
                case Region.Home:
                    lastPhase = -1;
                    Daylight(0);
                    break;
                case Region.Harbor when festival:
                    LightScene(0x060e31,0x494585,0x8ebfff,0x435693,0x423b72,
                        V(-.41f,.65f,-.794f),.383f,.006f,true);
                    bloom.intensity.value = .54f;
                    break;
                case Region.Harbor:
                    LightScene(0x608bcc, 0xffdfae, 0xffda91, 0xb4a9d1, 0xffd6af,
                        V(0.55f, 0.44f, 0.74f), 1.36f, 0.008f);
                    break;
                case Region.Wilds:
                    LightScene(0x428ac0, 0xfff3cd, 0xffefc9, 0x90abc3, 0xb8eddf,
                        V(-0.54f, 0.83f, -0.40f), 1.21f, 0.010f);
                    break;
                case Region.Tideforge:
                    ForgeLight(null);
                    break;
                case Region.Vault when eclipse:
                    LightScene(0x1d0e38,0xd87a7f,0xffc395,0x9c78ac,0xb44a62,
                        V(.435f,.277f,.842f),1.08f,.011f,true);
                    break;
                default:
                    LightScene(0x111445, 0x7461a8, 0xfcd7ff, 0x8985c8, 0x5a4c94,
                        V(-0.47f, 0.47f, 0.76f), 0.94f, 0.013f, true);
                    break;
            }
        }

        public void FlightLight(SkyRoute route)
        {
            if (route == SkyRoute.Sunrise)
                LightScene(0x197fe1,0xfffcf7,0xfff2cc,0x99b4df,0xa6def9,V(.44f,.565f,.789f),1.36f,.0051f);
            else
                LightScene(0x50428f,0xffb696,0xffcc81,0xb89aca,0xffb681,V(-.46f,.247f,.899f),1.51f,.0054f);
        }

        public void StudioLight() => LightScene(0x20496c,0xb5ecf2,0xfff4de,0xa2bad9,0x78bdd6,
            V(-.56f,.82f,-.76f),1.24f,0);

        public void GalleryLight() => LightScene(0x081545,0x445590,0xffedc2,0xa392b2,0x75678e,
            V(-.37f,.93f,-.35f),1.16f,.01f,true);

        public void ForgeLight(TideRoom? room)
        {
            if (room is TideRoom.Kiln or TideRoom.Spindle)
                LightScene(0x201136,0xb05e46,0xffc584,0xa09cd3,0xa25044,V(-.54f,.84f,.27f),1.26f,.012f,true);
            else if (room == TideRoom.Nest)
                LightScene(0x110d38,0x764489,0xffd8ad,0x9698ce,0x6c568c,V(.38f,.69f,.72f),1.23f,.014f,true);
            else
                LightScene(0x051537,0x2874a3,0xbafbff,0x879cd0,0x1a6f82,V(-.51f,.86f,.41f),1.09f,.014f,true);
        }

        // A visual clock, independent of save and production time. Keep even the darkest paths legible.
        public void Daylight(float seconds)
        {
            float phase = Mathf.Repeat(seconds/DayLength,1);
            if (Mathf.Abs(phase-lastPhase) < .00043f) return;
            lastPhase = phase;
            float dim = 1-Mathf.Abs(phase*2-1);
            float evening = Mathf.SmoothStep(0,1,(dim-.23f)/.38f);
            float darkness = Mathf.SmoothStep(0,1,(dim-.61f)/.243f);
            Night = darkness > .5f;
            Color Blend(int day, int sunset, int night) =>
                Color.Lerp(Color.Lerp(C(day),C(sunset),evening),C(night),darkness);
            Color light = Blend(0xffeed0,0xffbb70,0xb2c9ff);
            Vector3 position = V(-.64f,.846f,-.51f);
            var direction = Vector3.Slerp(position,V(-.67f,.33f,.733f),evening);
            direction = Vector3.Slerp(direction,V(.55f,.61f,.63f),darkness);
            ApplyLight(Blend(0x2580ea,0x7854a4,0x101f4c),Blend(0xfffcf5,0xffcb9b,0x686494),light,
                Blend(0x97add7,0xbc92ae,0x6673a4),Blend(0xb5ebff,0xffbe87,0x675697),direction,
                1.26f+.236f*evening-.71f*darkness,.0081f+.0024f*darkness,darkness);
        }

        private void LightScene(int sky, int cloud, int light, int shade, int haze, Vector3 sunDirection,
            float brightness, float density, bool night = false)
        {
            ApplyLight(C(sky),C(cloud),C(light),C(shade),C(haze),sunDirection,brightness,density,night ? 1 : 0);
        }

        private void ApplyLight(Color sky, Color cloud, Color light, Color shade, Color haze, Vector3 sunDirection,
            float brightness, float density, float night)
        {
            Vector3 direction = sunDirection.normalized;
            sun.transform.rotation = Quaternion.LookRotation(-direction);
            sun.color = light;
            sun.intensity = brightness;
            Color skyTint = sky.linear;
            skyTint.a = night*3.5f;
            Color fog = haze.linear;
            fog.a = density;
            Shader.SetGlobalVector("_WindSky", skyTint);
            Shader.SetGlobalVector("_WindSun", direction);
            Shader.SetGlobalVector("_WindHaze", fog);
            Shader.SetGlobalVector("_WindShade", shade.linear);
            Shader.SetGlobalVector("_WindLight", light.linear);
            Shader.SetGlobalVector("_WindCloud", cloud.linear);
            bloom.intensity.value = Mathf.Lerp(.18f,.32f,night);
            vignette.intensity.value = Mathf.Lerp(.17f,.28f,night);
            color.postExposure.Override(Mathf.Lerp(.06f,.28f,night));
        }

        public void Quality(int level)
        {
            options.renderShadows = level > 0;
            bloom.active = level > 0;
            camera.allowMSAA = level >= 2;
        }
    }
}
