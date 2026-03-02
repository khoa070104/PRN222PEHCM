using BusinessLogic.Contracts.Dto;
using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.Constants;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Contracts.Services
{
    public class ContractService : IContractService
    {
        private readonly Fa25realEstateDbContext _dbContext;

        private const int MinContractTitleLength = 5;
        private const int MaxContractTitleLength = 100;
        private const decimal MinContractValue = 1000m;
        public ContractService(Fa25realEstateDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<(IEnumerable<ContractDto> Items, int TotalCount)> GetContractsAsync(int pageIndex, int pageSize) // 1,3
        {
            var query = _dbContext.Contracts
                .Include(c => c.Broker)
                .OrderByDescending(c => c.ContractId);

            var totalCount = await query.CountAsync();

            // PageIndex    Skip    Take
            //     1         0       3
            //     2         3       3
            //     3
            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ContractDto
                {
                    ContractId = c.ContractId,
                    ContractTitle = c.ContractTitle,
                    PropertyType = c.PropertyType,
                    SigningDate = c.SigningDate,
                    ExpirationDate = c.ExpirationDate,
                    BrokerId = c.BrokerId,
                    BrokerFullName = c.Broker.FullName,
                    Value = c.Value
                })
                .ToListAsync();

            return (items, totalCount);
        }
        

        public async Task<ContractDto?> GetByIdAsync(int contractId)
        {
            var contract = await _dbContext.Contracts
                .Include(c => c.Broker)
                .FirstOrDefaultAsync(c => c.ContractId == contractId);

            if (contract == null) return null;

            return new ContractDto
            {
                ContractId = contract.ContractId,
                ContractTitle = contract.ContractTitle,
                PropertyType = contract.PropertyType,
                SigningDate = contract.SigningDate,
                ExpirationDate = contract.ExpirationDate,
                BrokerId = contract.BrokerId,
                BrokerFullName = contract.Broker.FullName,
                Value = contract.Value
            };
        }

        public async Task<ContractDto> AddAsync(ContractDto dto, int currentUserRole)
        {
            EnsureManager(currentUserRole);
            ValidateContract(dto);

            var brokerExists = await _dbContext.Brokers.AnyAsync(b => b.BrokerId == dto.BrokerId);
            if (!brokerExists)
            {
                throw new Exception(MessageConstants.BrokerInvalid);
            }

            var entity = new Contract
            {
                ContractTitle = dto.ContractTitle,
                PropertyType = dto.PropertyType,
                SigningDate = dto.SigningDate,
                ExpirationDate = dto.ExpirationDate,
                BrokerId = dto.BrokerId,
                Value = dto.Value
            };

            _dbContext.Contracts.Add(entity);
            await _dbContext.SaveChangesAsync();

            await _dbContext.Entry(entity).Reference(c => c.Broker).LoadAsync();

            dto.ContractId = entity.ContractId;
            dto.BrokerFullName = entity.Broker.FullName;
            return dto;
        }

        public async Task<ContractDto> UpdateAsync(ContractDto dto, int currentUserRole)
        {
            EnsureManager(currentUserRole);
            ValidateContract(dto);

            var entity = await _dbContext.Contracts
                .Include(c => c.Broker)
                .FirstOrDefaultAsync(c => c.ContractId == dto.ContractId);

            if (entity == null)
            {
                throw new Exception(MessageConstants.ContractNotFound);
            }

            entity.ContractTitle = dto.ContractTitle;
            entity.PropertyType = dto.PropertyType;
            entity.SigningDate = dto.SigningDate;
            entity.ExpirationDate = dto.ExpirationDate;
            entity.BrokerId = dto.BrokerId;
            entity.Value = dto.Value;

            await _dbContext.SaveChangesAsync();

            await _dbContext.Entry(entity).Reference(c => c.Broker).LoadAsync();

            dto.BrokerFullName = entity.Broker.FullName;
            return dto;
        }

        public async Task DeleteAsync(int contractId, int currentUserRole)
        {
            EnsureManager(currentUserRole);

            var entity = await _dbContext.Contracts.FindAsync(contractId);
            if (entity == null)
            {
                throw new Exception(MessageConstants.ContractNotFound);
            }

            _dbContext.Contracts.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<IGrouping<string, ContractDto>>> SearchGroupedAsync(
            ContractSearchCondition condition,
            int currentUserRole)
        {
            EnsureStaffOrManager(currentUserRole);
            // Toán tử : && (AND) và || (OR)
            var query = _dbContext.Contracts
                .Include(c => c.Broker)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(condition.ContractTitle))
            {
                query = query.Where(c => c.ContractTitle.Contains(condition.ContractTitle));
                    
            }

            if (!string.IsNullOrWhiteSpace(condition.PropertyType))
            {
                // Title: Áo Bà Ba
                // Property Type: Áo

                // Web có 2 tính năng: SEARCH CẢ 2 ĐK - SEARCH 1 trong 2 ĐK
                if (condition.UseOr)
                {
                    query = query.Where(c => c.PropertyType.Contains(condition.PropertyType)
                                             || c.ContractTitle.Contains(condition.ContractTitle ?? ""));
                }
                else
                {
                    query = query.Where(c => c.PropertyType.Contains(condition.PropertyType));
                }
            }

            if (condition.SigningDate.HasValue)
            {
                if (condition.UseOr)
                {
                    query = query.Where(c => c.SigningDate == condition.SigningDate.Value
                                             || c.ContractTitle.Contains(condition.ContractTitle ?? "")
                                             || c.PropertyType.Contains(condition.PropertyType ?? ""));
                }
                else
                {
                    query = query.Where(c => c.SigningDate == condition.SigningDate.Value);
                }
            }

            var list = await query
                .OrderByDescending(c => c.ContractId)
                .Select(c => new ContractDto
                {
                    ContractId = c.ContractId,
                    ContractTitle = c.ContractTitle,
                    PropertyType = c.PropertyType,
                    SigningDate = c.SigningDate,
                    ExpirationDate = c.ExpirationDate,
                    BrokerId = c.BrokerId,
                    BrokerFullName = c.Broker.FullName,
                    Value = c.Value
                })
                .ToListAsync();

            var grouped = list.GroupBy(c => $"{c.ContractTitle} | {c.PropertyType} | {c.SigningDate}");
            return grouped;
        }

        private static void EnsureManager(int currentUserRole)
        {
            if (currentUserRole != RoleConstants.Manager)
            {
                throw new Exception(MessageConstants.Unauthorized);
            }
        }

        private static void EnsureStaffOrManager(int currentUserRole)
        {
            if (currentUserRole != RoleConstants.Manager &&
                currentUserRole != RoleConstants.Staff)
            {
                throw new Exception(MessageConstants.Unauthorized);
            }
        }

        private static void ValidateContract(ContractDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.ContractTitle) ||
                dto.ContractTitle.Length < MinContractTitleLength ||
                dto.ContractTitle.Length > MaxContractTitleLength ||
                dto.ContractTitle.Any(ch => ch is '@' or '#' or '$' or '%' or '^'))
            {
                throw new Exception(MessageConstants.ContractTitleInvalid);
            }

            var allowedTypes = new[] { "Residential", "Commercial", "Land" };
            if (!allowedTypes.Contains(dto.PropertyType))
            {
                throw new Exception(MessageConstants.ContractTitleInvalid);
            }

            if (dto.SigningDate > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new Exception(MessageConstants.ContractTitleInvalid);
            }

            if (dto.ExpirationDate <= dto.SigningDate)
            {
                throw new Exception(MessageConstants.ContractTitleInvalid);
            }

            if (dto.Value <= MinContractValue)
            {
                throw new Exception(MessageConstants.ValueInvalid);
            }
        }
    }
}
