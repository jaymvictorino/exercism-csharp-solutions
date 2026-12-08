public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        var bytes = reading switch
        {
            >= 4_294_967_296 => BitConverter.GetBytes(reading).ToList(),
            >= 2_147_483_648 => BitConverter.GetBytes((uint)reading).ToList(),
            >= 65_536 => BitConverter.GetBytes((int)reading).ToList(),
            >= 0 => BitConverter.GetBytes((ushort)reading).ToList(),
            >= -32_768 => BitConverter.GetBytes((short)reading).ToList(),
            >= -2_147_483_648 => BitConverter.GetBytes((int)reading).ToList(),
            _ => BitConverter.GetBytes(reading).ToList(),
        };

        bytes.Insert(
            0,
            Convert.ToByte(
                reading switch
                {
                    >= 4_294_967_296 => 256 - bytes.Count,
                    >= 2_147_483_648 => bytes.Count,
                    >= 65_536 => 256 - bytes.Count,
                    >= 0 => bytes.Count,
                    >= -32_768 => 256 - bytes.Count,
                    >= -2_147_483_648 => 256 - bytes.Count,
                    >= -9_223_372_036_854_775_808 => 256 - bytes.Count,
                }
            )
        );

        while (bytes.Count < 9)
            bytes.Add(0);

        return [.. bytes];
    }

    public static long FromBuffer(byte[] buffer) =>
        buffer[0] switch
        {
            2 => BitConverter.ToUInt16(buffer, 1),
            4 => BitConverter.ToUInt32(buffer, 1),
            254 => BitConverter.ToInt16(buffer, 1),
            252 => BitConverter.ToInt32(buffer, 1),
            248 => BitConverter.ToInt64(buffer, 1),
            _ => 0,
        };
}
