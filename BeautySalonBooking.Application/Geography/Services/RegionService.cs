using BeautySalonBooking.Application.Geography.Interfaces;
using BeautySalonBooking.Contracts.Common;
using BeautySalonBooking.Contracts.Geography.Dtos;
using BeautySalonBooking.Contracts.Geography.Requests;
using BeautySalonBooking.Domain.Base.UnitOfWork;
using BeautySalonBooking.Domain.GeographyAggregate.Entities;
using BeautySalonBooking.Domain.GeographyAggregate.Enums;
using BeautySalonBooking.Domain.GeographyAggregate.Repositories;

namespace BeautySalonBooking.Application.Geography.Services;

public class RegionService : IRegionService
{
    private readonly IRegionRepository _regionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegionService(IRegionRepository regionRepository, IUnitOfWork unitOfWork)
    {
        _regionRepository = regionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse_New<int>> CreateAsync(CreateRegionRequest request, CancellationToken ct = default)
    {
        try
        {
            if (await _regionRepository.CodeExistsAsync(request.Code, null, ct))
                return new ApiResponse_New<int> { IsSuccess = false, Code = 400, Message = "کد منطقه تکراری است." };

            Region entity;
            if (request.ParentId.HasValue)
            {
                var parent = await _regionRepository.GetByIdAsync(request.ParentId.Value, ct);
                if (parent == null)
                    return new ApiResponse_New<int> { IsSuccess = false, Code = 404, Message = "منطقه والد یافت نشد." };

                entity = new Region(request.Name, request.Code, (RegionType)request.Type, parent.Id);
            }
            else
            {
                entity = new Region(request.Name, request.Code, (RegionType)request.Type);
            }

            await _regionRepository.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return new ApiResponse_New<int> { IsSuccess = true, Code = 201, Message = "منطقه با موفقیت ایجاد شد.", Payload = entity.Id };
        }
        catch (Exception ex)
        {
            return new ApiResponse_New<int> { IsSuccess = false, Code = 400, Message = ex.InnerException?.Message ?? ex.Message };
        }
    }

    public async Task<ApiResponse_New<bool>> UpdateAsync(UpdateRegionRequest request, CancellationToken ct = default)
    {
        try
        {
            var entity = await _regionRepository.GetByIdAsync(request.Id, ct);
            if (entity == null)
                return new ApiResponse_New<bool> { IsSuccess = false, Code = 404, Message = "منطقه یافت نشد." };

            if (await _regionRepository.CodeExistsAsync(request.Code, request.Id, ct))
                return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = "کد منطقه تکراری است." };

            entity.Update(request.Name, request.Code, (RegionType)request.Type);
            _regionRepository.Update(entity);
            await _unitOfWork.SaveChangesAsync(ct);

            return new ApiResponse_New<bool> { IsSuccess = true, Code = 200, Message = "منطقه با موفقیت ویرایش شد.", Payload = true };
        }
        catch (Exception ex)
        {
            return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = ex.InnerException?.Message ?? ex.Message };
        }
    }

    public async Task<ApiResponse_New<bool>> DeleteAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _regionRepository.GetByIdAsync(id, ct);
            if (entity == null)
                return new ApiResponse_New<bool> { IsSuccess = false, Code = 404, Message = "منطقه یافت نشد." };

            // بررسی وجود فرزند
            var hasChildren = (await _regionRepository.GetChildrenAsync(id, ct)).Any();
            if (hasChildren)
                return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = "این منطقه دارای زیرمجموعه است و قابل حذف نیست." };

            _regionRepository.Delete(entity);
            await _unitOfWork.SaveChangesAsync(ct);

            return new ApiResponse_New<bool> { IsSuccess = true, Code = 200, Message = "منطقه با موفقیت حذف شد.", Payload = true };
        }
        catch (Exception ex)
        {
            return new ApiResponse_New<bool> { IsSuccess = false, Code = 400, Message = ex.InnerException?.Message ?? ex.Message };
        }
    }

    public async Task<ApiResponse_New<List<RegionDto>>> GetByParentIdAsync(int? parentId, CancellationToken ct = default)
    {
        var list = await _regionRepository.GetChildrenAsync(parentId, ct);

        var result = list.Select(x => new RegionDto
        {
            Id = x.Id,
            ParentId = x.ParentId,
            Name = x.Name,
            Code = x.Code,
            Type = (Contracts.Geography.Enums.RegionType)(int) x.Type
        }).ToList();

        return new ApiResponse_New<List<RegionDto>> { IsSuccess = true, Code = 200, Payload = result };
    }
}