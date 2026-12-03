using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Enums;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;

public class RequestAttachment : AuditableEntity<long>
{
    public long RequestId { get; private set; }

    public Request Request { get; private set; } = null!;

    public RequestAttachmentType Type { get; private set; }

    public string FileName { get; private set; } = null!;

    public string ContentType { get; private set; } = null!;

    public long FileSize { get; private set; }

    public byte[] Content { get; private set; } = null!;

    private RequestAttachment() { }

    public RequestAttachment(
        RequestAttachmentType type,
        string fileName,
        string contentType,
        byte[] content)
    {
        if (!Enum.IsDefined(typeof(RequestAttachmentType), type))
            throw new ArgumentOutOfRangeException(nameof(type));

        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        ArgumentNullException.ThrowIfNull(content);

        if (content.Length == 0)
            throw new ArgumentException("Content cannot be empty.", nameof(content));

        Type = type;
        FileName = fileName.Trim();
        ContentType = contentType.Trim();
        Content = content;
        FileSize = content.LongLength;
    }
}