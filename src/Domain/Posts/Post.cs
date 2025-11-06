using Domain.Common;

namespace Domain.Posts;

public class Post : Aggregate
{
    public Guid AccountId { get; private set; }
    public string Caption { get; private set; } = string.Empty;
    public string? JpegPath { get; private set; }
    public int CommentCount { get; private set; }

    public static Post Create(Guid id, Guid accountId, string caption, string originalPath)
    {
        var p = new Post();
        p.Id = id;
        p.ApplyChange(new PostCreated(id, accountId, caption, originalPath));
        return p;
    }

    public void AddComment(Guid commentId, Guid accountId, string content)
        => ApplyChange(new CommentAdded(Id, commentId, accountId, content));

    public void MarkProcessed(string jpeg, int w, int h)
        => ApplyChange(new ImageProcessed(Id, jpeg, w, h));

    protected override void When(Event e)
    {
        switch(e)
        {
            case PostCreated pc:
                Id = pc.PostId;
                AccountId = pc.AccountId;
                Caption = pc.Caption;
                Version++;
                break;
            case CommentAdded:
                CommentCount++;
                Version++;
                break;
            case ImageProcessed ip:
                JpegPath = ip.JpegPath;
                Version++;
                break;
        }
    }
}
