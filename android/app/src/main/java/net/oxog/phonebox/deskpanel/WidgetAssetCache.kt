package net.oxog.phonebox.deskpanel

import java.io.ByteArrayOutputStream
import java.io.File
import java.io.IOException
import java.io.InputStream
import java.security.MessageDigest

/**
 * The pictures of Custom HTML widgets (#1777) kept on the phone, so a start of the app does not download them again.
 * WebView keeps nothing it got from shouldInterceptRequest, whatever its cache headers say. A picture is asked for by the
 * SHA-256 of its bytes, which is also its file name and is checked on the way in and out: a file cut short is downloaded
 * again, and pictures of several computers cannot be mixed up. The folder is the app's cache: Android may empty it.
 */
class WidgetAssetCache(private val dir: File, private val maxTotal: Long = 64L * 1024 * 1024) {

    /** The kept picture, or null when there is none (or its file is damaged). */
    fun get(hash: String): ByteArray? {
        if (!valid(hash)) return null
        val file = File(dir, hash)
        val bytes = try { if (file.length() in 1..MAX_BYTES) file.readBytes() else null } catch (_: IOException) { null }
        if (bytes == null || sha256(bytes) != hash) {
            file.delete()
            return null
        }
        file.setLastModified(System.currentTimeMillis()) // the oldest use goes first
        return bytes
    }

    /** Reads the agent's answer to its end and keeps it; null when it is not the picture [hash] names. */
    fun put(hash: String, body: InputStream): ByteArray? {
        if (!valid(hash)) return null
        val bytes = readBounded(body) ?: return null
        if (sha256(bytes) != hash) return null
        // several pictures load at once: a file of its own, then moved into place. A full disk only means no copy.
        try {
            dir.mkdirs()
            val tmp = File.createTempFile("new", ".tmp", dir)
            try {
                tmp.writeBytes(bytes)
                tmp.renameTo(File(dir, hash))
            } finally {
                tmp.delete()
            }
            trim()
        } catch (_: IOException) {
        }
        return bytes
    }

    @Synchronized
    private fun trim() {
        val files = dir.listFiles()?.filter { valid(it.name) } ?: return
        var total = files.sumOf { it.length() }
        if (total <= maxTotal) return
        for ((file, _) in files.map { it to it.lastModified() }.sortedBy { it.second }) {
            total -= file.length()
            file.delete()
            if (total <= maxTotal) return
        }
    }

    companion object {
        /** The agent takes pictures up to this size (WidgetAssets.MaxBytes). */
        const val MAX_BYTES = 1024L * 1024

        private fun valid(hash: String) = hash.length == 64 && hash.all { it in '0'..'9' || it in 'a'..'f' }

        private fun sha256(bytes: ByteArray): String =
            MessageDigest.getInstance("SHA-256").digest(bytes).joinToString("") { "%02x".format(java.util.Locale.ROOT, it.toInt() and 0xff) }

        private fun readBounded(body: InputStream): ByteArray? {
            val out = ByteArrayOutputStream()
            val buf = ByteArray(16 * 1024)
            while (true) {
                val n = body.read(buf)
                if (n < 0) return out.toByteArray()
                if (out.size() + n > MAX_BYTES) return null
                out.write(buf, 0, n)
            }
        }

        /** The agent stores only these three, known by their first bytes. */
        fun mimeOf(b: ByteArray): String = when {
            b.size > 2 && b[0] == 0xFF.toByte() && b[1] == 0xD8.toByte() -> "image/jpeg"
            b.size > 3 && b[0] == 0x89.toByte() && b[1] == 'P'.code.toByte() -> "image/png"
            else -> "image/webp"
        }
    }
}
