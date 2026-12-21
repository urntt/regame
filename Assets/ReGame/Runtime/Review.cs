#if REGAME_QA
using System;
using System.Collections;
using System.IO;
using ReGame.Core;
using UnityEngine;
using UnityEngine.Rendering;
using static ReGame.Art;

namespace ReGame
{
    public sealed partial class GameApp
    {
        private string reviewFolder, reviewScene;
        private bool reviewFailed;
        private int rendered;
        private void StartReview()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-windrestReview");
            if (index < 0) return;
            reviewing = true;
            reviewFolder = Path.GetFullPath(args[index + 1]);
            int scenario = Array.IndexOf(args, "-reviewScene");
            reviewScene = scenario < 0 ? "tour" : args[scenario + 1];
            Directory.CreateDirectory(reviewFolder);
            Application.logMessageReceived += ReviewLog;
            RenderPipelineManager.endCameraRendering += CountFrame;
            Application.runInBackground = true;
            AudioListener.volume = 0;
            Application.targetFrameRate = 60;
            StartCoroutine(Review());
        }

        private void CountFrame(ScriptableRenderContext context, Camera cam)
        {
            if (cam == eyes) rendered++;
        }

        private static void Require(bool condition, string activity)
        {
            if (!condition) Debug.LogError("ReGame: FAILED " + activity);
            else Debug.Log("ReGame: passed " + activity);
        }

        private void ReviewLog(string message, string trace, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
                reviewFailed = true;
        }

        private IEnumerator Snap(string name)
        {
            int last = rendered;
            for (int i = 0; i < 5; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var capture = ScreenCapture.CaptureScreenshotAsTexture();
            var bytes = capture.EncodeToPNG();
            int dark = 0, bright = 0, magenta = 0;
            for (int y = 0; y < 20; y++)
            for (int x = 0; x < 20; x++)
            {
                Color pixel = capture.GetPixel(x * capture.width / 20, y * capture.height / 20);
                if (pixel.grayscale < 0.45f) dark++;
                if (pixel.grayscale > 0.12f) bright++;
                if (pixel.r > 0.94f && pixel.g < 0.08f && pixel.b > 0.94f) magenta++;
            }
            Require(rendered > last && dark > 0 && bright > 10 && magenta < 5, "render " + name);
            File.WriteAllBytes(Path.Combine(reviewFolder, name + ".png"), bytes);
            Destroy(capture);
            Debug.Log("ReGame: frame " + name);
        }

        private IEnumerator Review()
        {
            for (int i = 0; i < 28; i++) yield return null;
            yield return Snap("menu");
            SetTitle(false);
            hero.Third = false;
            hero.Warp(level.Entry);
            for (int i = 0; i < 60; i++) hero.Step(default, 1f / 60);
            yield return Snap("first");
            Require(hero.Grounded, "ground contact");
            var start = hero.Position;
            hero.Step(new PlayerInput { ChangeView = true }, 1f / 60);
            Require(hero.Third && Vector3.Distance(start, hero.Position) < 0.06f, "camera switch in place");
            yield return Snap("third");
            CheckMovement();
            if (reviewScene == "tour")
            {
                hero.Warp(V(-5,0,0), 147, 12);
                yield return Snap("grove");
                hero.Warp(V(9,0,-3), 10, -12);
                yield return Snap("mill");
            }
            RenderPipelineManager.endCameraRendering -= CountFrame;
            if (reviewFailed) Debug.LogError("ReGame: review failed.");
            else Debug.Log("ReGame: review complete.");
            Application.Quit(reviewFailed ? 1 : 0);
        }

        private void CheckMovement()
        {
            Vector3 start = hero.Position;
            const float dt = 1f / 60;
            for (int i = 0; i < 60; i++)
                hero.Step(new PlayerInput { Move = Vector2.up, Run = true }, dt);
            Require(hero.Position.z > start.z + 6, "sprint");
            hero.Step(new PlayerInput { Jump = true }, dt);
            for (int i = 1; i < 20; i++) hero.Step(default, dt);
            Require(hero.Position.y > start.y + 1, "jump height");
            for (int i = 0; i < 60; i++) hero.Step(default, dt);
            Require(hero.Grounded && hero.Position.y < start.y + 0.08f, "landing");
            start = hero.Position;
            hero.Step(new PlayerInput { Dodge = true, Move = Vector2.right }, dt);
            Require(hero.Dodging && hero.Stamina < 100, "dodge stamina");
            for (int i = 0; i < 15; i++) hero.Step(default, dt);
            Require(hero.Position.x > start.x + 2.3f && !hero.Dodging, "dodge motion");
            hero.Warp(V(-6,0,-1.58f));
            hero.Step(default,dt);
            Require(Vector3.Distance(eyes.transform.position, hero.Head) < 1.6f, "camera wall avoidance");
        }
    }
}
#endif
