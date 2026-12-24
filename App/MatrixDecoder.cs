using System;

// Finds and validates the addon's 16x16 pixel packet inside a small screen capture.
static class MatrixDecoder {
    const int PacketWidth = 16;
    static int Bits(byte[] pixels, int stride, int x, int y) {
        int i = y * stride + x * 4;
        return (pixels[i + 2] >= 128 ? 1 : 0) |
               (pixels[i + 1] >= 128 ? 2 : 0) |
               (pixels[i] >= 128 ? 4 : 0);
    }
    static bool TryPacket(byte[] pixels, int stride, int x, int y, out byte[] data) {
        data = null;
        if (Bits(pixels, stride, x, y) != 6 || Bits(pixels, stride, x + 1, y) != 0 ||
            Bits(pixels, stride, x + 2, y) != 1 || Bits(pixels, stride, x + 3, y) != 4 ||
            Bits(pixels, stride, x + 4, y) != 2 || Bits(pixels, stride, x + 5, y) != 1)
            return false;
        var decoded = new byte[85];
        for (int n = 0; n < 255; n++)
            decoded[n / 3] |= (byte)(Bits(pixels, stride, x + n % 16, y + n / 16) << ((n % 3) * 3));
        int id = decoded[2] * 256 + decoded[3], index = decoded[4];
        int wireTotal = decoded[5], total = wireTotal & 127, length = decoded[6];
        if (length > 77) return false;
        if (id == 0) {
            if (index != 0 || wireTotal != 0 || length != 0) return false;
        } else if (total == 0 || total > 16 || index >= total) return false;
        int sum = decoded[2] + decoded[3] + index + wireTotal + length;
        for (int i = 0; i < length; i++) sum += decoded[8 + i];
        if ((sum & 255) != decoded[7]) return false;
        data = decoded;
        return true;
    }
    internal static bool Find(byte[] pixels, int width, int height, int stride,
                              ref int lastX, ref int lastY, out byte[] data) {
        data = null;
        if (width < PacketWidth || height < PacketWidth || stride < width * 4 ||
            pixels == null || pixels.Length < stride * height) return false;
        if (lastX >= 0 && lastY >= 0 && lastX <= width - PacketWidth && lastY <= height - PacketWidth &&
            TryPacket(pixels, stride, lastX, lastY, out data)) return true;
        // Check the old bottom-right position first, then scan nearby positions.
        int right = width - PacketWidth, bottom = height - PacketWidth;
        if (TryPacket(pixels, stride, right, bottom, out data)) { lastX = right; lastY = bottom; return true; }
        for (int y = 0; y <= bottom; y++)
            for (int x = 0; x <= right; x++)
                if (TryPacket(pixels, stride, x, y, out data)) { lastX = x; lastY = y; return true; }
        return false;
    }
}
