using HRBoxLibrary.Helper.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Salary.Core.Model.Enums;

namespace Salary.Core.Model
{
    public class ActiveParameterByDepartmentInputVM
    {
        public ActiveParameterDepartment Department { get; set; }
        public int? OrganId { get; set; }
        public int? PositionId { get; set; }
        public int? UserId { get; set; }
    }
    public class ActiveParameterByListVM
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime FromDate { get; set; }
        public int? OrganId { get; set; }
        public long? UserId { get; set; }
        public int? PositionId { get; set; }
        public List<ActiveParameterDataModelVM> DataModel { get; set; }
    }
    public class ActiveParameterDataModelVM
    {
        public Guid ParameterId { get; set; }
        public ParameterType parameterType { get; set; }
        public Operands operand { get; set; }
        public decimal Value { get; set; }
        public List<ActiveParameterCreateOptionsVM> ActiveFors { get; set; }
    }
    public class ActiveParameterCreateOptionsVM
    {
        public ActiveFor ActiveFor { get; set; }
        public bool  IsActived { get; set; }
    }
    public class ActiveParameterCreateVM
    {
        public int? OrganId { get; set; }
        public long? UserId { get; set; }
        public int? PositionId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Operands Operand { get; set; }
        public decimal Value { get; set; }
        public ActiveFor ActiveFor { get; set; }
        public ParameterType ParameterType { get; set; }
        public string FromDate { get; set; }
        public Guid ParameterId { get; set; }
    }

    //public class GetOrganListActiveParametersForTotalSalaryVM
    //{
    //    public int OrgId { get; set; }

    //}

    //public class ActiveParametersForTotalSalaryDTO
    //{
    //    public Guid Id { get; set; }

    //    public int OrganId { get; set; }

    //    public Guid? StaticParamId { get; set; }

    //    public Guid? DynamicParamId { get; set; }
    //}

    public class ActiveParametersUpdateVM
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Operands Operand { get; set; }
        public decimal Value { get; set; }
        public int? OrganId { get; set; }
        public long? UserId { get; set; }
        public int? PositionId { get; set; }
        public ActiveFor ActiveFor { get; set; }
        public ParameterType ParameterType { get; set; }
        public string FromDate { get; set; }
        public Guid ParameterId { get; set; }
    }
    public class GetPagedListActiveActiveParametersVM
    {
        public int OrganId { get; set; }
    }
   
    public class InsuranceCalculationResultForPaySlip
    {
        public decimal? InsuranceValue { get; set; } = 0;
        public decimal? TaxValue { get; set; } = 0;
    }
    public class ActiveParametersModel
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
    }

    public class ActiveTaxParamsDTO
    {
        public string FullName { get; set; }
        public long EmployeeId { get; set; }
        public Guid? AttachmentId { get; set; }
        public string? OrganizatioName { get; set; }
        public string? jobTitle { get; set; }
        public string? PositionTitle { get; set; }
        public int TaxBranchCode { get; set; }
        public string TaxBranchName { get; set; }
        public int AttendanceDays { get; set; }
        public decimal Total { get; set; }
        public List<ActiveParametersModel> ActiveParameters { get; set; }
    }
    
    public class ActiveInsuranceParamsDTO
    {
        public string FullName { get; set; }
        public long EmployeeId { get; set; }
        public Guid? AttachmentId { get; set; }
        public string OrganizatioName { get; set; }
        public string jobTitle { get; set; }
        public string PositionTitle { get; set; }
        public int InsuranceBranchCode { get; set; }
        public string InsuranceBranchName { get; set; }
        public int AttendanceDays { get; set; }
        public decimal Total { get; set; }
        public List<ActiveParametersModel> ActiveParameters { get; set; }
    }
    public class ActiveParamsDTO
    {
        public Guid Id { get; set; }
        public int? OrganId { get; set; }
        public long? UserId { get; set; }
        public int? PositionId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public Operands Operand { get; set; }
        public decimal Value { get; set; }
        public ActiveFor ActiveFor { get; set; }
        public ParameterType ParameterType { get; set; }
        public DateTime FromDate { get; set; }
        public Guid ParameterId { get; set; }
    }

}
