using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.Base.Enums;

namespace BeautySalonBooking.Domain.ServiceAggregate.Entities;

public class ServiceMedia : AuditableEntity<long>
{
    public long ServiceId { get; private set; }
    public Service Service { get; private set; } = null!;

    public string FileName { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long FileSize { get; private set; }
    public byte[] Content { get; private set; } = null!;
    public MediaType Type { get; private set; }
    public int DisplayOrder { get; private set; }

    private ServiceMedia() { }

    public ServiceMedia(
        string fileName,
        string contentType,
        byte[] content,
        MediaType type,
        int displayOrder = 0)
    {
        FileName = fileName;
        ContentType = contentType;
        Content = content;
        FileSize = content.Length;
        Type = type;
        DisplayOrder = displayOrder;
    }
}