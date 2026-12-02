namespace World.GOV.Mcp;

// Bound each frame before the SDK's StreamReader can allocate a line of unbounded length.
internal sealed class BoundedStdin(Stream input) : Stream
{
    private const int MaxFrameBytes = 64 * 1024;
    private const int MaxConnectionBytes = 16 * 1024 * 1024;
    private const int MaxConnectionFrames = 8192;
    private int _lineBytes;
    private int _connectionBytes;
    private int _connectionFrames;
    private bool _previousWasCarriageReturn;

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        var read = await input.ReadAsync(buffer, cancellationToken).AsTask().WaitAsync(cancellationToken);
        _connectionBytes += read;
        if (_connectionBytes > MaxConnectionBytes)
            throw Limit("World.GOV MCP input exceeded 16 MiB for this connection.");
        foreach (var value in buffer.Span[..read])
        {
            if (value is (byte)'\n' or (byte)'\r')
            {
                if (!_previousWasCarriageReturn || value == (byte)'\r') _connectionFrames++;
                if (_connectionFrames > MaxConnectionFrames)
                    throw Limit("World.GOV MCP input exceeded 8192 frames for this connection.");
                _lineBytes = 0;
            }
            else if (++_lineBytes > MaxFrameBytes)
                throw Limit("World.GOV MCP input exceeded 64 KiB per frame.");
            _previousWasCarriageReturn = value == (byte)'\r';
        }
        return read;
    }

    private static IOException Limit(string message)
    {
        Console.Error.WriteLine($"{message} Restart the client connection.");
        return new IOException(message);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) input.Dispose();
        base.Dispose(disposing);
    }

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
    public override void Flush() => throw new NotSupportedException();
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
