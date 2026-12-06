using BeautySalonBooking.Application.Authentication.Interfaces;
using BeautySalonBooking.Application.Request.Interfaces;
using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Request.Dtos;
using BeautySalonBooking.Contracts.Request.OrganizationUpgrade;
using BeautySalonBooking.Contracts.Request.Requests;
using BeautySalonBooking.Contracts.Request.ServiceProviderUpgrade;
using BeautySalonBooking.Domain.Base.Enums;
using BeautySalonBooking.Domain.Base.Repositories;
using BeautySalonBooking.Domain.Base.UnitOfWork;
using BeautySalonBooking.Domain.BranchAggregate.Entities;
using BeautySalonBooking.Domain.BranchAggregate.Repositories;
using BeautySalonBooking.Domain.CategoryAggregate.Enums;
using BeautySalonBooking.Domain.CategoryAggregate.Repositories;
using BeautySalonBooking.Domain.GeographyAggregate.Entities;
using BeautySalonBooking.Domain.GeographyAggregate.Enums;
using BeautySalonBooking.Domain.GeographyAggregate.Repositories;
using BeautySalonBooking.Domain.Identity.RoleAggregate.Enums;
using BeautySalonBooking.Domain.Identity.UserAggregate.Entities;
using BeautySalonBooking.Domain.Identity.UserAggregate.Enums;
using BeautySalonBooking.Domain.OrganizationAggregate.Entities;
using BeautySalonBooking.Domain.OrganizationAggregate.Repositories;
using BeautySalonBooking.Domain.PersonAggregate.Entities;
using BeautySalonBooking.Domain.PersonAggregate.Repositories;
using BeautySalonBooking.Domain.Repositories;
using BeautySalonBooking.Domain.RequestAggregate.Entities;
using BeautySalonBooking.Domain.RequestAggregate.Enums;
using BeautySalonBooking.Domain.RequestAggregate.Repositories;
using BeautySalonBooking.Domain.ServiceProviderAggregate.Entities;
using BeautySalonBooking.Domain.ServiceProviderAggregate.Repositories;
using BeautySalonBooking.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.IO.Enumeration;
using BranchEntity = BeautySalonBooking.Domain.BranchAggregate.Entities.Branch;
using ContractOrganizationType = BeautySalonBooking.Contracts.Branch.BranchService.Enums.OrganizationType;
using ContractRequestHistoryAction = BeautySalonBooking.Contracts.Common.Enums.RequestHistoryAction;
using ContractRequestStatus = BeautySalonBooking.Contracts.Common.Enums.RequestStatus;
using DomainGender = BeautySalonBooking.Domain.PersonAggregate.Eunms.Gender;
using DomainOrganizationType = BeautySalonBooking.Domain.OrganizationAggregate.Enums.OrganizationType;
using DomainRequestHistoryAction = BeautySalonBooking.Domain.RequestAggregate.Enums.RequestHistoryAction;
using DomainRequestStatus = BeautySalonBooking.Domain.RequestAggregate.Enums.RequestStatus;
using OrganizationEntity = BeautySalonBooking.Domain.OrganizationAggregate.Entities.Organization;
using RequestDocumentEntity = BeautySalonBooking.Domain.RequestAggregate.Entities.RequestDocument;
using RequestEntity = BeautySalonBooking.Domain.RequestAggregate.Entities.Request;
using ServiceProviderRequestDetail = BeautySalonBooking.Domain.RequestAggregate.Entities.ServiceProviderRequestDetail;

namespace BeautySalonBooking.Application.Requests.Services;

public sealed class RequestService : IRequestService
{
    private const string OrganizationUpgradeRequestTypeCode = "ORG_UPGRADE";
    private const string ServiceProviderUpgradeRequestTypeCode = "PER_UPGRADE";

    private readonly IRequestRepository _requestRepository;
    private readonly IRequestTypeRepository _requestTypeRepository;
    private readonly IRequestRequiredDocumentRepository _requiredDocumentRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IOrganizationRepository _organizationRepository;
    private readonly IOrganizationDetailRepository _organizationDetailRepository;
    private readonly IBranchRepository _branchRepository;
    private readonly IBranchMemberRepository _branchMemberRepository;
    private readonly IBranchRoleRepository _branchRoleRepository;
    private readonly IPersonRepository _personRepository;
    private readonly IRegionRepository _regionRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBranchServiceRepository _branchServiceRepository;
    private readonly IServiceProviderProfileRepository _profileRepository;
    private readonly IServiceProviderBranchRequestRepository _branchRequestRepository;
    private readonly IBranchMemberServiceRepository _branchMemberServiceRepository;

    private readonly IRepository<ServiceProviderProfile, long>
    _serviceProviderProfileRepository;
    public RequestService(
        IRequestRepository requestRepository,
        IRequestTypeRepository requestTypeRepository,
        IRequestRequiredDocumentRepository requiredDocumentRepository,
        ICurrentUserService currentUserService,
        IOrganizationRepository organizationRepository,
        IOrganizationDetailRepository organizationDetailRepository,
        IBranchRepository branchRepository,
        IBranchMemberRepository branchMemberRepository,
        IServiceProviderBranchRequestRepository branchRequestRepository,
        IBranchRoleRepository branchRoleRepository,
        IPersonRepository personRepository,
        IRegionRepository regionRepository,
        IRoleRepository roleRepository,
        IUserRepository userRepository,
        IUserRoleRepository userRoleRepository,
        IUnitOfWork unitOfWork,
        ICategoryRepository categoryRepository,
        IBranchServiceRepository branchServiceRepository,
        IServiceProviderProfileRepository profileRepository,
         IBranchMemberServiceRepository branchMemberServiceRepository,
        IRepository<ServiceProviderProfile, long> serviceProviderProfileRepository)
    {
        _requestRepository = requestRepository;
        _requestTypeRepository = requestTypeRepository;
        _requiredDocumentRepository = requiredDocumentRepository;
        _currentUserService = currentUserService;
        _organizationRepository = organizationRepository;
        _organizationDetailRepository = organizationDetailRepository;
        _branchRepository = branchRepository;
        _branchMemberRepository = branchMemberRepository;
        _branchRoleRepository = branchRoleRepository;
        _personRepository = personRepository;
        _regionRepository = regionRepository;
        _roleRepository = roleRepository;
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _unitOfWork = unitOfWork;
        _categoryRepository = categoryRepository;
        _branchServiceRepository = branchServiceRepository;
        _profileRepository = profileRepository;
        _serviceProviderProfileRepository = serviceProviderProfileRepository;
        _branchRequestRepository = branchRequestRepository;
        _branchMemberServiceRepository = branchMemberServiceRepository;
    }

