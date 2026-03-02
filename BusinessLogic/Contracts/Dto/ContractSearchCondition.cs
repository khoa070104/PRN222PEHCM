using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Contracts.Dto
{
    public class ContractSearchCondition
    {
        public string? ContractTitle { get; set; }
        public string? PropertyType { get; set; }
        public DateOnly? SigningDate { get; set; }

        public bool UseOr { get; set; } = false;
    }
}
