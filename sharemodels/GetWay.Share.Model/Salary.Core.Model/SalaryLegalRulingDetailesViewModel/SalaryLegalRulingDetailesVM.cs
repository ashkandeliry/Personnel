using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class CreateSalaryLegalRulingGroupResult
    {
        public long UserId { get; set; }
        public int? OrganId { get; set; }
        public long? PositionId { get; set; }
        public BoolResult Result { get; set; }
    }
    public class CreateSalaryLegalRulingDetaileVM
    {
        public Operands? Operand { get; set; }
        public decimal? Value { get; set; }
        public Guid? StaticParamId { get; set; }
        public Guid? DynamicParamId { get; set; }
        public bool IsStatic { get; set; }
        public Guid RulingId { get; set; }
        public Guid? LastRulingId { get; set; }
    }
    
    public class CreateSalaryLegalRulingDetaileSingleCreateVM
    {
        public Operands? Operand { get; set; }

        public decimal? Value { get; set; }
        public Guid? StaticParamId { get; set; }
        public Guid? DynamicParamId { get; set; }
        public bool IsStatic { get; set; }
    }

    public class UpdateSalaryLegalRulingDetaileVM
    {
        public Operands? Operand { get; set; }

        public decimal? Value { get; set; }

        public Guid? StaticParamId { get; set; }
        public Guid? DynamicParamId { get; set; }

        public bool IsStatic { get; set; }
        public Guid RulingId { get; set; }
    }
    public class SalaryLegalRulingDetaileDto
    {
        public Guid Id { get; set; }
        public Operands? Operand { get; set; }
        public decimal? Value { get; set; }
        public Guid? StaticParamId { get; set; }
        public Guid? DynamicParamId { get; set; }
        public bool IsStatic { get; set; }
        public Guid RulingId { get; set; }
        public Guid? LastRulingId { get; set; }


    }
    public class GetPagedListSalaryLegalRulingDetaileVM
    {

    }
}
