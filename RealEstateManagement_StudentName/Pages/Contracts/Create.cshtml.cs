using BusinessLogic.Constants;
using BusinessLogic.Contracts.Dto;
using BusinessLogic.Contracts.Services;
using DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace RealEstateManagement_StudentName.Pages.Contracts;

[Authorize]
public class CreateModel : PageModel
{
    private readonly IContractService _contractService;
    private readonly Fa25realEstateDbContext _dbContext;

    public CreateModel(IContractService contractService, Fa25realEstateDbContext dbContext)
    {
        _contractService = contractService;
        _dbContext = dbContext;
    }

    [BindProperty]
    public ContractDto Contract { get; set; } = new();

    public SelectList Brokers { get; set; } = null!;
    public SelectList PropertyTypes { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        if (GetUserRole() != RoleConstants.Manager) return Forbid();
        await LoadDropdowns();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (GetUserRole() != RoleConstants.Manager) return Forbid();
        await LoadDropdowns();

        try
        {
            await _contractService.AddAsync(Contract, GetUserRole());
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return Page();
        }
    }

    private async Task LoadDropdowns()
    {
        var brokers = await _dbContext.Brokers.OrderBy(b => b.FullName).ToListAsync();
        Brokers = new SelectList(brokers, "BrokerId", "FullName");
        PropertyTypes = new SelectList(new[] { "Residential", "Commercial", "Land" });
    }

    private int GetUserRole()
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        return int.TryParse(roleClaim, out var r) ? r : 0;
    }
}