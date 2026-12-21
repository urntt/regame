using UnityEngine;

namespace ReGame
{
    // Unity does not reclaim generated meshes when their renderers are destroyed.
    internal sealed class RuntimeMesh : MonoBehaviour
    {
        public Mesh Value;

        private void OnDestroy()
        {
            if (Value) Destroy(Value);
        }
    }
}
