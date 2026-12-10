package identitybraces.core

/** When the festive wardrobe comes out by itself. */
enum class FestiveMode {
    /** Never. Festive traits still work if you turn them up yourself. */
    Off,

    /** From 1 December to 6 January, and not otherwise. */
    Automatic,

    /** All year. Someone will want this. */
    Always,
}

/**
 * Dresses some of the braces for Christmas without changing any of the others.
 *
 * The overlay works because of where the festive traits sit. Each is the last entry in its
 * layer, and the overlay's weights are appended to the *end* of the weight list — so in each
 * shared layer they become bands above everything the user already has. A brace whose roll
 * landed on a wizard hat still lands on it; only a brace that rolled nothing can land in the
 * new bands and get a Santa hat. Effects are rolled one at a time from a stream that advances
 * per entry, so entries appended after the user's own leave every existing roll alone.
 *
 * Only a layer's unused room is ever filled. Pushing a layer past 100 would make the tail of
 * it unreachable, and the scale-down that prevents that reshuffles everyone.
 *
 * Pure: the date is a parameter, never read here. The parity fixture is generated from the C#
 * original of this, and must not depend on the day it was generated.
 */
object FestiveSeason {
    /**
     * The weights the season adds, in catalogue order. A sprinkling, not the Festive preset:
     * about one brace in four picks something up on top of whatever it already had.
     */
    val overlay: List<TraitWeight> = listOf(
        TraitWeight(TraitIds.REINDEER, TraitLayer.Creature, 3),
        TraitWeight(TraitIds.SNOWMAN, TraitLayer.Creature, 3),
        TraitWeight(TraitIds.GINGERBREAD, TraitLayer.Creature, 2),
        TraitWeight(TraitIds.SANTA_HAT, TraitLayer.Costume, 6),
        TraitWeight(TraitIds.FAIRY_LIGHTS, TraitLayer.Costume, 3),
        TraitWeight(TraitIds.CANDY_CANE, TraitLayer.Costume, 2),
        TraitWeight(TraitIds.JUMPER, TraitLayer.Costume, 2),
        TraitWeight(TraitIds.SNOWFALL, TraitLayer.Motion, 3),
        TraitWeight(TraitIds.JINGLE, TraitLayer.Motion, 2),
        TraitWeight(TraitIds.SNOWCAP, TraitLayer.Effect, 10),
        TraitWeight(TraitIds.SNOWBALL_FIGHT, TraitLayer.Effect, 4),
        TraitWeight(TraitIds.SLEIGH_RIDE, TraitLayer.Effect, 3),
    )

    /** 1 December to 6 January, inclusive. Twelfth Night is when the decorations come down. */
    fun inSeason(month: Int, day: Int): Boolean = month == 12 || (month == 1 && day <= 6)

    fun isActive(mode: FestiveMode, month: Int, day: Int): Boolean =
        mode == FestiveMode.Always || (mode == FestiveMode.Automatic && inSeason(month, day))

    /** [weights] with the season's bands appended. A new list; the input is never edited. */
    fun apply(weights: List<TraitWeight>): List<TraitWeight> {
        val result = ArrayList<TraitWeight>(weights.size + overlay.size)
        result.addAll(weights)

        val used = IntArray(4)
        val wanted = IntArray(4)

        for (weight in weights) {
            val layer = weight.layer.ordinal
            if (layer < 4 && weight.percent > 0) {
                used[layer] += weight.percent
            }
        }

        for (extra in overlay) {
            val layer = extra.layer.ordinal
            if (layer < 4) {
                wanted[layer] += extra.percent
            }
        }

        for (extra in overlay) {
            val layer = extra.layer.ordinal
            var percent = extra.percent

            if (layer < 4) {
                val room = 100 - used[layer]
                if (room <= 0) {
                    continue
                }

                // Shrunk in proportion when the room is short, and rounded down — the C#
                // original's integer division, which is what the parity fixture holds this to.
                if (wanted[layer] > room) {
                    percent = percent * room / wanted[layer]
                }
            }

            if (percent > 0) {
                result.add(TraitWeight(extra.id, extra.layer, percent))
            }
        }

        return result
    }
}
