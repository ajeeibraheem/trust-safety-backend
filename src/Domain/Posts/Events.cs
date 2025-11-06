using Domain.Common;

namespace Domain.Posts;

public record PostCreated(Guid PostId, Guid AccountId, string Caption, string OriginalPath) : Event;
public record ImageProcessed(Guid PostId, string JpegPath, int Width, int Height) : Event;
public record CommentAdded(Guid PostId, Guid CommentId, Guid AccountId, string Content) : Event;
public record AccountDeleted(Guid AccountId) : Event;
