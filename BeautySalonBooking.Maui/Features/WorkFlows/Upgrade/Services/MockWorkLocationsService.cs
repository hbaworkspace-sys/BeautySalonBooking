
using BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Models;

namespace BeautySalonBooking.Maui.Features.WorkFlows.Upgrade.Services;

public class MockWorkLocationService : IWorkLocationService
{
    private const int MockDelay = 300;

    private readonly List<OrganizationItemModel> _organizations =
    [
        new()
        {
            Id = 1,
            Title = "آکادمی و سالن زیبایی ماهور",
            Description = "ارائه خدمات تخصصی زیبایی و مراقبت مو",
            Address = "تهران، سعادت‌آباد"
        },
        new()
        {
            Id = 2,
            Title = "گروه سالن‌های زیبایی آناهید",
            Description = "مجموعه تخصصی خدمات آرایش و میکاپ",
            Address = "کرج، عظیمیه"
        },
        new()
        {
            Id = 3,
            Title = "سالن زیبایی آوید",
            Description = "خدمات تخصصی زیبایی، رنگ و مراقبت مو",
            Address = "شیراز، معالی‌آباد"
        }
    ];

    private readonly Dictionary<long, List<BranchItemModel>> _branches = new()
    {
        [1] =
        [
            CreateBranch(101, 1, "شعبه سعادت‌آباد",
                "تهران، سعادت‌آباد، بلوار دریا"),

            CreateBranch(102, 1, "شعبه شهرک غرب",
                "تهران، شهرک غرب، بلوار فرحزادی"),

            CreateBranch(103, 1, "شعبه ونک",
                "تهران، میدان ونک")
        ],

        [2] =
        [
            CreateBranch(201, 2, "شعبه عظیمیه",
                "کرج، عظیمیه، میدان مهران"),

            CreateBranch(202, 2, "شعبه گوهردشت",
                "کرج، گوهردشت، بلوار اصلی")
        ],

        [3] =
        [
            CreateBranch(301, 3, "شعبه معالی‌آباد",
                "شیراز، معالی‌آباد، خیابان پزشکان"),

            CreateBranch(302, 3, "شعبه قصرالدشت",
                "شیراز، قصرالدشت")
        ]
    };

    public async Task<PagedResult<OrganizationItemModel>> SearchOrganizationsAsync(
        string searchText,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(MockDelay, cancellationToken);

        var filtered = _organizations
            .Where(x => x.Title.Contains(
                searchText,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        var items = filtered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new OrganizationItemModel
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Address = x.Address,
                Logo = x.Logo
            })
            .ToList();

        return new PagedResult<OrganizationItemModel>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            HasMore = page * pageSize < filtered.Count
        };
    }

    public async Task<IReadOnlyList<BranchItemModel>> GetBranchesAsync(
        long organizationId,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(MockDelay, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        if (!_branches.TryGetValue(organizationId, out var branches))
            return [];

        var result = new List<BranchItemModel>();

        foreach (var source in branches)
        {
            var branch = new BranchItemModel
            {
                Id = source.Id,
                OrganizationId = source.OrganizationId,
                Title = source.Title,
                Address = source.Address
            };

            foreach (var expertiseId in source.ExpertiseSelection.ExpertiseIds)
                branch.ExpertiseSelection.ExpertiseIds.Add(expertiseId);

            result.Add(branch);
        }

        return result;
    }

    private static BranchItemModel CreateBranch(
        long id,
        long organizationId,
        string title,
        string address,
        params int[] expertiseIds)
    {
        var branch = new BranchItemModel
        {
            Id = id,
            OrganizationId = organizationId,
            Title = title,
            Address = address
        };

        foreach (var expertiseId in expertiseIds)
            branch.ExpertiseSelection.ExpertiseIds.Add(expertiseId);

        return branch;
    }
}
