package identitybraces.editor.scenes

import identitybraces.core.TraitIds
import identitybraces.editor.scenes.Keyframes.Key
import java.awt.AlphaComposite
import java.awt.BasicStroke
import java.awt.Color
import java.awt.Font
import java.awt.Graphics2D
import java.awt.Rectangle
import java.awt.geom.Ellipse2D
import kotlin.math.PI
import kotlin.math.abs
import kotlin.math.cos
import kotlin.math.max
import kotlin.math.min
import kotlin.math.sin

/**
 * Two braces on the same line lob snowballs at each other over the code between them.
 *
 * One throw each way, and each lands with a splat. The left brace always throws first, so
 * the scene reads the way the line does. The snowballs are white with a blue-grey rim: plain
 * white would be invisible on a light theme, and a snowball fight nobody can see is just two
 * braces sitting still. The Visual Studio extension's timings, unchanged.
 */
class SnowballFightScene : Scene {
    override val traitId: String = TraitIds.SNOWBALL_FIGHT
    override val subjectTraitId: String? = null
    override val durationMs: Long = 2_800

    /** Two braces on one line, far enough apart for an arc. The left one first. */
    override fun tryCast(actors: List<SceneActor>, subjects: List<SceneActor>): List<SceneActor>? {
        for (i in actors.indices) {
            for (j in i + 1 until actors.size) {
                if (actors[i].lineStart != actors[j].lineStart) {
                    continue
                }

                val separation = abs(actors[i].column - actors[j].column)
                if (separation < MIN_SEPARATION || separation > MAX_SEPARATION) {
                    continue
                }

                return if (actors[i].column < actors[j].column) listOf(actors[i], actors[j]) else listOf(actors[j], actors[i])
            }
        }

        return null
    }

    override fun bounds(cast: List<SceneActor>): Rectangle {
        val left = min(cast[0].cellLeft, cast[1].cellLeft) - cast[0].cellWidth * 2
        val right = max(cast[0].cellLeft, cast[1].cellLeft) + cast[0].cellWidth * 3
        val top = cast[0].textTop - cast[0].textHeight * 1.6
        return Rectangle(left.toInt(), top.toInt(), (right - left).toInt(), (cast[0].textHeight * 3.2).toInt())
    }

    override fun paint(g: Graphics2D, cast: List<SceneActor>, progress: Double, glyphFont: Font) {
        throwBall(g, cast[0], cast[1], 0.06, progress)
        throwBall(g, cast[1], cast[0], 0.52, progress)
    }

    /** One snowball, from one brace's hand to the other's face, then a splat. */
    private fun throwBall(g: Graphics2D, from: SceneActor, to: SceneActor, start: Double, t: Double) {
        val land = start + 0.30
        splat(g, to, land, t)

        if (t < start || t >= land) {
            return
        }

        val size = max(2.5, from.cellWidth * 0.45)
        val reach = to.cellCenterX - from.cellCenterX
        val peak = min(from.textHeight, abs(reach) * 0.3) + from.textHeight * 0.2

        val dx = Keyframes.at(t, Key(start, 0.0), Key(land, reach))
        val dy = Keyframes.at(
            t,
            Key(start, 0.0),
            Key((start + land) / 2, -peak, Keyframes::easeOut),
            Key(land, 0.0, Keyframes::easeIn),
        )

        ball(g, from.cellCenterX - size / 2 + dx, from.textTop + from.textHeight * 0.25 + dy, size, max(0.8, size * 0.14), 1.0)
    }

    /** Four flecks bursting outward from where the snowball hit, and melting. */
    private fun splat(g: Graphics2D, at: SceneActor, start: Double, t: Double) {
        val end = min(1.0, start + 0.14)
        if (t < start || t >= end) {
            return
        }

        val size = max(1.5, at.cellWidth * 0.24)
        val spread = at.cellWidth * 0.8
        val opacity = Keyframes.at(t, Key(start, 0.95), Key(end, 0.0))
        val out = Keyframes.at(t, Key(start, 0.0), Key(end, 1.0, Keyframes::easeOut))

        for (i in 0 until 4) {
            val angle = -PI / 2 + (i - 1.5) * 0.9
            val x = at.cellCenterX - size / 2 + cos(angle) * spread * out
            val y = at.textTop + at.textHeight * 0.3 + sin(angle) * spread * out
            ball(g, x, y, size, 0.6, opacity)
        }
    }

    private fun ball(g: Graphics2D, x: Double, y: Double, size: Double, rim: Double, opacity: Double) {
        if (opacity <= 0.01) {
            return
        }

        val g2 = g.create() as Graphics2D
        try {
            g2.composite = AlphaComposite.SrcOver.derive(opacity.toFloat())
            val shape = Ellipse2D.Double(x, y, size, size)
            g2.color = SNOW
            g2.fill(shape)
            g2.color = RIM
            g2.stroke = BasicStroke(rim.toFloat())
            g2.draw(shape)
        } finally {
            g2.dispose()
        }
    }

    companion object {
        /** Closer than this and the arc is too short to read as a throw. */
        private const val MIN_SEPARATION = 3

        /** Further than this and both ends cannot be taken in together. */
        private const val MAX_SEPARATION = 30

        private val SNOW = Color(0xF4, 0xF8, 0xFC)
        private val RIM = Color(0x9D, 0xB4, 0xC8)
    }
}
