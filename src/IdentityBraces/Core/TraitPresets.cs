using System.Collections.Generic;

namespace IdentityBraces.Core
{
    /// <summary>A named set of trait weights.</summary>
    internal sealed class TraitPreset
    {
        public string Id;
        public string Name;
        public string Description;

        /// <summary>Explicit weights. Anything not listed is zero.</summary>
        public Dictionary<string, int> Weights;
    }

    /// <summary>
    /// Bundles that set every weight at once.
    /// </summary>
    /// <remarks>
    /// Ninety-eight individual percentages is not a settings page, it is a spreadsheet. A
    /// preset is how someone gets a coherent look without reading the whole catalogue, and
    /// picking one is still just a write to the same weight table — so a preset can be
    /// applied and then adjusted, rather than being a mode you are locked into.
    /// </remarks>
    internal static class TraitPresets
    {
        public static readonly IList<TraitPreset> All = new List<TraitPreset>
        {
            new TraitPreset
            {
                Id = "off",
                Name = "Off",
                Description = "Colours only. Every brace keeps its own glyph.",
                Weights = new Dictionary<string, int>(),
            },

            new TraitPreset
            {
                Id = "default",
                Name = "Default",
                Description = "What the extension shipped with: a few questions, some colour cycling, the occasional cat.",
                Weights = new Dictionary<string, int>
                {
                    { TraitIds.Question, 6 },
                    { TraitIds.ColourCycle, 8 },
                    { TraitIds.Catgirl, 4 },
                    { TraitIds.ThighHighs, 4 },
                },
            },

            new TraitPreset
            {
                Id = "menagerie",
                Name = "Menagerie",
                Description = "Creatures and costumes across the board, but nothing that moves much.",
                Weights = BuildMenagerie(),
            },

            new TraitPreset
            {
                Id = "restless",
                Name = "Restless",
                Description = "Everything on the motion layer, spread evenly. Nothing on screen holds still.",
                Weights = BuildLayerSpread(TraitLayer.Motion, 90),
            },

            new TraitPreset
            {
                Id = "unusable",
                Name = "Unusable",
                Description = "Every layer saturated. This is the setting the extension was designed for.",
                Weights = BuildUnusable(),
            },

            new TraitPreset
            {
                Id = "festive",
                Name = "Festive",
                Description = "Reindeer, snowmen, Santa hats and fairy lights, with snow settling on top. Snowball fights and sleigh rides wherever there is room.",
                Weights = BuildFestive(),
            },
        };

        public static TraitPreset Find(string id)
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i].Id == id)
                {
                    return All[i];
                }
            }

            return null;
        }

        private static Dictionary<string, int> BuildMenagerie()
        {
            var weights = Merge(
                BuildLayerSpread(TraitLayer.Creature, 70),
                BuildLayerSpread(TraitLayer.Costume, 55));

            weights[TraitIds.Question] = 5;
            weights[TraitIds.ColourCycle] = 10;
            return weights;
        }

        /// <summary>
        /// The Christmas wardrobe, plus a few older traits that were already dressed for it.
        /// </summary>
        /// <remarks>
        /// Set by hand rather than spread, because it is a costume party rather than a
        /// saturation test: Santa hats should outnumber jumpers, and the snow should be on
        /// more braces than anything else. Each shared layer stays well under 100, so a brace
        /// in plain clothes is still the commonest thing on screen.
        /// </remarks>
        private static Dictionary<string, int> BuildFestive()
        {
            return new Dictionary<string, int>
            {
                { TraitIds.Question, 3 },

                { TraitIds.Reindeer, 8 },
                { TraitIds.Snowman, 8 },
                { TraitIds.Gingerbread, 6 },
                { TraitIds.Penguin, 4 },
                { TraitIds.Angel, 3 },

                { TraitIds.SantaHat, 12 },
                { TraitIds.FairyLights, 8 },
                { TraitIds.Jumper, 6 },
                { TraitIds.CandyCane, 5 },
                { TraitIds.Scarf, 4 },
                { TraitIds.Beanie, 4 },

                { TraitIds.Snowfall, 8 },
                { TraitIds.Jingle, 5 },
                { TraitIds.Sparkle, 3 },

                { TraitIds.Snowcap, 18 },
                { TraitIds.Seasonal, 8 },
                { TraitIds.SnowballFight, 8 },
                { TraitIds.SleighRide, 6 },
            };
        }

        private static Dictionary<string, int> BuildUnusable()
        {
            var weights = Merge(
                BuildLayerSpread(TraitLayer.Creature, 85),
                BuildLayerSpread(TraitLayer.Costume, 85),
                BuildLayerSpread(TraitLayer.Motion, 85),
                BuildLayerSpread(TraitLayer.Body, 45));

            // Effects roll independently rather than sharing a band, so they are set per
            // trait rather than spread across a budget.
            weights[TraitIds.Fire] = 8;
            weights[TraitIds.Tilted] = 25;
            weights[TraitIds.Shadow] = 20;
            weights[TraitIds.GradientFill] = 20;
            weights[TraitIds.BoldItalic] = 20;
            weights[TraitIds.Underline] = 10;
            weights[TraitIds.Distressed] = 12;
            return weights;
        }

        /// <summary>
        /// Divides a budget evenly across every trait on one layer.
        /// </summary>
        /// <remarks>
        /// Layers other than Effect share a single 0-100 roll, so their weights have to sum to
        /// the budget rather than each being an independent chance. Spreading rather than
        /// setting each to the budget is what stops the first trait in the list swallowing
        /// every brace.
        /// <para>
        /// Festive traits are skipped. Counting them would have shrunk every other trait's
        /// share the day they were added, and anyone re-applying Menagerie or Unusable would
        /// have had every brace on screen reshuffled by a Christmas update they never asked
        /// for.
        /// </para>
        /// </remarks>
        private static Dictionary<string, int> BuildLayerSpread(TraitLayer layer, int budget)
        {
            var members = new List<TraitInfo>();
            for (int i = 0; i < TraitCatalog.All.Count; i++)
            {
                if (TraitCatalog.All[i].Layer == layer && !TraitCatalog.All[i].Festive)
                {
                    members.Add(TraitCatalog.All[i]);
                }
            }

            var weights = new Dictionary<string, int>();
            if (members.Count == 0)
            {
                return weights;
            }

            int each = budget / members.Count;
            if (each < 1)
            {
                each = 1;
            }

            for (int i = 0; i < members.Count; i++)
            {
                weights[members[i].Id] = each;
            }

            return weights;
        }

        private static Dictionary<string, int> Merge(params Dictionary<string, int>[] parts)
        {
            var merged = new Dictionary<string, int>();
            for (int i = 0; i < parts.Length; i++)
            {
                foreach (KeyValuePair<string, int> pair in parts[i])
                {
                    merged[pair.Key] = pair.Value;
                }
            }

            return merged;
        }
    }
}
