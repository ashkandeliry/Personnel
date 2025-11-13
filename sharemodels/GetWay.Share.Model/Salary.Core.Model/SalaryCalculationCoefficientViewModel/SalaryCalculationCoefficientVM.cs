using Newtonsoft.Json;
using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class CreateSalaryCalculationCoefficientVM
    {
        public int OrgId { get; set; }
        public int UserId { get; set; }
        public int PositionId { get; set; }
        public int Value { get; set; }
        public Operands Operand { get; set; }
        public Guid AttendanceId { get; set; }

    }
    public class UpdateSalaryCalculationCoefficientVM
    {
        public int OrgId { get; set; }
        public int UserId { get; set; }
        public int PositionId { get; set; }
        public int Value { get; set; }
        public Operands Operand { get; set; }
        public Guid AttendanceId { get; set; }


    }
    public class SalaryCalculationCoefficientDto
    {
        public Guid? Id { get; set; }
        public int OrgId { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public decimal Value { get; set; }
        public Operands Operand { get; set; }
    }
    public class GetPagedListSalaryCalculationCoefficientVM
    {

    }
}
