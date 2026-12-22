using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;

namespace ReGame.Editor
{
    /// <summary>Attach just a character inventory to the temporary player scene. No font data is bundled.</summary>
    internal sealed class InterfaceCharacters : IProcessSceneWithReport
    {
        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var app = root.GetComponentInChildren<GameApp>(true);
                if (!app) continue;
                var copy = new SerializedObject(app);
                copy.FindProperty("interfaceCharacters").stringValue = Collect();
                copy.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static string Collect()
        {
            var counts = new Dictionary<char,int>();
            foreach (string path in Directory.EnumerateFiles("Assets/ReGame/Runtime","*.cs",SearchOption.AllDirectories))
            {
                if (Path.GetFileName(path).StartsWith("Review",System.StringComparison.Ordinal)) continue;
                // Prioritize short gameplay prompts over descriptions which can wait for the journal.
                int weight = Path.GetFileName(path) == "Hud.cs" ? 16 : 1;
                foreach (char c in File.ReadAllText(path))
                {
                    if (c <= ' ' || char.IsWhiteSpace(c) || char.IsSurrogate(c)) continue;
                    counts.TryGetValue(c,out int count);
                    counts[c] = count+weight;
                }
            }
            return new string(counts.OrderBy(p => p.Key > '~').ThenByDescending(p => p.Value)
                .ThenBy(p => p.Key).Select(p => p.Key).ToArray());
        }
    }
}
