using BusinessLogic.Constants;
using BusinessLogic.Contracts.Dto;
using BusinessLogic.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEstateManagement_StudentName.Hubs;
using System.Security.Claims;

namespace RealEstateManagement_StudentName.Pages.Contracts;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly IContractService _contractService;
    private readonly ContractHub _hubContext;

    public DeleteModel(IContractService contractService, ContractHub hubContext)
    {
        _contractService = contractService;
        _hubContext = hubContext;
    }

    [BindProperty]
    public ContractDto? Contract { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null) return NotFound();
        Contract = await _contractService.GetByIdAsync(id.Value);
        if (Contract == null) return NotFound();
        if (GetUserRole() != RoleConstants.Manager) return Forbid();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null) return NotFound();
        if (GetUserRole() != RoleConstants.Manager) return Forbid();

        try
        {
            await _contractService.DeleteAsync(id.Value, GetUserRole());
            await _hubContext.NotifyContractDeleted();
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            Contract = await _contractService.GetByIdAsync(id.Value);
            return Page();
        }
    }

    private int GetUserRole()
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        return int.TryParse(roleClaim, out var r) ? r : 0;
    }
}