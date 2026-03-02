using BusinessLogic.Contracts.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Contracts.Services
{
    public interface IContractService
    {
        Task<(IEnumerable<ContractDto> Items, int TotalCount)> GetContractsAsync(int pageIndex, int pageSize);
        Task<ContractDto?> GetByIdAsync(int contractId);
        Task<ContractDto> AddAsync(ContractDto contract, int currentUserRole);
        Task<ContractDto> UpdateAsync(ContractDto contract, int currentUserRole);
        Task DeleteAsync(int contractId, int currentUserRole);
        Task<IEnumerable<IGrouping<string, ContractDto>>> SearchGroupedAsync(ContractSearchCondition condition, int currentUserRole);
    }
}
