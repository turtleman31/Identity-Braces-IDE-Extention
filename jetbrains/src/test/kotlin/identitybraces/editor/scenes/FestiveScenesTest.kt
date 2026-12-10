package identitybraces.editor.scenes

import org.junit.jupiter.api.Assertions.assertEquals
import org.junit.jupiter.api.Assertions.assertNotNull
import org.junit.jupiter.api.Assertions.assertNull
import org.junit.jupiter.api.Assertions.assertTrue
import org.junit.jupiter.api.Test
import java.awt.Color
import java.awt.Font
import java.awt.image.BufferedImage

/**
 * The two Christmas scenes, cast and painted without an editor.
 *
 * A scene is a pure function of its cast and a progress value, so it can be checked frame by
 * frame on a bare image: who gets cast, and whether anything lands where it should at a
 * moment when something should be in the air.
 */
class FestiveScenesTest {
    private val cell = 8.0
    private val textHeight = 16.0
    private val font = Font(Font.MONOSPACED, Font.PLAIN, 13)

    private fun actor(column: Int, line: Int = 0, roomRight: Int = 0, character: Char = '{'): SceneActor {
        val top = 40.0 + line * textHeight
        return SceneActor(
            position = line * 100 + column,
            lineStart = line * 100,
            column = column,
            character = character,
            cellLeft = column * cell,
            cellWidth = cell,
            textTop = top,
            textHeight = textHeight,
            baselineY = top + textHeight * 0.82,
            roomRight = roomRight,
            roomLeft = 0,
            color = Color(0x13, 0x7D, 0xE9),
            identity = 0x1234uL + column.toULong(),
        )
    }

    /** Pixels painted in a column range, at one moment of the scene. */
    private fun painted(scene: Scene, cast: List<SceneActor>, progress: Double, fromX: Int, toX: Int): Int {
        val image = BufferedImage(400, 120, BufferedImage.TYPE_INT_ARGB)
        val g = image.createGraphics()
        try {
            scene.paint(g, cast, progress, font)
        } finally {
            g.dispose()
        }

        var count = 0
        for (y in 0 until image.height) {
            for (x in fromX.coerceAtLeast(0) until toX.coerceAtMost(image.width)) {
                if ((image.getRGB(x, y) ushr 24) > 0) {
                    count++
                }
            }
        }

        return count
    }

    @Test
    fun `a snowball fight casts two braces on one line, left first`() {
        val scene = SnowballFightScene()
        val right = actor(20)
        val left = actor(6)

        val cast = scene.tryCast(listOf(right, left), emptyList())
        assertNotNull(cast)
        assertEquals(listOf(6, 20), cast!!.map { it.column })
    }

    @Test
    fun `a snowball fight needs room for an arc, and both ends in view`() {
        val scene = SnowballFightScene()
        assertNull(scene.tryCast(listOf(actor(4), actor(6)), emptyList()), "two columns apart is too close")
        assertNull(scene.tryCast(listOf(actor(0), actor(40)), emptyList()), "forty apart is too far")
        assertNull(scene.tryCast(listOf(actor(4, line = 0), actor(12, line = 1)), emptyList()), "different lines")
    }

    @Test
    fun `a snowball is in the air between the two braces mid-throw`() {
        val scene = SnowballFightScene()
        val cast = scene.tryCast(listOf(actor(4), actor(24)), emptyList())!!

        // Nothing has been thrown yet at the very start.
        assertEquals(0, painted(scene, cast, 0.0, 0, 400))

        // Halfway through the first throw the ball is between them, clear of both braces.
        val between = painted(scene, cast, 0.21, (cast[0].cellLeft + cell * 2).toInt(), cast[1].cellLeft.toInt())
        assertTrue(between > 4, "the first snowball should be in flight, found $between pixels")

        // And the return throw lands back on the left.
        val back = painted(scene, cast, 0.67, (cast[0].cellLeft + cell * 2).toInt(), cast[1].cellLeft.toInt())
        assertTrue(back > 4, "the return snowball should be in flight, found $back pixels")
    }

    @Test
    fun `a sleigh only sets off with ten clear columns`() {
        val scene = SleighRideScene()
        assertNull(scene.tryCast(listOf(actor(4, roomRight = 9)), emptyList()))
        assertNotNull(scene.tryCast(listOf(actor(4, roomRight = 9), actor(30, roomRight = 12)), emptyList()))
    }

    @Test
    fun `the sleigh is drawn to the right of its brace and inside its bounds`() {
        val scene = SleighRideScene()
        val owner = actor(4, roomRight = 20, character = '}')
        val cast = scene.tryCast(listOf(owner), emptyList())!!
        val bounds = scene.bounds(cast)

        val right = painted(scene, cast, 0.3, (owner.cellLeft + cell).toInt(), 400)
        assertTrue(right > 20, "the sleigh and team should be on the line, found $right pixels")

        val outside = painted(scene, cast, 0.3, 0, bounds.x) + painted(scene, cast, 0.3, bounds.x + bounds.width, 400)
        assertEquals(0, outside, "nothing should be drawn outside the bounds the director repaints")

        assertEquals(0, painted(scene, cast, 0.0, 0, 400), "it fades in rather than appearing")
    }
}
