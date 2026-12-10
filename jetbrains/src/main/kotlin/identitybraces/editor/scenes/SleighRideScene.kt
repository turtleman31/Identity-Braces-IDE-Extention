package identitybraces.editor.scenes

import identitybraces.core.TraitIds
import identitybraces.editor.scenes.Keyframes.Key
import java.awt.AlphaComposite
import java.awt.BasicStroke
import java.awt.Color
import java.awt.Font
import java.awt.Graphics2D
import java.awt.Rectangle
import java.awt.geom.Path2D
import java.awt.geom.RoundRectangle2D
import kotlin.math.max
import kotlin.math.min

/**
 * A sleigh pulled by two braces sets off along the empty end of a line, and takes off.
 *
 * The team are likenesses of the brace that carries the trait — in its colour, with antlers —
 * so it reads as that brace's sleigh rather than a sticker that happened to appear beside
 * it. They are drawn as `}` whatever the brace is, because the point of a closer faces the
 * way they are going. It runs along the line first and only then climbs: rising from the
 * first frame it reads as something floating away, on the flat and then up as a take-off.
 */
class SleighRideScene : Scene {
    override val traitId: String = TraitIds.SLEIGH_RIDE
    override val subjectTraitId: String? = null
    override val durationMs: Long = 3_200

    override fun tryCast(actors: List<SceneActor>, subjects: List<SceneActor>): List<SceneActor>? {
        val owner = actors.firstOrNull { it.roomRight >= REQUIRED_ROOM } ?: return null
        return listOf(owner)
    }

    override fun bounds(cast: List<SceneActor>): Rectangle {
        val owner = cast[0]
        val width = (owner.roomRight + 7) * owner.cellWidth
        val top = owner.textTop - owner.textHeight * 2
        return Rectangle(owner.cellLeft.toInt(), top.toInt(), width.toInt(), (owner.textHeight * 3.5).toInt())
    }

    override fun paint(g: Graphics2D, cast: List<SceneActor>, progress: Double, glyphFont: Font) {
        val owner = cast[0]
        val w = owner.cellWidth
        val h = owner.textHeight
        val t = progress

        val opacity = Keyframes.at(t, Key(0.0, 0.0), Key(0.10, 1.0), Key(0.75, 1.0), Key(1.0, 0.0))
        if (opacity <= 0.01) {
            return
        }

        val travel = max(4, owner.roomRight - 4) * w
        val ox = owner.cellLeft + w * 1.3 + Keyframes.at(t, Key(0.0, 0.0), Key(1.0, travel, Keyframes::easeIn))
        val oy = owner.textTop + Keyframes.at(t, Key(0.0, 0.0), Key(0.35, 0.0), Key(1.0, -h * 1.4, Keyframes::easeIn))

        val g2 = g.create() as Graphics2D
        try {
            g2.composite = AlphaComposite.SrcOver.derive(opacity.toFloat())

            // The sleigh: a high seat back, a low body, a present on board, a curled runner.
            box(g2, SLEIGH_RED, ox, oy + h * 0.12, w * 0.35, h * 0.50)
            box(g2, SLEIGH_RED, ox, oy + h * 0.40, w * 1.40, h * 0.25)
            box(g2, PRESENT, ox + w * 0.55, oy + h * 0.20, w * 0.42, h * 0.20)
            box(g2, GOLD, ox + w * 0.72, oy + h * 0.20, w * 0.08, h * 0.20)

            line(g2, GOLD, max(1.0, h * 0.06), ox, oy, -w * 0.1 to h * 0.78, w * 1.5 to h * 0.78, w * 1.7 to h * 0.58)
            line(g2, REIN, max(0.8, h * 0.04), ox, oy, w * 1.4 to h * 0.44, w * 2.0 to h * 0.50)

            // The team. A glyph's top sits where its cell's text top is, so each is drawn
            // from the owner's baseline, offset by however far the sleigh has climbed.
            g2.font = glyphFont
            for (i in 0 until 2) {
                val x = w * (2.0 + i * 1.1)
                g2.color = owner.color
                g2.drawString("}", (ox + x).toFloat(), (owner.baselineY + (oy - owner.textTop)).toFloat())

                val cx = x + w * 0.45
                val stroke = max(1.0, h * 0.05)
                line(g2, ANTLER, stroke, ox, oy, cx to h * 0.18, cx - w * 0.10 to -h * 0.12)
                line(g2, ANTLER, stroke, ox, oy, cx - w * 0.06 to -h * 0.02, cx + w * 0.18 to -h * 0.10)
            }
        } finally {
            g2.dispose()
        }
    }

    private fun box(g: Graphics2D, color: Color, x: Double, y: Double, width: Double, height: Double) {
        val radius = min(width, height) * 0.4
        g.color = color
        g.fill(RoundRectangle2D.Double(x, y, width, height, radius, radius))
    }

    private fun line(g: Graphics2D, color: Color, thickness: Double, ox: Double, oy: Double, vararg points: Pair<Double, Double>) {
        val path = Path2D.Double()
        path.moveTo(ox + points[0].first, oy + points[0].second)
        for (i in 1 until points.size) {
            path.lineTo(ox + points[i].first, oy + points[i].second)
        }

        g.color = color
        g.stroke = BasicStroke(thickness.toFloat(), BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND)
        g.draw(path)
    }

    companion object {
        /** Empty columns needed to the right: the sleigh and team are four cells long. */
        private const val REQUIRED_ROOM = 10

        private val SLEIGH_RED = Color(0xC8, 0x28, 0x2E)
        private val GOLD = Color(0xE8, 0xC4, 0x5A)
        private val PRESENT = Color(0x2F, 0x8F, 0x4E)
        private val REIN = Color(0x6B, 0x4A, 0x2B)
        private val ANTLER = Color(0xA0, 0x70, 0x3C)
    }
}
