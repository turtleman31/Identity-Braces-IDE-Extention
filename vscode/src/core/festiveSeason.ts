import { TraitIds } from './traitIds';
import { TraitLayer } from './traitLayer';
import { TraitWeight } from './traitTable';

/** When the festive wardrobe comes out by itself. */
export type FestiveMode = 'off' | 'automatic' | 'always';

/**
 * The weights the season adds, in catalogue order.
 *
 * A sprinkling, not the Festive preset: about one brace in four picks something up on top of
 * whatever it already had. Someone who wants the full party has the preset.
 */
export const FESTIVE_OVERLAY: readonly TraitWeight[] = [
    { id: TraitIds.Reindeer, layer: TraitLayer.Creature, percent: 3 },
    { id: TraitIds.Snowman, layer: TraitLayer.Creature, percent: 3 },
    { id: TraitIds.Gingerbread, layer: TraitLayer.Creature, percent: 2 },
    { id: TraitIds.SantaHat, layer: TraitLayer.Costume, percent: 6 },
    { id: TraitIds.FairyLights, layer: TraitLayer.Costume, percent: 3 },
    { id: TraitIds.CandyCane, layer: TraitLayer.Costume, percent: 2 },
    { id: TraitIds.Jumper, layer: TraitLayer.Costume, percent: 2 },
    { id: TraitIds.Snowfall, layer: TraitLayer.Motion, percent: 3 },
    { id: TraitIds.Jingle, layer: TraitLayer.Motion, percent: 2 },
    { id: TraitIds.Snowcap, layer: TraitLayer.Effect, percent: 10 },
    { id: TraitIds.SnowballFight, layer: TraitLayer.Effect, percent: 4 },
    { id: TraitIds.SleighRide, layer: TraitLayer.Effect, percent: 3 },
];

/** 1 December to 6 January, inclusive. Twelfth Night is when the decorations come down. */
export function inSeason(month: number, day: number): boolean {
    return month === 12 || (month === 1 && day <= 6);
}

export function isFestive(mode: FestiveMode, month: number, day: number): boolean {
    return mode === 'always' || (mode === 'automatic' && inSeason(month, day));
}

/**
 * `weights` with the season's bands appended.
 *
 * The overlay works because of where the festive traits sit. Each is the last entry in its
 * layer, and the overlay is appended to the *end* of the weight list — so in each shared
 * layer it becomes bands above everything the user already has. A brace whose roll landed on
 * a wizard hat still lands on it; only a brace that rolled nothing can land in the new bands
 * and get a Santa hat. Effects are rolled one at a time from a stream that advances per
 * entry, so entries appended after the user's own leave every existing roll alone.
 *
 * Only a layer's unused room is ever filled. Pushing a layer past 100 would make the tail of
 * it unreachable, and the scale-down that prevents that reshuffles everyone.
 *
 * Pure, and the date is a parameter of {@link isFestive}, never read here: the parity
 * fixture is generated from this, and must not depend on the day it was generated.
 */
export function applyFestive(weights: readonly TraitWeight[]): TraitWeight[] {
    const result: TraitWeight[] = [...weights];
    const used = [0, 0, 0, 0];
    const wanted = [0, 0, 0, 0];

    for (const weight of weights) {
        const layer = weight.layer as number;
        if (layer < 4 && weight.percent > 0) {
            used[layer] += weight.percent;
        }
    }

    for (const extra of FESTIVE_OVERLAY) {
        const layer = extra.layer as number;
        if (layer < 4) {
            wanted[layer] += extra.percent;
        }
    }

    for (const extra of FESTIVE_OVERLAY) {
        const layer = extra.layer as number;
        let percent = extra.percent;

        if (layer < 4) {
            const room = 100 - used[layer];
            if (room <= 0) {
                continue;
            }

            // Shrunk in proportion when the room is short, and rounded down — the C#
            // original's integer division, which is what the parity fixture holds this to.
            if (wanted[layer] > room) {
                percent = Math.trunc((percent * room) / wanted[layer]);
            }
        }

        if (percent > 0) {
            result.push({ id: extra.id, layer: extra.layer, percent });
        }
    }

    return result;
}
