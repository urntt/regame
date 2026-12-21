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

        public void Set(Region region)
        {
            switch (region)
            {
                case Region.Home:
                    LightScene(0x397edf, 0xfffaf0, 0xffefc6, 0xa1b6d1, 0xaff2ff,
                        V(-0.65f, 0.74f, 0.43f), 1.15f, 0.009f);
                    break;
                case Region.Harbor:
                    LightScene(0x608bcc, 0xffdfae, 0xffda91, 0xb4a9d1, 0xffd6af,
                        V(0.45f, 0.64f, 0.74f), 1.28f, 0.009f);
                    break;
                case Region.Wilds:
                    LightScene(0x508db6, 0xfff3cd, 0xffefc9, 0x9ab4bd, 0xb8eddf,
                        V(-0.54f, 0.83f, -0.40f), 1.13f, 0.012f);
                    break;
                default:
                    LightScene(0x111445, 0x7461a8, 0xfcd7ff, 0x8985c8, 0x5a4c94,
                        V(-0.47f, 0.47f, 0.76f), 0.94f, 0.013f, true);
                    break;
            }
        }

        private void LightScene(int sky, int cloud, int light, int shade, int haze, Vector3 sunDirection,
            float brightness, float density, bool night = false)
        {
            Vector3 direction = sunDirection.normalized;
            sun.transform.rotation = Quaternion.LookRotation(-direction);
            sun.color = C(light);
            sun.intensity = brightness;
            Color skyTint = ((Color)C(sky)).linear;
            skyTint.a = night ? 3.5f : 0;
            Color fog = ((Color)C(haze)).linear;
            fog.a = density;
            Shader.SetGlobalVector("_WindSky", skyTint);
            Shader.SetGlobalVector("_WindSun", direction);
            Shader.SetGlobalVector("_WindHaze", fog);
            Shader.SetGlobalVector("_WindShade", ((Color)C(shade)).linear);
            Shader.SetGlobalVector("_WindLight", ((Color)C(light)).linear);
            Shader.SetGlobalVector("_WindCloud", ((Color)C(cloud)).linear);
            bloom.intensity.value = night ? 0.32f : 0.18f;
            vignette.intensity.value = night ? 0.28f : 0.17f;
            color.postExposure.Override(night ? 0.28f : 0.06f);
        }

        public void Quality(int level)
        {
            options.renderShadows = level > 0;
            bloom.active = level > 0;
            camera.allowMSAA = level >= 2;
        }
    }
}
