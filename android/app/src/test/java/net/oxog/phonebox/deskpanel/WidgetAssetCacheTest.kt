package net.oxog.phonebox.deskpanel

import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Rule
import org.junit.Test
import org.junit.rules.TemporaryFolder
import java.io.File
import java.security.MessageDigest

/** #1777: a Custom HTML widget's picture is downloaded once, and only ever kept under the hash of its own bytes. */
class WidgetAssetCacheTest {
    @get:Rule val folder = TemporaryFolder()

    private fun picture(seed: Int, size: Int = 100) = ByteArray(size) { (it * 7 + seed).toByte() }
    private fun hash(b: ByteArray) = MessageDigest.getInstance("SHA-256").digest(b).joinToString("") { "%02x".format(it.toInt() and 0xff) }

    @Test
    fun aPictureIsKeptAcrossStarts() {
        val dir = File(folder.root, "assets")
        val p = picture(1)
        assertNull(WidgetAssetCache(dir).get(hash(p)))
        assertArrayEquals(p, WidgetAssetCache(dir).put(hash(p), p.inputStream()))
        assertArrayEquals(p, WidgetAssetCache(dir).get(hash(p)))
        assertEquals(listOf(hash(p)), dir.list()!!.toList()) // no temporary file left
    }

    @Test
    fun otherBytesAreNeitherShownNorKept() {
        val cache = WidgetAssetCache(folder.root)
        assertNull(cache.put(hash(picture(1)), picture(2).inputStream()))
        assertNull(cache.put(hash(picture(1)), picture(1).copyOf(50).inputStream())) // cut off
        val big = picture(3, WidgetAssetCache.MAX_BYTES.toInt() + 1)
        assertNull(cache.put(hash(big), big.inputStream()))
        assertEquals(0, folder.root.list()!!.size)
    }

    @Test
    fun aDamagedFileIsDroppedAndLoadedAgain() {
        val cache = WidgetAssetCache(folder.root)
        val p = picture(1)
        cache.put(hash(p), p.inputStream())
        File(folder.root, hash(p)).writeBytes(p.copyOf(10))
        assertNull(cache.get(hash(p)))
        assertFalse(File(folder.root, hash(p)).exists())
        assertArrayEquals(p, cache.put(hash(p), p.inputStream()))
    }

    @Test
    fun aNameThatIsNotAHashIsNeverAPath() {
        val outside = File(folder.root, "secret").apply { writeText("x") }
        val cache = WidgetAssetCache(File(folder.root, "assets"))
        for (bad in listOf("", "../secret", "A".repeat(64), "a".repeat(63))) {
            assertNull(cache.get(bad))
            assertNull(cache.put(bad, picture(1).inputStream()))
        }
        assertTrue(outside.exists())
    }

    @Test
    fun theLeastRecentlyUsedGoesWhenFull() {
        val cache = WidgetAssetCache(folder.root, maxTotal = 250)
        val (a, b, c) = listOf(picture(1), picture(2), picture(3))
        cache.put(hash(a), a.inputStream())
        cache.put(hash(b), b.inputStream())
        File(folder.root, hash(a)).setLastModified(1_000_000)
        File(folder.root, hash(b)).setLastModified(2_000_000)
        assertArrayEquals(a, cache.get(hash(a))) // used now, so b is the oldest
        cache.put(hash(c), c.inputStream())
        assertNull(cache.get(hash(b)))
        assertArrayEquals(a, cache.get(hash(a)))
        assertArrayEquals(c, cache.get(hash(c)))
    }

    @Test
    fun theTypeComesFromTheBytes() {
        assertEquals("image/png", WidgetAssetCache.mimeOf(byteArrayOf(0x89.toByte(), 'P'.code.toByte(), 'N'.code.toByte(), 'G'.code.toByte())))
        assertEquals("image/jpeg", WidgetAssetCache.mimeOf(byteArrayOf(0xFF.toByte(), 0xD8.toByte(), 0xFF.toByte())))
        assertEquals("image/webp", WidgetAssetCache.mimeOf("RIFF....WEBP".toByteArray()))
    }
}
