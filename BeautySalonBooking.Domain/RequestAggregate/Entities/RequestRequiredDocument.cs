using BeautySalonBooking.Domain.Base.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Enums;

namespace BeautySalonBooking.Domain.RequestAggregate.Entities;

public class RequestRequiredDocument : AuditableSoftDeleteEntity<int>
{
    public int RequestTypeId { get; private set; }
    public RequestType RequestType { get; private set; } = null!;

    public int DocumentTypeId { get; private set; }
    public DocumentType DocumentType { get; private set; } = null!;

    public bool IsRequired { get; private set; }
    public int DisplayOrder { get; private set; }
    public RequestDocumentSection Section { get; private set; }

    // / سازنده خالی برای EF Core
    private RequestRequiredDocument() { }

    // سازنده برای استفاده در کد
    public RequestRequiredDocument(int requestTypeId, int documentTypeId, bool isRequired, int displayOrder, RequestDocumentSection section)
    {
        RequestTypeId = requestTypeId;
        DocumentTypeId = documentTypeId;
        IsRequired = isRequired;
        DisplayOrder = displayOrder;
        Section = section;
    }

    public void Update(bool isRequired, int displayOrder)
    {
        IsRequired = isRequired;
        DisplayOrder = displayOrder;
    }

}