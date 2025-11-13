using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class CreateSalaryLegalRulingValueVM
    {
        public Guid SalaryLegalRulingId { get; set; }
        public Guid SalaryDynamicParameterId { get; set; }
        public decimal? Value { get; set; }
    }
    


    public class ListCreateSalaryLegalRulingValueItems
    {
        public Guid SalaryLegalRulingId { get; set; }
        public Guid SalaryDynamicParameterId { get; set; }
        public decimal Value { get; set; }
    }

    
    public class ListCreateSalaryLegalRulingValueVM
    {
        public List<ListCreateSalaryLegalRulingValueItems> Items { get; set; }
    }
    
    public class ListCreateSalaryLegalRulingValueVMByUserInfo
    {
        public List<ListCreateSalaryLegalRulingValueItems> Items { get; set; }
        public long UserId { get; set; }
    }

    public class UpdateSalaryLegalRulingValueVM
    {
        public decimal? Value { get; set; }
        public Guid SalaryLegalRulingId { get; set; }
        public Guid SalaryDynamicParameterId { get; set; }

    }
    
    public class UpdateSalaryLegalRulingValueVMForRulingUpdate
    {
        public Guid Id { get; set; }
        public decimal? Value { get; set; }

    }

    public class SalaryLegalRulingValueDto
    {
        public Guid Id { get; set; }
        public Guid SalaryLegalRulingId { get; set; }
        public Guid SalaryDynamicParameterId { get; set; }
        public decimal? Value { get; set; }
        public long CreatedByUserId { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public DateTime LastModifiedOnDate { get; set; }
        public long LastModifiedByUserId { get; set; }
    }
    
    public class SalaryLegalRulingValueDtoFroUpdateRiling
    {
        public Guid Id { get; set; }
        public Guid SalaryDynamicParameterId { get; set; }
        public decimal? Value { get; set; }
    }

    public class GetPagedListSalaryLegalRulingValueVM
    {

    }
    public class MonthsByYearDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string MonthTitle  { get;set; }
        public int Value { get; set; }
        public Status Status { get; set; }
        public string StatusStr { get; set; }
        public int PersonalCount { get; set; }
        public int TotalPrice { get; set; }
    }
}
