using DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Contracts.Dto
{
    public class ContractDto
    {
        public int ContractId { get; set; }

        public string ContractTitle { get; set; } = string.Empty;

        public string PropertyType { get; set; } = string.Empty;

        public DateOnly SigningDate { get; set; }

        public DateOnly ExpirationDate { get; set; }

        public int BrokerId { get; set; }
        public string BrokerFullName { get; set; } = string.Empty;

        public decimal Value { get; set; }

    }
}
