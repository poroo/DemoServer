using System.IO;
using System.IO.Compression;

namespace DemoServer;

public static class FileUtil
{
    public static Size CalculateSize(string directory)
    {
        var size = new Size();
        foreach(var f in Directory.GetFiles(directory))
        {
            size.Bytes += File.ReadAllBytes(f).LongLength;
            size.GzBytes += CalculateGzip(f);
            size.BrBytes += CalculateBrotli(f);
        }

        foreach (var d in Directory.GetDirectories(directory))
        {
            size += CalculateSize(d);
        }
        return size;
    }

    private static long CalculateBrotli(string file)
    {
        using var input = File.OpenRead(file);
        using var output = new MemoryStream();
        using var compressor = new BrotliStream(output, CompressionMode.Compress);
        input.CopyTo(compressor);
        compressor.Flush();
        return output.Length;
    }
    
    private static long CalculateGzip(string file)
    {
        using var input = File.OpenRead(file);
        using var output = new MemoryStream();
        using var compressor = new GZipStream(output, CompressionMode.Compress);
        input.CopyTo(compressor);
        compressor.Flush();
        return output.Length;
    }
}
public class Size
{
    public long Bytes { get; set; }
    public long GzBytes { get; set; }
    public long BrBytes { get; set; }
    
    public static Size operator +(Size left, Size right)
    {
        return new Size()
        {
            BrBytes = left.BrBytes + right.BrBytes,
            Bytes = left.Bytes + right.Bytes,
            GzBytes = left.GzBytes + right.GzBytes
        };
    }
};