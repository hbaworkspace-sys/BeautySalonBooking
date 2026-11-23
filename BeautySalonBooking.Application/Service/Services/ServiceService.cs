using BeautySalonBooking.Application.Service.Interfaces;
using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Service.Dtos;
using BeautySalonBooking.Contracts.Service.Requests;
using BeautySalonBooking.Contracts.Service.Responses;
using BeautySalonBooking.Domain.Base.Enums;
using BeautySalonBooking.Domain.Base.UnitOfWork;
using BeautySalonBooking.Domain.ServiceAggregate.Entities;
using BeautySalonBooking.Domain.ServiceAggregate.Repositories;

namespace BeautySalonBooking.Application.Service.Services;

public sealed class ServiceService : IServiceService
{
    private readonly IServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ServiceService(IServiceRepository serviceRepository, IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<ApiResponse_New<GetServicesByCategoryResponse>> GetByCategoryAsync(
        GetServicesByCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var services = await _serviceRepository.GetByCategoryIdAsync(
            request.CategoryId,
            cancellationToken);

        var response = new GetServicesByCategoryResponse
        {
            Services = services
                .Select(serviceItem => new ServiceDto
                {
                    Id = serviceItem.Id,
                    CategoryId = serviceItem.CategoryId,
                    Title = serviceItem.Title,
                    Code = serviceItem.Code,
                    Description = serviceItem.Description,
                    BasePrice = serviceItem.BasePrice,
                    BaseDuration = serviceItem.BaseDuration,
                    Media = serviceItem.Media
                        .OrderBy(media => media.DisplayOrder)
                        .Select(media => new ServiceMediaDto
                        {
                            FileName = media.FileName,
                            ContentType = media.ContentType,
                            FileSize = media.FileSize,
                            Content = media.Content,
                            DisplayOrder = media.DisplayOrder
                        })
                        .ToList()
                })
                .ToList()
        };

        return new ApiResponse_New<GetServicesByCategoryResponse>
        {
            IsSuccess = true,
            Code = 200,
            Payload = response
        };
    }

    public async Task<ApiResponse_New<long>> CreateAsync(CreateServiceRequest request, CancellationToken ct = default)
    {
        try
        {
            if (await _serviceRepository.CodeExistsAsync(request.Code, null, ct))
                return new ApiResponse_New<long> { IsSuccess = false, Code = 400, Message = "کد سرویس تکراری است." };

            var entity = new BeautySalonBooking.Domain.ServiceAggregate.Entities.Service(
                categoryId: request.CategoryId,
                title: request.Title,
                code: request.Code,
                basePrice: request.BasePrice,
                baseDuration: request.BaseDuration,
                description: request.Description,
                glyph: request.Glyph);

            foreach (var media in request.Media)
            {
                byte[] content;
                try
                {
                    var base64 = media.Base64Content.Contains(",") ? media.Base64Content.Split(',')[1] : media.Base64Content;
                    content = Convert.FromBase64String(base64);
                }
                catch (FormatException)
                {
                    return new ApiResponse_New<long> { IsSuccess = false, Code = 400, Message = $"فرمت Base64 برای فایل {media.FileName} نامعتبر است." };
                }

                var serviceMedia = new ServiceMedia(
                    fileName: media.FileName,
                    contentType: media.ContentType,
                    content: content,
                    type: MediaType.Main, // فرض بر این است که فقط عکس داریم
                    displayOrder: media.DisplayOrder);

                entity.AddMedia(serviceMedia);
            }

            await _serviceRepository.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return new ApiResponse_New<long> { IsSuccess = true, Code = 201, Message = "سرویس با موفقیت ایجاد شد.", Payload = entity.Id };
        }
        catch (Exception ex)
        {
            return new ApiResponse_New<long> { IsSuccess = false, Code = 400, Message = ex.InnerException?.Message ?? ex.Message };
        }
    }

    public async Task<ApiResponse_New<bool>> UpdateAsync(UpdateServiceRequest request, CancellationToken ct = default)
    {
        try
        {
            var entity = await _serviceRepository.GetWithMediaAsync(request.Id, ct);
            if (entity == null) return new ApiResponse_New<bool> { IsSuccess = false, Code = 404, Message = "سرویس یافت نشد." };

            if (await _serviceRepository.CodeExistsAsync(request.Code, request.Id, ct))
                return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = "کد سرویس تکراری است." };

            entity.Update(
                categoryId: request.CategoryId,
                title: request.Title,
                code: request.Code,
                basePrice: request.BasePrice,
                baseDuration: request.BaseDuration,
                description: request.Description,
                glyph: request.Glyph);

            var mediaToRemove = entity.Media.Where(m => !request.MediaIdsToKeep.Contains(m.Id)).ToList();
            foreach (var media in mediaToRemove) entity.RemoveMedia(media);

            foreach (var media in request.Media)
            {
                byte[] content;
                try
                {
                    var base64 = media.Base64Content.Contains(",") ? media.Base64Content.Split(',')[1] : media.Base64Content;
                    content = Convert.FromBase64String(base64);
                }
                catch (FormatException)
                {
                    return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = $"فرمت Base64 برای فایل {media.FileName} نامعتبر است." };
                }

                var serviceMedia = new ServiceMedia(
                    fileName: media.FileName,
                    contentType: media.ContentType,
                    content: content,
                    type: MediaType.Main,
                    displayOrder: media.DisplayOrder);

                entity.AddMedia(serviceMedia);
            }

            _serviceRepository.Update(entity);
            await _unitOfWork.SaveChangesAsync(ct);

            return new ApiResponse_New<bool> { IsSuccess = true, Code = 200, Message = "سرویس با موفقیت ویرایش شد.", Payload = true };
        }
        catch (Exception ex)
        {
            return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = ex.InnerException?.Message ?? ex.Message };
        }
    }

    public async Task<ApiResponse_New<bool>> DeleteAsync(long id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _serviceRepository.GetByIdAsync(id, ct);
            if (entity == null) return new ApiResponse_New<bool> { IsSuccess = false, Code = 404, Message = "سرویس یافت نشد." };

            _serviceRepository.Delete(entity);
            await _unitOfWork.SaveChangesAsync(ct);

            return new ApiResponse_New<bool> { IsSuccess = true, Code = 200, Message = "سرویس حذف شد.", Payload = true };
        }
        catch (Exception ex)
        {
            return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = ex.InnerException?.Message ?? ex.Message };
        }
    }

    public async Task<ApiResponse_New<ServiceDto>> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var entity = await _serviceRepository.GetWithMediaAsync(id, ct);
        if (entity == null) return new ApiResponse_New<ServiceDto> { IsSuccess = false, Code = 404, Message = "سرویس یافت نشد." };

        var dto = new ServiceDto
        {
            Id = entity.Id,
            CategoryId = entity.CategoryId,
            CategoryTitle = entity.Category?.Title ?? "",
            Title = entity.Title,
            Code = entity.Code,
            Description = entity.Description,
            BasePrice = entity.BasePrice,
            BaseDuration = entity.BaseDuration,
            Glyph = entity.Glyph,
            Media = entity.Media.Select(m => new ServiceMediaDto
            {
                Id = m.Id,
                FileName = m.FileName,
                ContentType = m.ContentType,
                FileSize = m.FileSize,
                Content = m.Content,
                DisplayOrder = m.DisplayOrder
            }).ToList()
        };

        return new ApiResponse_New<ServiceDto> { IsSuccess = true, Code = 200, Payload = dto };
    }

    public async Task<ApiResponse_New<List<ServiceDto>>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _serviceRepository.GetAllAsync(ct);
        // برای سادگی، GetWithMediaAsync را برای هرکدام صدا نمی‌زنیم؛ در صورت نیاز به بهینه‌سازی، یک متد GetWithDetailsAsync در ریپازیتوری بسازید
        var list = items.Select(x => new ServiceDto
        {
            Id = x.Id,
            CategoryId = x.CategoryId,
            CategoryTitle = x.Category?.Title ?? "",
            Title = x.Title,
            Code = x.Code,
            Description = x.Description,
            BasePrice = x.BasePrice,
            BaseDuration = x.BaseDuration,
            Glyph = x.Glyph
        }).ToList();

        return new ApiResponse_New<List<ServiceDto>> { IsSuccess = true, Code = 200, Payload = list };
    }


}