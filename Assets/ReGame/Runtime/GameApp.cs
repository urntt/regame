using ReGame.Core;
using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    [DisallowMultipleComponent]
    public sealed partial class GameApp : MonoBehaviour
    {
        private Palette paint;
        private Camera eyes;
        private Hero hero;
        private Atmosphere sky;
        private Level level;
        private bool reviewing;
        private bool title;
        private float worldTime;

        private void Awake()
        {
            Application.targetFrameRate = 120;
            QualitySettings.vSyncCount = 0;
            paint = new Palette();
            eyes = Node(transform, "Eyes").gameObject.AddComponent<Camera>();
            eyes.tag = "MainCamera";
            eyes.gameObject.AddComponent<AudioListener>();
            sky = new Atmosphere(transform, eyes, paint);
            hero = new Hero(transform, eyes, paint);
            Travel(Region.Home);
#if REGAME_QA
            StartReview();
#endif
            SetTitle(true);
        }

        private void Travel(Region zone)
        {
            if (level != null)
            {
                level.Root.gameObject.SetActive(false);
                Destroy(level.Root.gameObject);
            }
            sky.Set(zone);
            level = new Level(transform, zone, paint);
            hero.Warp(level.Entry);
        }

        private void SetTitle(bool open)
        {
            title = open;
            hero.Display(!title);
            Cursor.lockState = open || reviewing ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = open || reviewing;
            if (open) TitlePose();
        }

        private void TitlePose()
        {
            float t = worldTime * 0.095f;
            eyes.fieldOfView = 48;
            eyes.transform.position = V(-29 + 2 * Mathf.Cos(t), 10.7f + 0.6f * Mathf.Sin(t), -32);
            eyes.transform.LookAt(V(-6, 4.6f, 10));
        }

        private void Update()
        {
            worldTime += Time.deltaTime;
            level.Step(worldTime);
            if (reviewing) return;
            var input = PlayerInput.Read();
            if (title)
            {
                TitlePose();
                if (input.Attack || input.Action) SetTitle(false);
                return;
            }
            if (input.Cancel) { SetTitle(true); return; }
            hero.Step(input, Mathf.Min(0.05f, Time.deltaTime));
            if (input.Attack || input.Skill) hero.Strike(input.Skill);
            if (hero.Position.y < -7) hero.Warp(level.Entry);
        }

        private void OnDestroy()
        {
            paint?.Dispose();
        }
    }
}
