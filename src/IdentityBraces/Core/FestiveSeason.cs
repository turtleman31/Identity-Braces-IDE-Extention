using System.Collections.Generic;

namespace IdentityBraces.Core
{
    /// <summary>When the festive wardrobe comes out by itself.</summary>
    /// <remarks>Public only because the options page shows it in a property grid.</remarks>
    public enum FestiveMode
    {
        /// <summary>Never. Festive traits still work if you turn them up yourself.</summary>
        Off = 0,

        /// <summary>From 1 December to 6 January, and not otherwise.</summary>
        Automatic = 1,

        /// <summary>All year. Someone will want this.</summary>
        Always = 2,
    }

    /// <summary>
    /// Dresses some of the braces for Christmas without changing any of the others.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The overlay works because of where the festive traits sit. Each is the last entry in its
    /// layer, and the overlay's weights are appended to the <em>end</em> of the weight list —
    /// so in each shared layer they become bands above everything the user already has. A
    /// brace whose roll landed on a wizard hat still lands on it. Only a brace that rolled
    /// nothing at all can land in the new bands and get a Santa hat. On 7 January the bands
    /// disappear and those braces go back to plain clothes; nothing else on screen moves,
    /// either way.
    /// </para>
    /// <para>
    /// The same holds for effects: they are rolled one at a time from a stream that advances
    /// per entry, so entries appended after the user's own leave every existing roll alone.
    /// </para>
    /// <para>
    /// The overlay only ever fills a layer's <em>unused</em> room. Pushing a layer past 100
    /// would trip the scale-down that keeps the tail of a layer reachable, and scaling
    /// reshuffles everyone. A layer already at 100 simply gets no Christmas.
    /// </para>
    /// <para>
    /// Deliberately pure: the date is a parameter, never read here. Core is what the parity
    /// fixture is generated from, and a fixture that depended on the day it was generated
    /// would fail every test run in January.
    /// </para>
    /// </remarks>
    internal static class FestiveSeason
    {
        /// <summary>
        /// The weights the season adds, in catalogue order.
        /// </summary>
        /// <remarks>
        /// A sprinkling, not the Festive preset: about one brace in four picks something up on
        /// top of whatever it already had. Someone who wants the full party has the preset.
        /// </remarks>
        public static readonly IList<TraitWeight> Overlay = new List<TraitWeight>
        {
            new TraitWeight { Id = TraitIds.Reindeer, Layer = TraitLayer.Creature, Percent = 3 },
            new TraitWeight { Id = TraitIds.Snowman, Layer = TraitLayer.Creature, Percent = 3 },
            new TraitWeight { Id = TraitIds.Gingerbread, Layer = TraitLayer.Creature, Percent = 2 },
            new TraitWeight { Id = TraitIds.SantaHat, Layer = TraitLayer.Costume, Percent = 6 },
            new TraitWeight { Id = TraitIds.FairyLights, Layer = TraitLayer.Costume, Percent = 3 },
            new TraitWeight { Id = TraitIds.CandyCane, Layer = TraitLayer.Costume, Percent = 2 },
            new TraitWeight { Id = TraitIds.Jumper, Layer = TraitLayer.Costume, Percent = 2 },
            new TraitWeight { Id = TraitIds.Snowfall, Layer = TraitLayer.Motion, Percent = 3 },
            new TraitWeight { Id = TraitIds.Jingle, Layer = TraitLayer.Motion, Percent = 2 },
            new TraitWeight { Id = TraitIds.Snowcap, Layer = TraitLayer.Effect, Percent = 10 },
            new TraitWeight { Id = TraitIds.SnowballFight, Layer = TraitLayer.Effect, Percent = 4 },
            new TraitWeight { Id = TraitIds.SleighRide, Layer = TraitLayer.Effect, Percent = 3 },
        };

        /// <summary>1 December to 6 January, inclusive. Twelfth Night is when the decorations come down.</summary>
        public static bool InSeason(int month, int day)
        {
            return month == 12 || (month == 1 && day <= 6);
        }

        public static bool IsActive(FestiveMode mode, int month, int day)
        {
            return mode == FestiveMode.Always || (mode == FestiveMode.Automatic && InSeason(month, day));
        }

        /// <summary>
        /// <paramref name="weights"/> with the season's bands appended.
        /// </summary>
        /// <remarks>
        /// Returns a new list. The input is the user's own table and is never edited, so the
        /// options page goes on showing what they chose rather than what December added.
        /// </remarks>
        public static IList<TraitWeight> Apply(IList<TraitWeight> weights)
        {
            var result = new List<TraitWeight>(weights == null ? Overlay.Count : weights.Count + Overlay.Count);
            if (weights != null)
            {
                result.AddRange(weights);
            }

            var used = new int[4];
            var wanted = new int[4];

            if (weights != null)
            {
                for (int i = 0; i < weights.Count; i++)
                {
                    int layer = (int)weights[i].Layer;
                    if (layer < 4 && weights[i].Percent > 0)
                    {
                        used[layer] += weights[i].Percent;
                    }
                }
            }

            for (int i = 0; i < Overlay.Count; i++)
            {
                int layer = (int)Overlay[i].Layer;
                if (layer < 4)
                {
                    wanted[layer] += Overlay[i].Percent;
                }
            }

            for (int i = 0; i < Overlay.Count; i++)
            {
                TraitWeight extra = Overlay[i];
                int layer = (int)extra.Layer;
                int percent = extra.Percent;

                if (layer < 4)
                {
                    int room = 100 - used[layer];
                    if (room <= 0)
                    {
                        continue;
                    }

                    // Shrunk in proportion when the room is short, so a nearly-full layer gets
                    // a little of everything rather than all of the first trait and none of the
                    // rest. Rounded down: the overlay must never be the thing that tips a
                    // layer over 100.
                    if (wanted[layer] > room)
                    {
                        percent = percent * room / wanted[layer];
                    }
                }

                if (percent > 0)
                {
                    result.Add(new TraitWeight { Id = extra.Id, Layer = extra.Layer, Percent = percent });
                }
            }

            return result;
        }
    }
}
