namespace Api.Uploads;

public class ResumableStore
{
    private readonly string _base;
    private readonly Dictionary<Guid, (string path, long expected, long received)> _uploads = new();

    public ResumableStore(IConfiguration cfg)
    {
        _base = Path.Combine(Path.GetTempPath(), "resumable");
        Directory.CreateDirectory(_base);
    }

    public Guid Start(long length)
    {
        var id = Guid.NewGuid();
        var path = Path.Combine(_base, id + ".bin");
        using (File.Create(path)) { } // create empty file
        _uploads[id] = (path, length, 0);
        return id;
    }

    public long Append(Guid id, byte[] chunk)
    {
        if (!_uploads.TryGetValue(id, out var st))
            throw new InvalidOperationException("Unknown uploadId");

        using (var fs = new FileStream(st.path, FileMode.Append, FileAccess.Write, FileShare.None))
        {
            fs.Write(chunk, 0, chunk.Length);
        }

        st.received += chunk.Length;
        _uploads[id] = st;
        return st.received;
    }

    public string Complete(Guid id)
    {
        if (!_uploads.TryGetValue(id, out var st))
            throw new InvalidOperationException("Unknown uploadId");
        _uploads.Remove(id);
        return st.path;
    }
}
