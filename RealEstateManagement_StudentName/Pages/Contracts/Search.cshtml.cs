using BusinessLogic.Constants;
using BusinessLogic.Contracts.Dto;
using BusinessLogic.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace RealEstateManagement_StudentName.Pages.Contracts;

[Authorize]
public class SearchModel : PageModel
{
    private readonly IContractService _contractService;

    public SearchModel(IContractService contractService)
    {
        _contractService = contractService;
    }

    [BindProperty]
    public ContractSearchCondition Condition { get; set; } = new();

    public IEnumerable<IGrouping<string, ContractDto>>? SearchResults { get; set; }

    public SelectList PropertyTypeOptions { get; set; } = null!;

    public IActionResult OnGet()
    {
        if (GetUserRole() != RoleConstants.Manager)
            return Forbid();

        LoadPropertyTypeOptions();
        return Page();
    }

    public async Task<IActionResult> OnPostSearchAsync()
    {
        if (GetUserRole() != RoleConstants.Manager)
            return Forbid();

        LoadPropertyTypeOptions();

        try
        {
            SearchResults = await _contractService.SearchGroupedAsync(Condition, GetUserRole());
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
        }

        return Page();
    }

    private void LoadPropertyTypeOptions()
    {
        var types = new[] { "Residential", "Commercial", "Land" };
        PropertyTypeOptions = new SelectList(types);
    }

    private int GetUserRole()
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        return int.TryParse(roleClaim, out var r) ? r : 0;
    }
}