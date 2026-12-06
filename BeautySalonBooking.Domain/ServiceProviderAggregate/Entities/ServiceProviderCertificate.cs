
using BeautySalonBooking.Domain.Base.Entities;

namespace BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;

public class ServiceProviderCertificate : AuditableEntity<long>
{
    public long ServiceProviderProfileId { get; private set; }

    public ServiceProviderProfile Profile { get; private set; } = null!;

    public long SourceRequestAttachmentId { get; private set; }

    public string FileName { get; private set; } = null!;

    public string ContentType { get; private set; } = null!;

    public long FileSize { get; private set; }

    public byte[] Content { get; private set; } = null!;

    private ServiceProviderCertificate()
    {
    }

    public ServiceProviderCertificate(
        long sourceRequestAttachmentId,
        string fileName,
        string contentType,
        byte[] content)
    {
        if (sourceRequestAttachmentId <= 0)
            throw new ArgumentOutOfRangeException(nameof(sourceRequestAttachmentId));

        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        ArgumentNullException.ThrowIfNull(content);

        if (content.Length == 0)
            throw new ArgumentException("Content cannot be empty.", nameof(content));

        SourceRequestAttachmentId = sourceRequestAttachmentId;
        FileName = fileName.Trim();
        ContentType = contentType.Trim();
        Content = content;
        FileSize = content.LongLength;
    }

    public void SetServiceProviderProfileId(long profileId) => ServiceProviderProfileId = profileId;
}
