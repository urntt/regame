using UnityEngine;
using static ReGame.Art;

namespace ReGame
{
    internal static class Sight
    {
        /// <summary>Distance from the reticle to a vertical interaction volume. Reach and cover use the character.</summary>
        public static float Score(Hero hero, Vector3 point, float radius, float height, float reach, Transform target)
        {
            var ray = hero.Ray;
            float along = Vector3.Dot(point - ray.origin, ray.direction);
            Vector3 nearest = point + Y(Mathf.Clamp(ray.GetPoint(along).y - point.y, -height, height));
            Vector3 delta = nearest - hero.Head;
            if (along <= 0 || delta.sqrMagnitude > (reach + radius) * (reach + radius))
                return float.PositiveInfinity;
            float width = radius + .16f + along * .057f;
            Vector3 fromRay = nearest - ray.GetPoint(Vector3.Dot(nearest - ray.origin,ray.direction));
            float miss = fromRay.magnitude;
            if (miss > width) return float.PositiveInfinity;
            if (!Visible(hero.Head,nearest,target)) return float.PositiveInfinity;
            return Mathf.Max(0,miss - radius*.43f) / width + along * .038f;
        }

        public static bool Visible(Vector3 from, Vector3 to, Transform target)
        {
            Vector3 dir = to - from;
            if (!Physics.Raycast(from,dir,out var hit,Mathf.Max(0,dir.magnitude-.04f),Hero.SceneryMask,
                QueryTriggerInteraction.Ignore)) return true;
            return target && (hit.transform == target || hit.transform.IsChildOf(target));
        }
    }
}
