using UnityEngine;

namespace TidyMeow.Model
{
    /// <summary>2D polygon helpers in room pixel space.</summary>
    public static class Polygon
    {
        private const int CoverSamples = 10;

        public static Vector2[] Place(Vector2[] local, Vector2 position, float scale, float angle)
        {
            var rot = Quaternion.Euler(0f, 0f, angle);
            var result = new Vector2[local.Length];
            for (int i = 0; i < local.Length; i++)
                result[i] = position + (Vector2)(rot * (local[i] * scale));
            return result;
        }

        public static Rect Bounds(Vector2[] poly)
        {
            Vector2 min = poly[0], max = poly[0];
            foreach (var p in poly)
            {
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        public static bool Contains(Vector2[] poly, Vector2 point)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                if ((poly[i].y > point.y) != (poly[j].y > point.y) &&
                    point.x < (poly[j].x - poly[i].x) * (point.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>Share (0..1) of the bottom polygon's area hidden by the top polygon, by grid sampling.</summary>
        public static float CoverShare(Vector2[] bottom, Rect bottomBounds, Vector2[] top, Rect topBounds)
        {
            if (!bottomBounds.Overlaps(topBounds)) return 0f;

            int inBottom = 0, covered = 0;
            for (int x = 0; x < CoverSamples; x++)
            for (int y = 0; y < CoverSamples; y++)
            {
                var p = new Vector2(
                    Mathf.Lerp(bottomBounds.xMin, bottomBounds.xMax, (x + 0.5f) / CoverSamples),
                    Mathf.Lerp(bottomBounds.yMin, bottomBounds.yMax, (y + 0.5f) / CoverSamples));
                if (!Contains(bottom, p)) continue;
                inBottom++;
                if (topBounds.Contains(p) && Contains(top, p)) covered++;
            }
            return inBottom == 0 ? 0f : (float)covered / inBottom;
        }
    }
}