    public async Task ChangeStatusAsync(ChangeRequestStatusDto dto, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var currentUserId = GetCurrentUserId();

        if (!Enum.IsDefined(typeof(ContractRequestStatus), dto.NewStatus))
            throw new ArgumentOutOfRangeException(nameof(dto.NewStatus), "وضعیت درخواست معتبر نیست.");

        if (!Enum.IsDefined(typeof(ContractRequestHistoryAction), dto.Action))
            throw new ArgumentOutOfRangeException(nameof(dto.Action), "عملیات تاریخچه معتبر نیست.");

        var request = await _requestRepository.GetByIdWithIncludesAsync(
            dto.RequestId, ct, x => x.Histories)
            ?? throw new InvalidOperationException("درخواست یافت نشد.");

        var newStatus = (DomainRequestStatus)(byte)dto.NewStatus;
        var action = (DomainRequestHistoryAction)(int)dto.Action;

        if (!Enum.IsDefined(typeof(DomainRequestStatus), newStatus) ||
            !Enum.IsDefined(typeof(DomainRequestHistoryAction), action))
            throw new InvalidOperationException("نگاشت وضعیت یا عملیات درخواست معتبر نیست.");

        request.ChangeStatus(newStatus, currentUserId, action, dto.Description);
        _requestRepository.Update(request);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<List<RequestListDto>> GetAllAsync(CancellationToken ct = default)
    {
        var requests = await _requestRepository.GetAllWithIncludesAsync(
            ct,
            x => x.RequestType,
            x => x.Documents);

        return requests
            .OrderByDescending(x => x.SubmittedAt)
            .Select(x => new RequestListDto
            {
                Id = x.Id,
                TrackingCode = x.TrackingCode,
                RequestTypeTitle = x.RequestType?.Title ?? "نامشخص",
                Status = x.Status.ToString(),
                SubmittedAt = x.SubmittedAt,
                DocumentsCount = x.Documents.Count
            })
            .ToList();
    }

    public async Task<RequestSubmissionResponseDto> CreateOrganizationUpgradeRequestAsync(
        CreateOrganizationUpgradeRequest dto,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(dto.PersonalInformation);
        ArgumentNullException.ThrowIfNull(dto.OrganizationInformation);
        ArgumentNullException.ThrowIfNull(dto.MainBranchInformation);
        ArgumentNullException.ThrowIfNull(dto.Location);

        var currentUserId = GetCurrentUserId();

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            var requester = await _userRepository.GetUserWithFullDetailsAsync(currentUserId, ct)
                ?? throw new InvalidOperationException("حساب کاربری جاری یافت نشد.");

            var person = requester.Person
                ?? throw new InvalidOperationException("اطلاعات شخصی حساب کاربری یافت نشد.");

            var hasOrganization = await _organizationRepository
                .Query()
                .AnyAsync(x =>
                !x.IsDeleted &&
                x.Owners.Any(owner =>
                owner.OwnerUser.PersonId == person.Id),
                ct);

            if (hasOrganization)
            {
                throw new InvalidOperationException(
                    "شما قبلاً مالک یک سازمان ثبت‌شده هستید.");
            }

            var hasActiveRequest = await _requestRepository
                .Query()
                .AnyAsync(x =>
                    x.User.PersonId == person.Id &&
                    x.RequestType.Code == OrganizationUpgradeRequestTypeCode &&
                    (
                        x.Status == DomainRequestStatus.Submitted ||
                        x.Status == DomainRequestStatus.PendingReview ||
                        x.Status == DomainRequestStatus.UnderReview ||
                        x.Status == DomainRequestStatus.NeedsCorrection
                    ),
                    ct);

            if (hasActiveRequest)
            {
                throw new InvalidOperationException(
                    "شما یک درخواست ارتقای فعال دارید.");
            }


            var requestType = await _requestTypeRepository
                .GetByCodeAsync(OrganizationUpgradeRequestTypeCode, ct)
                ?? throw new InvalidOperationException("نوع درخواست ارتقا به سالن تعریف نشده است.");

            var requiredDocuments = await _requiredDocumentRepository
                .GetByRequestTypeIdAsync(requestType.Id, ct);

            ValidateDocumentUploads(dto.Documents, requiredDocuments);
            ValidatePersonalInformation(dto.PersonalInformation);

            var regionSelection = await ValidateAndResolveRegionAsync(dto.Location, ct);
            await ValidateBirthRegionAsync(dto.PersonalInformation.BirthRegionId, ct);

            var birthDate = ParseBirthDate(dto.PersonalInformation.BirthDate);
            var gender = (DomainGender.Female);//(DomainGender)(byte)dto.PersonalInformation.Gender;

            person.ChangeName(
                dto.PersonalInformation.FirstName,
                dto.PersonalInformation.LastName);
            person.ChangeGender(gender);
            person.UpdateIdentity(
                dto.PersonalInformation.FatherName,
                dto.PersonalInformation.NationalCode,
                birthDate,
                dto.PersonalInformation.BirthRegionId,
                dto.PersonalInformation.BirthCertificateNumber,
                dto.PersonalInformation.BirthCertificateSerial);

            _personRepository.Update(person, ct);

            var organizationInfo = dto.OrganizationInformation;
            var branchInfo = dto.MainBranchInformation;
            var location = dto.Location;
            var organizationType = (DomainOrganizationType)(byte)organizationInfo.Type;

            if (!Enum.IsDefined(typeof(ContractOrganizationType), organizationInfo.Type) ||
                !Enum.IsDefined(typeof(DomainOrganizationType), organizationType))
                throw new ArgumentOutOfRangeException(nameof(organizationInfo.Type), "نوع سازمان معتبر نیست.");

            var request = new RequestEntity(
                currentUserId,
                requestType.Id,
                CreateTrackingCode("ORG"),
                DomainRequestStatus.Submitted,
                DateTime.UtcNow);

            var organizationDetail = new OrganizationRequestDetail(
                organizationName: organizationInfo.Title,
                organizationDescription: organizationInfo.Description,
                phoneNumber: organizationInfo.PhoneNumber,
                mobileNumber: dto.PersonalInformation.MobileNumber,
                website: null,
                instagram: organizationInfo.Instagram,
                email: dto.PersonalInformation.Email,
                whatsapp: null,
                branchName: branchInfo.BranchName,
                branchDescription: branchInfo.AdditionalInformation,
                regionId: regionSelection.RegionId,
                address: location.FullAddress,
                postalCode: location.PostalCode,
                licenseNumber: organizationInfo.LicenseNumber,
                licenseIssuedDate: null,
                licenseExpireDate: null,
                slogan: null,
                additionalInfo: null,
                organizationType: organizationType,
                countryId: location.CountryId,
                provinceId: location.ProvinceId,
                countyId: location.CountyId,
                districtId: location.DistrictId,
                ruralDistrictId: location.RuralDistrictId,
                villageId: location.VillageId,
                regionLevel: regionSelection.RegionLevel);

            request.SetOrganizationRequestData(organizationDetail);


            AddDocuments(request, dto.Documents);

            if (dto.Logo is not null)
            {
                var logoContent = DecodeBase64(dto.Logo.Base64Content, dto.Logo.FileName);
                request.AddAttachment(new RequestAttachment(
                    RequestAttachmentType.OrganizationLogo,
                    dto.Logo.FileName,
                    dto.Logo.ContentType,
                    logoContent));
            }

            request.AddInitialHistory(currentUserId, "درخواست ارتقا به مالک سالن ثبت شد.");

            await _requestRepository.AddAsync(request, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);

            return new RequestSubmissionResponseDto
            {
                RequestId = request.Id,
                TrackingCode = request.TrackingCode,
                SubmittedAt = request.SubmittedAt,
                Status = request.Status.ToString()
            };
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
    public async Task ApproveServiceProviderRequestAsync(
    ApproveOrganizationUpgradeRequest dto,
    CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var reviewerUserId = GetCurrentUserId();

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            // 1. دریافت درخواست به همراه تمام جزئیات
            var request = await _requestRepository.GetByIdWithIncludesAsync(
                dto.RequestId,
                ct,
                x => x.ServiceProviderRequestDetail,
                x => x.Documents,
                x => x.Attachments)
                ?? throw new InvalidOperationException("درخواست یافت نشد.");

            if (request.Status == RequestStatus.Approved)
                throw new InvalidOperationException("این درخواست قبلاً تأیید شده است.");

            if (request.ServiceProviderRequestDetail is null)
                throw new InvalidOperationException("اطلاعات متخصص در درخواست ثبت نشده است.");

            // 2. دریافت کاربر ثبت‌کننده درخواست
            var user = await _userRepository.GetUserWithFullDetailsAsync(request.UserId, ct)
                ?? throw new InvalidOperationException("کاربر ثبت‌کننده درخواست یافت نشد.");

            if (user.Person is null)
                throw new InvalidOperationException("اطلاعات شخصی کاربر یافت نشد.");

            var providerUser = User.CreateCustomerUser(
              user.Person,
              AuthenticationMode.Sms,
              user.PhoneNumbers.FirstOrDefault().Number);

            await _userRepository.AddAsync(providerUser, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            // 3. تغییر نقش کاربر به ServiceProvider
            var serviceProviderRole = await _roleRepository
                .GetByCodeAsync(RoleCode.ServiceProvider, ct) // یا RoleCode.ServiceProvider
                ?? throw new InvalidOperationException("نقش آرایشگر (ServiceProvider) در سیستم تعریف نشده است.");

            var userRole = UserRole.Create(providerUser, serviceProviderRole);
            await _userRoleRepository.AddAsync(userRole, ct);

            //var userRole = await _userRoleRepository.GetByUserIdAsync(user.Id, ct);
            //if (userRole == null)
            //{
            //    userRole = UserRole.Create(user, serviceProviderRole);
            //    await _userRoleRepository.AddAsync(userRole, ct);
            //}
            //else
            //{
            //    userRole.ChangeRole(serviceProviderRole.Id);
            //    _userRoleRepository.Update(userRole);
            //}

            // 4. ساخت پروفایل آرایشگر (ServiceProviderProfile)
            var profile = new ServiceProviderProfile(
                userId: user.Id,
                sourceRequestId: request.Id,
                displayName: request.ServiceProviderRequestDetail.DisplayName ?? $"{user.Person.FirstName} {user.Person.LastName}",
                biography: request.ServiceProviderRequestDetail.Biography,
                experienceYears: request.ServiceProviderRequestDetail.ExperienceYears,
                instagram: request.ServiceProviderRequestDetail.Instagram,
                website: request.ServiceProviderRequestDetail.Website,
                additionalInfo: request.ServiceProviderRequestDetail.AdditionalInfo
            );

            // 4.1. اضافه کردن مهارت‌ها (اگر در درخواست وجود دارند)
            if (request.ServiceProviderRequestDetail.Skills != null)
            {
                foreach (var skill in request.ServiceProviderRequestDetail.Skills)
                {
                    var providerSkill = new ServiceProviderSkill(skill.CategoryId, skill.Id);
                    profile.AddSkill(providerSkill);
                }
            }

            await _profileRepository.AddAsync(profile, ct);
            await _unitOfWork.SaveChangesAsync(ct); // ذخیره برای گرفتن Id پروفایل
                                                    // 5. انتقال مدارک (RequestDocument) به UserMedia
            foreach (var doc in request.Documents)
            {
                user.AddMedia(new UserMedia(
                   fileName: doc.FileName,
                    contentType: doc.ContentType,
                    content: doc.Content,
                    type: MediaType.License, // یا MediaType.Certificate
                    displayOrder: 0));
            }



            // 6. انتقال پیوست‌ها (RequestAttachment) با نوع 3 به ServiceProviderCertificate
            foreach (var attachment in request.Attachments.Where(x => (int)x.Type == 3))
            {
                var certificate = new ServiceProviderCertificate(
                    sourceRequestAttachmentId: attachment.Id,
                    fileName: attachment.FileName,
                    contentType: attachment.ContentType,
                    content: attachment.Content);

                certificate.SetServiceProviderProfileId(profile.Id);
                profile.AddCertificate(certificate);
            }

            // 7. تغییر وضعیت درخواست به Approved
            request.Approve(reviewerUserId, dto.ReviewDescription);
            _requestRepository.Update(request);

            // 8. ذخیره نهایی و Commit
            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
    public async Task ApproveOrganizationUpgradeRequestAsync(
        ApproveOrganizationUpgradeRequest dto,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var reviewerUserId = GetCurrentUserId();

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            var request = await _requestRepository.GetByIdWithIncludesAsync(
                dto.RequestId,
                ct,
                x => x.OrganizationRequestData,
                x => x.Documents,
                x => x.Attachments)
                ?? throw new InvalidOperationException("درخواست یافت نشد.");

            if (request.Status == DomainRequestStatus.Approved)
                throw new InvalidOperationException("این درخواست قبلاً تأیید شده است.");

            if (request.OrganizationRequestData is null)
                throw new InvalidOperationException("اطلاعات سازمان در درخواست ثبت نشده است.");

            var orgData = request.OrganizationRequestData;
            var requester = await _userRepository.GetUserWithFullDetailsAsync(request.UserId, ct)
                ?? throw new InvalidOperationException("حساب ثبت‌کننده درخواست یافت نشد.");

            var person = requester.Person
                ?? throw new InvalidOperationException("اطلاعات شخصی ثبت‌کننده درخواست یافت نشد.");

            var mobileNumber = !string.IsNullOrWhiteSpace(orgData.MobileNumber)
                ? orgData.MobileNumber
                : (requester.PhoneNumbers
                    .FirstOrDefault(x => x.IsDefault && x.Type == PhoneNumberType.Mobile)
                    ?? requester.PhoneNumbers.FirstOrDefault(x => x.Type == PhoneNumberType.Mobile))?.Number;

            if (string.IsNullOrWhiteSpace(mobileNumber))
                throw new InvalidOperationException("شماره همراه حساب ثبت‌کننده درخواست موجود نیست.");

            var organizationManagerRole = await _roleRepository
                .GetByCodeAsync(RoleCode.OrganizationManager, ct)
                ?? throw new InvalidOperationException("نقش مدیر سازمان در سیستم تعریف نشده است.");

            var branchManagerRole = await _branchRoleRepository
                .GetByCodeAsync("BRANCH_MANAGER", ct)
                ?? throw new InvalidOperationException("نقش مدیر شعبه در سیستم تعریف نشده است.");

            // برای شخص، حساب مستقل مدیر سازمان ساخته می‌شود؛ حساب ثبت‌کننده درخواست حفظ می‌شود.
            var organizationManagerUser = User.CreateCustomerUser(
                person,
                AuthenticationMode.Sms,
                mobileNumber);

            await _userRepository.AddAsync(organizationManagerUser, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            var userRole = UserRole.Create(organizationManagerUser, organizationManagerRole);
            await _userRoleRepository.AddAsync(userRole, ct);

            var organization = new OrganizationEntity(
                title: orgData.OrganizationName!,
                licenseNumber: orgData.LicenseNumber!,
                type: orgData.OrganizationType,
                slogan: orgData.Slogan);

            organization.AddOwner(new OrganizationOwner(
                organizationManagerUser.Id,
                isPrimary: true));

            foreach (var logo in request.Attachments.Where(x =>
                         x.Type == RequestAttachmentType.OrganizationLogo))
            {
                organization.AddMedia(new OrganizationMedia(
                    fileName: logo.FileName,
                    contentType: logo.ContentType,
                    content: logo.Content,
                    type: MediaType.Logo,
                    displayOrder: 0));
            }

            await _organizationRepository.AddAsync(organization, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            var now = DateTime.UtcNow;
            var organizationDetail = new OrganizationDetail(
                description: orgData.OrganizationDescription,
                website: orgData.Website,
                instagram: orgData.Instagram,
                email: orgData.Email,
                whatsapp: orgData.Whatsapp,
                fromDate: now,
                toDate: now.AddYears(1));

            organizationDetail.SetOrganizationId(organization.Id);
            await _organizationDetailRepository.AddAsync(organizationDetail, ct);

            var branch = new BranchEntity(
                organizationId: organization.Id,
                title: orgData.BranchName ?? orgData.OrganizationName!,
                description: orgData.BranchDescription);

            await _branchRepository.AddAsync(branch, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            var branchMember = new BranchMember(
                branchId: branch.Id,
                personId: person.Id,
                branchRoleId: branchManagerRole.Id,
                startDate: DateOnly.FromDateTime(DateTime.UtcNow));

            await _branchMemberRepository.AddAsync(branchMember, ct);

            request.Approve(reviewerUserId, dto.ReviewDescription);
            _requestRepository.Update(request);

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    private long GetCurrentUserId()
    {
        return _currentUserService.GetCurrentUserId()
            ?? throw new UnauthorizedAccessException("کاربر وارد سیستم نشده است.");
    }

    private static string CreateTrackingCode(string prefix)
    {
        var suffix = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        return $"{prefix}-{suffix}";
    }

    private static void ValidatePersonalInformation(OrganizationUpgradePersonalInformationRequest dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FirstName))
            throw new ArgumentException("نام الزامی است.");
        if (string.IsNullOrWhiteSpace(dto.LastName))
            throw new ArgumentException("نام خانوادگی الزامی است.");
        if (string.IsNullOrWhiteSpace(dto.NationalCode))
            throw new ArgumentException("کد ملی الزامی است.");
        if (string.IsNullOrWhiteSpace(dto.MobileNumber))
            throw new ArgumentException("شماره همراه الزامی است.");
        //if (!Enum.IsDefined(typeof(ContractGender), dto.Gender))
        //    throw new ArgumentOutOfRangeException(nameof(dto.Gender), "جنسیت معتبر نیست.");
    }

    private async Task ValidateBirthRegionAsync(int? birthRegionId, CancellationToken ct)
    {
        if (!birthRegionId.HasValue)
            return;

        var region = await _regionRepository.GetByIdAsync(birthRegionId.Value, ct);
        if (region is null || region.IsDeleted)
            throw new ArgumentException("محل تولد انتخاب‌شده معتبر نیست.");
    }

    private async Task<(int RegionId, RegionLevel RegionLevel)> ValidateAndResolveRegionAsync(
        OrganizationUpgradeLocationRequest dto,
        CancellationToken ct)
    {
        var country = await GetRegionAsync(dto.CountryId, RegionType.Country, null, ct);
        var province = await GetRegionAsync(dto.ProvinceId, RegionType.Province, country.Id, ct);
        var county = await GetRegionAsync(dto.CountyId, RegionType.County, province.Id, ct);

        if (dto.RuralDistrictId.HasValue && !dto.DistrictId.HasValue)
            throw new ArgumentException("برای انتخاب دهستان، انتخاب بخش الزامی است.");

        if (dto.VillageId.HasValue && !dto.RuralDistrictId.HasValue)
            throw new ArgumentException("برای انتخاب روستا، انتخاب دهستان الزامی است.");

        var selectedRegionId = county.Id;
        var selectedLevel = RegionLevel.County;
        var parentId = county.Id;

        if (dto.DistrictId.HasValue)
        {
            var district = await GetRegionAsync(dto.DistrictId.Value, RegionType.District, parentId, ct);
            selectedRegionId = district.Id;
            selectedLevel = RegionLevel.District;
            parentId = district.Id;
        }

        if (dto.RuralDistrictId.HasValue)
        {
            var ruralDistrict = await GetRegionAsync(
                dto.RuralDistrictId.Value, RegionType.RuralDistrict, parentId, ct);
            selectedRegionId = ruralDistrict.Id;
            selectedLevel = RegionLevel.RuralDistrict;
            parentId = ruralDistrict.Id;
        }

        if (dto.VillageId.HasValue)
        {
            var village = await GetRegionAsync(dto.VillageId.Value, RegionType.Village, parentId, ct);
            selectedRegionId = village.Id;
            selectedLevel = RegionLevel.Village;
        }

        return (selectedRegionId, selectedLevel);
    }

    private async Task<Region> GetRegionAsync(
        int id,
        RegionType expectedType,
        int? expectedParentId,
        CancellationToken ct)
    {
        var region = await _regionRepository.GetByIdAsync(id, ct);

        if (region is null || region.IsDeleted || region.Type != expectedType || region.ParentId != expectedParentId)
            throw new ArgumentException("سلسله‌مراتب مناطق انتخاب‌شده معتبر نیست.");

        return region;
    }

    private void ValidateDocumentUploads(
        IReadOnlyCollection<RequestDocumentUploadRequest> uploads,
        IReadOnlyCollection<RequestRequiredDocument> requiredDocuments)
    {
        ArgumentNullException.ThrowIfNull(uploads);

        var requiredById = requiredDocuments.ToDictionary(x => x.Id);
        var uploadedRequiredIds = new HashSet<int>();

        foreach (var upload in uploads)
        {
            if (!uploadedRequiredIds.Add(upload.RequiredDocumentId))
                throw new InvalidOperationException("برای یک مدرک الزامی بیش از یک فایل ارسال شده است.");

            if (!requiredById.TryGetValue(upload.RequiredDocumentId, out var requiredDocument))
                throw new InvalidOperationException("مدرک ارسالی متعلق به این نوع درخواست نیست.");

            if (requiredDocument.DocumentTypeId != upload.DocumentTypeId)
                throw new InvalidOperationException("نوع فایل ارسالی با مدرک انتخاب‌شده مطابقت ندارد.");

            if (string.IsNullOrWhiteSpace(upload.FileName) ||
                string.IsNullOrWhiteSpace(upload.ContentType) ||
                string.IsNullOrWhiteSpace(upload.Base64Content))
                throw new ArgumentException("اطلاعات فایل ارسالی کامل نیست.");
        }

        var missing = requiredDocuments
            .Where(x => x.IsRequired && !uploadedRequiredIds.Contains(x.Id))
            .Select(x => x.DocumentType?.Title ?? x.Id.ToString(CultureInfo.InvariantCulture))
            .ToList();

        if (missing.Count > 0)
            throw new InvalidOperationException($"بارگذاری مدارک زیر الزامی است: {string.Join("، ", missing)}");
    }

    private static void AddDocuments(RequestEntity request, IEnumerable<RequestDocumentUploadRequest> uploads)
    {
        foreach (var upload in uploads)
        {
            var content = DecodeBase64(upload.Base64Content, upload.FileName);
            request.AddDocument(new RequestDocumentEntity(
                upload.RequiredDocumentId,
                upload.DocumentTypeId,
                upload.FileName,
                upload.ContentType,
                content));
        }
    }

    private static byte[] DecodeBase64(string base64Content, string fileName)
    {
        if (string.IsNullOrWhiteSpace(base64Content))
            throw new ArgumentException($"محتوای فایل {fileName} خالی است.");

        try
        {
            var commaIndex = base64Content.IndexOf(',');
            var payload = commaIndex >= 0
                ? base64Content[(commaIndex + 1)..]
                : base64Content;

            var bytes = Convert.FromBase64String(payload);
            if (bytes.Length == 0)
                throw new ArgumentException($"فایل {fileName} خالی است.");

            return bytes;
        }
        catch (FormatException)
        {
            throw new ArgumentException($"فرمت Base64 فایل {fileName} نامعتبر است.");
        }
    }

    private static DateOnly? ParseBirthDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = NormalizeDigits(value.Trim()).Replace('-', '/');
        var parts = value.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 3 &&
            int.TryParse(parts[0], out var year) &&
            int.TryParse(parts[1], out var month) &&
            int.TryParse(parts[2], out var day))
        {
            try
            {
                // سال‌های شمسی در بازه معمول تقویم جلالی قرار دارند.
                if (year is >= 1200 and <= 1600)
                {
                    var dateTime = new PersianCalendar().ToDateTime(year, month, day, 0, 0, 0, 0);
                    return DateOnly.FromDateTime(dateTime);
                }

                return new DateOnly(year, month, day);
            }
            catch (ArgumentOutOfRangeException)
            {
                throw new ArgumentException("تاریخ تولد معتبر نیست.");
            }
        }

        throw new ArgumentException("فرمت تاریخ تولد معتبر نیست. تاریخ را به‌صورت yyyy/MM/dd ارسال کنید.");
    }

    private static string NormalizeDigits(string value)
    {
        return value
            .Replace('۰', '0').Replace('۱', '1').Replace('۲', '2').Replace('۳', '3')
            .Replace('۴', '4').Replace('۵', '5').Replace('۶', '6').Replace('۷', '7')
            .Replace('۸', '8').Replace('۹', '9')
            .Replace('٠', '0').Replace('١', '1').Replace('٢', '2').Replace('٣', '3')
            .Replace('٤', '4').Replace('٥', '5').Replace('٦', '6').Replace('٧', '7')
            .Replace('٨', '8').Replace('٩', '9');
    }
    public async Task<OrganizationUpgradeStatusDto> GetOrganizationUpgradeStatusAsync(CancellationToken ct = default)
    {
        var currentUserId = GetCurrentUserId();

        var currentUser = await _userRepository
            .GetUserWithFullDetailsAsync(currentUserId, ct)
            ?? throw new InvalidOperationException(
                "حساب کاربری یافت نشد.");

        var personId = currentUser.PersonId;

        // آیا این شخص قبلاً مالک سازمانی شده است؟
        var hasOrganization = await _organizationRepository
            .Query()
            .AnyAsync(x =>
                !x.IsDeleted &&
                x.Owners.Any(owner =>
                    owner.OwnerUser.PersonId == personId),
                ct);

        if (hasOrganization)
        {
            return new OrganizationUpgradeStatusDto
            {
                HasOrganization = true
            };
        }

        // آخرین درخواست ارتقای سالن این شخص
        var latestRequest = await _requestRepository
            .Query()
            .Where(x =>
                x.User.PersonId == personId &&
                x.RequestType.Code == OrganizationUpgradeRequestTypeCode)
            .OrderByDescending(x => x.SubmittedAt)
            .Select(x => new
            {
                x.Id,
                x.TrackingCode,
                Status = x.Status.ToString(),
                x.SubmittedAt,
                x.ReviewDescription
            })
            .FirstOrDefaultAsync(ct);

        if (latestRequest is null ||
            latestRequest.Status == "Draft" ||
            latestRequest.Status == "Cancelled")
        {
            return new OrganizationUpgradeStatusDto
            {
                HasOrganization = false,
                HasRequest = false
            };
        }

        return new OrganizationUpgradeStatusDto
        {
            HasOrganization = false,
            HasRequest = true,
            RequestId = latestRequest.Id,
            TrackingCode = latestRequest.TrackingCode,
            Status = latestRequest.Status,
            SubmittedAt = latestRequest.SubmittedAt,
            ReviewDescription = latestRequest.ReviewDescription
        };
    }

    public async Task<RequestSubmissionResponseDto>
        CreateServiceProviderUpgradeRequestAsync(
            CreateServiceProviderUpgradeRequest dto,
            CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.DisplayName))
            throw new InvalidOperationException("نام نمایشی متخصص الزامی است.");

        if (dto.Branches.Count == 0)
            throw new InvalidOperationException("حداقل یک شعبه باید انتخاب شود.");

        if (dto.SkillCategoryIds.Count == 0)
            throw new InvalidOperationException("حداقل یک تخصص باید انتخاب شود.");

        var currentUserId = GetCurrentUserId();

        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var requester = await _userRepository
                .GetUserWithFullDetailsAsync(currentUserId, ct)
                ?? throw new InvalidOperationException("حساب کاربری یافت نشد.");

            var person = requester.Person
                ?? throw new InvalidOperationException("اطلاعات شخص یافت نشد.");

            var requestType = await _requestTypeRepository
                .GetByCodeAsync(ServiceProviderUpgradeRequestTypeCode, ct)
                ?? throw new InvalidOperationException(
                    "نوع درخواست ارتقا به متخصص تعریف نشده است.");

            // جلوگیری از ثبت درخواست فعال تکراری برای همین شخص
            var existingRequests = await _requestRepository
                .GetAllWithIncludesAsync(ct, x => x.RequestType);

            var hasActiveRequest = await _requestRepository
                .Query()
                .AnyAsync(x =>
                    x.User.PersonId == person.Id &&
                    x.RequestType.Code == ServiceProviderUpgradeRequestTypeCode &&
                    (
                        x.Status == DomainRequestStatus.Submitted ||
                        x.Status == DomainRequestStatus.PendingReview ||
                        x.Status == DomainRequestStatus.UnderReview ||
                        x.Status == DomainRequestStatus.NeedsCorrection
                    ),
                    ct);

            if (hasActiveRequest)
                throw new InvalidOperationException(
                    "برای این شخص درخواست فعال متخصص وجود دارد.");

            // اعتبارسنجی تخصص‌ها
            var skillIds = dto.SkillCategoryIds
                .Distinct()
                .ToList();

            var categories = await _categoryRepository
                .FindAsync(
                    x => skillIds.Contains(x.Id) &&
                         !x.IsDeleted &&
                         x.Type == CategoryType.Specialty,
                    ct);

            if (categories.Count() != skillIds.Count)
                throw new InvalidOperationException(
                    "یک یا چند تخصص انتخاب‌شده معتبر نیستند.");

            // اعتبارسنجی شعب و خدمات
            var branchIds = dto.Branches
                .Select(x => x.BranchId)
                .Distinct()
                .ToList();

            if (branchIds.Count != dto.Branches.Count)
                throw new InvalidOperationException(
                    "یک شعبه بیش از یک بار انتخاب شده است.");

            foreach (var branchSelection in dto.Branches)
            {
                var branch = await _branchRepository
                    .GetByIdAsync(branchSelection.BranchId, ct);

                if (branch is null || branch.IsDeleted)
                    throw new InvalidOperationException(
                        "یکی از شعب انتخاب‌شده معتبر نیست.");

                var serviceIds = branchSelection.BranchServiceIds
                    .Distinct()
                    .ToList();

                if (serviceIds.Count != branchSelection.BranchServiceIds.Count)
                    throw new InvalidOperationException(
                        "خدمت تکراری در انتخاب‌های شعبه وجود دارد.");

                var branchServices = await _branchServiceRepository
                    .FindAsync(
                        x => x.BranchId == branchSelection.BranchId &&
                             serviceIds.Contains(x.Id) &&
                             !x.IsDeleted,
                        ct);

                if (branchServices.Count() != serviceIds.Count)
                    throw new InvalidOperationException(
                        "یک یا چند خدمت انتخاب‌شده متعلق به این شعبه نیست.");

                if (serviceIds.Count == 0)
                    throw new InvalidOperationException(
                        "برای هر شعبه حداقل یک خدمت انتخاب کنید.");
            }

            var request = new RequestEntity(
                currentUserId,
                requestType.Id,
                CreateTrackingCode("SP"),
                DomainRequestStatus.Submitted,
                DateTime.UtcNow);

            var detail = new ServiceProviderRequestDetail(
                dto.DisplayName,
                dto.Biography,
                dto.ExperienceYears,
                dto.Instagram,
                dto.Website,
                dto.AdditionalInfo);

            // افزودن مهارت‌های انتخاب‌شده
            foreach (var categoryId in skillIds)
            {
                detail.AddSkill(
                    new ServiceProviderRequestSkill(detail, categoryId));
            }

            request.SetServiceProviderRequestDetail(detail);

            // ایجاد درخواست همکاری مستقل برای هر شعبه
            foreach (var branchSelection in dto.Branches)
            {
                var branchRequest = new ServiceProviderBranchRequest(
                    branchSelection.BranchId);

                foreach (var serviceId in branchSelection.BranchServiceIds.Distinct())
                {
                    branchRequest.AddService(
                        new ServiceProviderBranchRequestService(serviceId));
                }

                request.AddServiceProviderBranchRequest(branchRequest);
            }

            // ذخیره تصویر پروفایل
            if (dto.ProfilePhoto is not null)
            {
                var content = DecodeBase64(
                    dto.ProfilePhoto.Base64Content,
                    dto.ProfilePhoto.FileName);

                request.AddAttachment(new RequestAttachment(
                    RequestAttachmentType.ServiceProviderProfilePhoto,
                    dto.ProfilePhoto.FileName,
                    dto.ProfilePhoto.ContentType,
                    content));
            }

            // ذخیره گواهینامه‌ها
            foreach (var certificate in dto.Certificates)
            {
                var content = DecodeBase64(
                    certificate.Base64Content,
                    certificate.FileName);

                request.AddAttachment(new RequestAttachment(
                    RequestAttachmentType.ServiceProviderCertificate,
                    certificate.FileName,
                    certificate.ContentType,
                    content));
            }

            request.AddInitialHistory(
                currentUserId,
                "درخواست تبدیل به متخصص زیبایی ثبت شد.");

            await _requestRepository.AddAsync(request, ct);

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);

            return new RequestSubmissionResponseDto
            {
                RequestId = request.Id,
                TrackingCode = request.TrackingCode,
                SubmittedAt = request.SubmittedAt,
                Status = request.Status.ToString()
            };
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<ServiceProviderUpgradeStatusDto>
    GetServiceProviderUpgradeStatusAsync(
        CancellationToken ct = default)
    {
        var currentUserId = GetCurrentUserId();

        var currentUser = await _userRepository
            .GetUserWithFullDetailsAsync(currentUserId, ct)
            ?? throw new InvalidOperationException(
                "حساب کاربری یافت نشد.");

        var personId = currentUser.PersonId;

        // آیا این شخص قبلاً پروفایل دائمی متخصص دارد؟
        var hasProfile = await _serviceProviderProfileRepository
            .Query()
            .AnyAsync(
                x => x.User.PersonId == personId,
                ct);

        // آخرین درخواست ارتقای متخصص
        var latestRequest = await _requestRepository
            .Query()
            .Where(x =>
                x.User.PersonId == personId &&
                x.RequestType.Code == ServiceProviderUpgradeRequestTypeCode)
            .OrderByDescending(x => x.SubmittedAt)
            .Select(x => new
            {
                x.Id,
                x.TrackingCode,
                Status = x.Status.ToString(),
                x.SubmittedAt,
                x.ReviewDescription
            })
            .FirstOrDefaultAsync(ct);

        var hasRequest = latestRequest is not null &&
                         latestRequest.Status != "Draft" &&
                         latestRequest.Status != "Cancelled";

        var hasExistingProfile = await _serviceProviderProfileRepository
    .Query()
    .AnyAsync(
        x => x.User.PersonId == personId,
        ct);

        if (hasExistingProfile)
        {
            throw new InvalidOperationException(
                "حساب شما قبلاً به متخصص زیبایی ارتقا یافته است.");
        }
        return new ServiceProviderUpgradeStatusDto
        {
            HasProfile = hasProfile,

            HasRequest = hasRequest,

            RequestId = hasRequest ? latestRequest!.Id : null,

            TrackingCode = hasRequest
                ? latestRequest!.TrackingCode
                : null,

            Status = hasProfile
                ? "Approved"
                : hasRequest
                    ? latestRequest!.Status
                    : null,

            SubmittedAt = hasRequest
                ? latestRequest!.SubmittedAt
                : null,

            ReviewDescription = hasRequest
                ? latestRequest!.ReviewDescription
                : null
        };
    }

    public async Task<ApiResponse_New<List<ServiceProviderBranchRequestListDto>>> GetByBranchIdAsync(
    long branchId,
       CancellationToken ct = default)
    {
        var requests = await
            _requestRepository.GetByBranchIdWithDetailsAsync(branchId, ct);

        var result = requests.Select(x => new ServiceProviderBranchRequestListDto
        {
            RequestId = x.RequestId,
            TrackingCode = x.Request.TrackingCode,
            PersonFullName = $"{x.Request.User.Person.FirstName} {x.Request.User.Person.LastName}",
            DisplayName = x.Request.ServiceProviderRequestDetail?.DisplayName,
            Status = x.Status.ToString(),
            SubmittedAt = x.Request.SubmittedAt,
            SelectedServices = x.Services.Select(s => new SelectedBranchServiceDto
            {
                BranchServiceId = s.BranchServiceId,
                ServiceProviderBranchRequestId = s.BranchRequestId,
                ServiceTitle = s.BranchService?.Service?.Title ?? "نامشخص",
                Price = s.BranchService?.Price ?? 0,
                Duration = s.BranchService?.Duration ?? TimeSpan.Zero
            }).ToList()
        }).ToList();

        return new ApiResponse_New<List<ServiceProviderBranchRequestListDto>>
        {
            IsSuccess = true,
            Code = 200,
            Payload = result
        };
    }


    public async Task<ApiResponse_New<bool>> ApproveServiceProviderBranchAsync(ApproveServiceProviderBranchRequestDto dto, CancellationToken ct = default)
    {
        var currentUserId = _currentUserService.GetCurrentUserId();
        if (!currentUserId.HasValue)
            return new ApiResponse_New<bool> { IsSuccess = false, Code = 401, Message = "کاربر لاگین نکرده است." };

        await _unitOfWork.BeginTransactionAsync(ct);
        try
        {
            // 1. دریافت درخواست به همراه جزئیات
            var branchRequest = await _requestRepository.GetWithDetailsAsync(dto.BranchRequestId, ct)
                ?? throw new InvalidOperationException("درخواست عضویت یافت نشد.");

            if (branchRequest.Status != Domain.RequestAggregate.Enums.ServiceProviderBranchRequestStatus.Pending)
                throw new InvalidOperationException("این درخواست قبلاً بررسی شده است.");

            // 2. پیدا کردن نقش عضو (مثلاً "STAFF" یا "SERVICE_PROVIDER")
            var memberRole = await _branchRoleRepository.GetByCodeAsync("SERVICE_PROVIDER", ct)
                ?? throw new InvalidOperationException("نقش عضو شعبه در سیستم تعریف نشده است.");

            // 3. ثبت شخص به عنوان عضو شعبه
            var branchMember = new BranchMember(
                branchId: branchRequest.BranchId,
                personId: branchRequest.Request.User.PersonId,
                branchRoleId: memberRole.Id,
                startDate: DateOnly.FromDateTime(DateTime.UtcNow));

            await _branchMemberRepository.AddAsync(branchMember, ct);
            await _unitOfWork.SaveChangesAsync(ct); // ذخیره برای گرفتن Id

            // 4. ثبت سرویس‌های انتخاب شده برای این عضو
            foreach (var service in branchRequest.Services)
            {
                var memberService = new BranchMemberService(
                    branchServiceId: service.BranchServiceId,
                    price: service.BranchService.Price,
                    duration: service.BranchService.Duration);

                memberService.SetBranchMemberId(branchMember.Id);
                await _branchMemberServiceRepository.AddAsync(memberService, ct);
            }

            // 5. تغییر وضعیت درخواست به Approved
            branchRequest.Approve(currentUserId.Value, dto.ReviewDescription);

            await _unitOfWork.SaveChangesAsync(ct);
            await _unitOfWork.CommitAsync(ct);

            return new ApiResponse_New<bool>
            {
                IsSuccess = true,
                Code = 200,
                Message = "درخواست تایید و عضو به شعبه اضافه شد.",
                Payload = true
            };
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

}
