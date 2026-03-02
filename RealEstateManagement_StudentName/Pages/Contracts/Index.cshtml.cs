using BusinessLogic.Constants;
using BusinessLogic.Contracts.Dto;
using BusinessLogic.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace RealEstateManagement_StudentName.Pages.Contracts;

[Authorize]
public class IndexModel : PageModel
{
    private const int PageSize = 3;
    private readonly IContractService _contractService;

    public IndexModel(IContractService contractService) => _contractService = contractService;

    public IEnumerable<ContractDto> Contracts { get; set; } = new List<ContractDto>();
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public bool IsManager => GetUserRole() == RoleConstants.Manager;

    public async Task<IActionResult> OnGetAsync(int pageIndex = 1)
    {
        if (pageIndex < 1) pageIndex = 1;
        CurrentPage = pageIndex;

        var (items, totalCount) = await _contractService.GetContractsAsync(pageIndex, PageSize);
        Contracts = items;

        // 10 Record 
        // Mỗi trang = 3 record 
        // (Làm tròn tiến)Trang = TotalRecord / RecordPerPage
        TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        if (TotalPages < 1) TotalPages = 1;

        return Page();
    }

    private int GetUserRole()
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        return int.TryParse(roleClaim, out var r) ? r : 0;
    }
}