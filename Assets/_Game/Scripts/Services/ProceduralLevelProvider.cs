using System.Collections.Generic;
using System.Linq;
using TidyMeow.Data;
using UnityEngine;

namespace TidyMeow.Services
{
    /// <summary>
    /// Builds a level from item sets and drop zones: every box asks for one item set ("Fruit") and
    /// ItemsPerBox different items of that set are dropped in the room; the remaining sets give the decoys.
    /// Later spawns sit on top.
    /// </summary>
    public class ProceduralLevelProvider : ILevelProvider
    {
        private readonly IItemCatalog _catalog;

        public ProceduralLevelProvider(IItemCatalog catalog) => _catalog = catalog;

        public LevelData Build(LevelConfig config)
        {
            var rng = new System.Random(config.Seed);
            var sets = config.ItemSets
                .Distinct()
                .Select(set => (set, ids: UsableIds(set)))
                .Where(s => s.ids.Count > 0)
                .ToList();
            Shuffle(sets, rng);

            // Keep at least one set for decoys when there is room for it.
            int boxCount = Mathf.Min(config.BoxCount, config.DecoyCount > 0 ? sets.Count - 1 : sets.Count);
            boxCount = Mathf.Max(boxCount, Mathf.Min(1, sets.Count));
            if (boxCount < config.BoxCount)
                Debug.LogWarning($"[Level] Only {sets.Count} usable item sets, boxes reduced to {boxCount}.");

            var boxSets = sets.Take(boxCount).ToList();
            var decoyIds = sets.Skip(boxCount).SelectMany(s => s.ids).ToList();

            var spawnIds = new List<string>();
            foreach (var (_, ids) in boxSets)
                spawnIds.AddRange(PickDistinct(ids, config.ItemsPerBox, rng));
            for (int i = 0; i < config.DecoyCount && decoyIds.Count > 0; i++)
                spawnIds.Add(decoyIds[rng.Next(decoyIds.Count)]);
            Shuffle(spawnIds, rng);

            var level = new LevelData { Background = config.Background, Rules = config.Rules };
            for (int i = 0; i < spawnIds.Count; i++)
            {
                var zone = PickZone(config.Zones, rng);
                level.Items.Add(new ItemSpawn
                {
                    Id = spawnIds[i],
                    Position = new Vector2(Lerp(zone.xMin, zone.xMax, rng), Lerp(zone.yMin, zone.yMax, rng)),
                    Scale = Lerp(config.ScaleRange.x, config.ScaleRange.y, rng),
                    Angle = Lerp(-config.MaxAngle, config.MaxAngle, rng),
                    Order = i,
                });
            }

            foreach (var (set, _) in boxSets)
                level.Boxes.Add(new BoxOrder { Kinds = Enumerable.Repeat(set, config.ItemsPerBox).ToList() });
            return level;
        }

        private List<string> UsableIds(string set) =>
            _catalog.GetIdsInSet(set)
                .Where(id => _catalog.GetSprite(id) != null && _catalog.GetShape(id) != null)
                .ToList();

        // Different items of the set while they last, then repeats.
        private static List<string> PickDistinct(List<string> ids, int count, System.Random rng)
        {
            var picked = new List<string>();
            var bag = new List<string>();
            while (picked.Count < count)
            {
                if (bag.Count == 0)
                {
                    bag.AddRange(ids);
                    Shuffle(bag, rng);
                }
                picked.Add(bag[bag.Count - 1]);
                bag.RemoveAt(bag.Count - 1);
            }
            return picked;
        }

        // Area-weighted so big zones get more items.
        private static Rect PickZone(List<Rect> zones, System.Random rng)
        {
            if (zones == null || zones.Count == 0) return new Rect(-400, -400, 800, 800);
            float total = zones.Sum(z => z.width * z.height);
            float pick = (float)rng.NextDouble() * total;
            foreach (var zone in zones)
            {
                pick -= zone.width * zone.height;
                if (pick <= 0) return zone;
            }
            return zones[zones.Count - 1];
        }

        private static float Lerp(float a, float b, System.Random rng) => a + (b - a) * (float)rng.NextDouble();

        private static void Shuffle<T>(IList<T> list, System.Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
