using HRBoxLibrary.Helper.Models;
using GetWay.Share.Model.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using static Salary.Core.Model.Enums;
using OperandType = Salary.Core.Model.Enums.OperandType;

namespace Salary.Core.Model
{
    public class CreateSalaryPayslipVM
    {

        public Guid SalaryLegalRulingId { get; set; }
        public int OverWork { get; set; }
        public int LowWork { get; set; }
        public int? Absent { get; set; }
        public int? Loan { get; set; }
        public int? Imprest { get; set; }
        public int? Reward { get; set; }
        public int? Forfeit { get; set; }
        public int? Total { get; set; }
        public bool? IsConfirmed { get; set; }
    }
    public class UpdateSalaryPayslipVM
    {
        public Guid Id { get; set; }
        public int OverWork { get; set; }
        public int LowWork { get; set; }
        public int? Absent { get; set; }
        public int? Loan { get; set; }
        public int? Imprest { get; set; }
        public int? Reward { get; set; }
        public int? Forfeit { get; set; }
        public int? Total { get; set; }
        public bool? IsConfirmed { get; set; }
    }
    public class GetPagedListSalaryPayslipVM
    {
    }


    public class StaticAndDynamicParamsVM
    {
        public int OrganId { get; set; }
    }
    public class GetPaySlipPersonnelsVM
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public int OrgId { get; set; }
    }
    public class GetPaySlipPersonnelsDTO
    {
        public Guid? PaySlipId { get; set; }
        public PaySlipStatus? PaySlipStatus { get; set; }
        public long UserId { get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public int Days { get; set; }
    }
    public class GetPaySlipsVM
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public long? UserId { get; set; }
        public int? OrgId { get; set; }
        public int? PositionId { get; set; }
    }

    public class ProcessPaySplipsVM
    {
        public ProcessPaySplips Personel { get; set; }
    }

    public class ProcessPaySplipsForQueueVM
    {
        public List<ProcessPaySplips> Personel { get; set; }
        public int Month { get; set; }
        public int year { get; set; }
    }

    public class ProcessPaySplips
    {
        public long UserId { get; set; }
    }

    public class ProcessPaySplipsResult
    {
        public List<ProcessPaySplipsErrors> Errors { get; set; }
        public List<ProcessPaySplipsSuccess> Success { get; set; }
    }

    public class ProcessPaySplipsErrors
    {
        public long Userid { get; set; }
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public string Messages { get; set; } = "اطلاعات کاربر برای صدور فیش حقوقی کامل نمیباشد";
    }

    public class ProcessPaySplipsSuccess
    {
        public long Userid { get; set; }
        public int? PositionId { get; set; }
        public int OrganId { get; set; }
        public string Messages { get; set; } = "اطلاعات کاربر برای صدور فیش حقوقی کامل نمیباشد";
        public List<SalaryPayslipDetailDto> Data { get; set; }
    }


    public class DynamicParamsperOrgan
    {
        public decimal? BaseSalary { get; set; }
        public decimal BaseSalaryDynamicParamsTotal { get; set; } = 0;
        public List<DynamicParamsData> BaseSalaryDynamicParamsBySeparations { get; set; }
    }
    public class DynamicParamsData
    {
        public decimal Value { get; set; }
        public string Name { get; set; }
        public Guid Id { get; set; }
    }
    public class DynamicParamsDataForInsurance
    {
        public decimal Value { get; set; }
        public string Name { get; set; }
        public Guid Id { get; set; }
    }

    public class StaticParamsData
    {
        public decimal Value { get; set; }
        public string Name { get; set; }
        public Guid Id { get; set; }
    }

    public class StaticParamsDataPerOrganAndYear
    {
        public OperandType operandType { get; set; }
        public decimal Value { get; set; }
        public string Name { get; set; }
        public Guid Id { get; set; }
    }

    public class StaticParamsperOrgan
    {
        public decimal? BaseSalary { get; set; }
        public decimal StaticParamsTotal { get; set; } = 0;
        public List<StaticParamsData> staticParamsDatas { get; set; }
    }


    public class StaticAndDynamicParamsDTO
    {
        public string Name { get; set; }
        public Guid Id { get; set; }
        public ParameterType paramType { get; set; }
    }
    public class SalaryPaySlips
    {
        public long EmployeeId { get; set; }
        public string FullName { get; set; }

        public string JobTitle { get; set; }

        public string Department { get; set; }
        public int Days { get; set; }
        public decimal EndOfYearBonus { get; set; }
        public decimal BonusAndBenefits { get; set; }
        public PaySlipStatus Status { get; set; }
    }
    public class SalaryPayslipDetailDto
    {
        public BaseSalaryPayslipDTO baseSalaryPayslipDTO { get; set; }
        public SalaryPayslipAttendanParameter salaryPayslipAttendanParameter { get; set; }
        public List<SalaryPayslipStaticParametersDto> salaryPayslipStaticParametersDto { get; set; }
        public List<SalaryPayslipDynamicParametersDto> salaryPayslipDynamicParametersDto { get; set; }

    }

    public class GetPaySlipeByOrgnInputVM
    {
        public int OrgId { get; set; }
    }
    public class GetPaySlipeByOrgnDTO
    {
        public Guid? AttachmentId { get; set; }
        public string FullName { get; set; }
        public long EmployeeId { get; set; }
        public string? JobTitle { get; set; }
        public string? PositionTitle { get; set; }
        public DateTime EmployementDate { get; set; }
        public string OrganizationTitle { get; set; }
    }

    public class GetPaySlipeByYeaAndOrgnDTO
    {
        public int Year { get; set; }
        public int InsuranceBranchCode { get; set; }
        public int TaxBranchCode { get; set; }
        public int Month { get; set; }
        public int People { get; set; }
        public int EditTimes { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal InsuranceAmount { get; set; }

        public PaySlipStatus Status { get; set; }
        public int OrgId { get; set; }

    }


    public class GetPaySlipeByUserIdAndYeaAndOrgnDTO
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalAmount { get; set; }
        public PaySlipStatus Status { get; set; }
        public int OrgId { get; set; }

    }

    public class GetPaySlipeByYeaAndOrgnVM
    {
        public int Year { get; set; }
        public int OrgId { get; set; }

    }

    public class GetPaySlipeByUserIdAndYeaAndOrgnVM
    {
        public int Year { get; set; }
        public int OrgId { get; set; }
        public long UserId { get; set; }

    }

    public class GetPaySlipsLogVM
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public long UserID { get; set; }
        public int OrgId { get; set; }
        public DateTime FromDate { get; set; }

    }
    public class RevertVM
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public long UserID { get; set; }
    }
    public class PaySlipEditHistoryVM
    {
        public int OrgId { get; set; }
    }
    public class PaySlipEditHistoryChangeDetail
    {
        public string ParamName { get; set; }
        public string Befor { get; set; }
        public string After { get; set; }
    }
    public class PaySlipPositiveParamsPrintResultDTO
    {
        public List<PaySlipDynamicPositiveParametersPrintResultDTO> PaySlipDynamicPositiveParams { get; set; }

        //[JsonProperty("RulingPositiveParams")]
        //public PaySlipRulingPositivePrintResultDTO RulingPositiveParams { get; set; }

        public PaySlipAttendancePositivePrintResultDTO PaySlipAttendancePositiveParams { get; set; }
    }

    public class PaySlipNegativeParamsPrintResultDTO
    {
        public PaySlipRulingNegativePrintResultDTO PaySlipRulingNegativeParams { get; set; }
        
        public PaySlipAttendanceNegativePrintResultDTO PaySlipAttendanceNegativeParams { get; set; }

        public List<PaySlipDynamicNegativeParametersPrintResultDTO> PaySlipDynamicNegativeParams { get; set; }

    }
    public class PaySlipAttendanceNegativePrintResultDTO
    {

        public decimal? KasrkarPrice { get; set; }
        public string? KasrkarTime { get; set; }
        public decimal? GhebatPrice { get; set; }
        public string? GhebatTime { get; set; }
        public decimal? TakhirPrice { get; set; }
        public string? TakhirTime { get; set; }
    }
    public class PaySlipAttendancePositivePrintResultDTO
    {
        public decimal? EzafekarPrice { get; set; }
        public string? EzafekarTime { get; set; }
        public decimal? MamurieatPrice { get; set; }
        public string? MamurieatTime { get; set; }
        public decimal? ShabkaryPrice { get; set; }
        public string? ShabkaryTime { get; set; }
        public decimal? TajilPrice { get; set; }
        public string? TajilTime { get; set; }
    }
    public class PaySlipRulingNegativePrintResultDTO
    {
        public decimal Tax { get; set; }
        public decimal Insurance { get; set; }
    }
    public class PaySlipRulingPositivePrintResultDTO
    {
        public decimal BasicThanWat { get; set; }
        public decimal ChildRight { get; set; }


    }
    public class PaySlipRulingPrintResultDTO
    {
        public List<PaySlipStaticParametersPrintResultDTO> StaticParameters { get; set; }

        public PaySlipRulingPositivePrintResultDTO PaySlipRulingPositiveParams { get; set; }
    }
    public class PaySlipDynamicPositiveParametersPrintResultDTO
    {
        public decimal Value { get; set; }
        public string ParameterName { get; set; }
    }

    public class PaySlipDynamicNegativeParametersPrintResultDTO
    {
        public decimal Value { get; set; }
        public string ParameterName { get; set; }
    }

    public class PaySlipStaticParametersPrintResultDTO
    {
        public decimal Value { get; set; }
        public string ParameterName { get; set; }
    }
    public class PaySlipPrintResultDTO
    {
        public Guid TrackingNo { get; set; }
        
        public decimal PurePlural { get; set; }
        
        public decimal NonPurePlural { get; set; }
        
        public string FullName { get; set; }

        public string? PositionTitle { get; set; }

        public string? JobTitle { get; set; }

        public string? SalaryCostTitle { get; set; }

        public string? InsuranceBranchName { get; set; }

        public PaySlipRulingPrintResultDTO RulingsInfo { get; set; }

        public PaySlipNegativeParamsPrintResultDTO PaySlipNegativeParams { get; set; }

        public PaySlipPositiveParamsPrintResultDTO PaySlipPositiveParams { get; set; }
    }
    public class PaySlipEditHistoryDetailDTO
    {
        public long EmployeeId { get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }

        public string ModifierUser { get; set; }
        public string ModifierJobTitle { get; set; }

        public string ModifierDepartment { get; set; }

        public string ChangeType { get; set; }
        public string EditDate { get; set; }
        public string EditTime { get; set; }
        public List<PaySlipEditHistoryChangeDetail> ChnagesLog { get; set; }


    }
    public class PaySlipEditHistoryDTO
    {
        public Guid Id { get; set; }
        public long EmployeeId { get; set; }
        public string FullName { get; set; }
        public string ModifierUser { get; set; }
        public string ChangeType { get; set; }
        public DateTime EditDate { get; set; }
        public string EditTime { get; set; }
    }
    public class RevertRecordsVM
    {
        public int Year { get; set; }
        public int Month { get; set; }

        public int OrganId { get; set; }

    }

    public class ConfirmRecordsVM
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int OrganId { get; set; }

    }
    
    public class FilterForPaySlipTaxList
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public int OrganId { get; set; }

    }
    
    public class FilterForPaySlipInsuranceList
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public int OrganId { get; set; }

    }

    public class SalaryPayslipDetailUpdateVM
    {
        public BaseSalaryPayslipUpdateVM Payslip { get; set; }
        public SalaryPayslipAttendanParameterUpdateVM AttendanParameter { get; set; }
        public List<SalaryPayslipStaticParametersUpdateVM> StaticParameters { get; set; }
        public List<SalaryPayslipDynamicParametersUpdateVM> DynamicParameters { get; set; }

    }

    public class BaseSalaryPayslipUpdateVM
    {
        public PaySlipStatus Status { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Total { get; set; }
        public decimal Bimeh { get; set; }
        public decimal BimehKarFarma { get; set; }
        public decimal BimehBeKari { get; set; }
        public decimal Tax { get; set; }
        public decimal Bpms { get; set; }
        public decimal BimehKargarPercent { get; set; }
        public decimal BimehKarFarmaPercent { get; set; }
        public decimal BimehBeKariPercent { get; set; }
    }
    public class BaseSalaryPayslipDTO
    {
        public Guid Id { get; set; }
        public DateTime CreatedOnDate { get; set; }
        public DateTime? ModifiedOnDate { get; set; }
        public long CreatedByUserId { get; set; }
        public long? ModifiedByUserId { get; set; }
        public PaySlipStatus Status { get; set; }
        public int OrgId { get; set; }
        public long Userid { get; set; }
        public int? PositionId { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Total { get; set; }
        public decimal Bimeh { get; set; }
        public decimal BimehKarFarma { get; set; }
        public decimal BimehBeKari { get; set; }
        public decimal Tax { get; set; }
        public decimal Bpms { get; set; }
        public decimal BimehKargarPercent { get; set; }
        public decimal BimehKarFarmaPercent { get; set; }
        public decimal BimehBeKariPercent { get; set; }
    }

    public class SalaryPayslipStaticParametersDto
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
        public OperandType OperandType { get; set; }
    }

    public class SalaryPayslipStaticParametersUpdateVM
    {
        public Guid Id { get; set; }
        public decimal Value { get; set; }
    }

    public class SalaryPayslipDynamicParametersDto
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
    }

    public class SalaryPayslipDynamicParametersUpdateVM
    {
        public Guid Id { get; set; }
        public decimal Value { get; set; }
    }

    public class SalaryPayslipAttendanParameter
    {
        public int WorkingDays { get; set; }
        public decimal? EzafekarPrice { get; set; }
        public decimal? KasrkarPrice { get; set; }
        public decimal? GhebatPrice { get; set; }
        public decimal? MamurieatPrice { get; set; }
        public decimal? ShabkaryPrice { get; set; }
        public decimal? TakhirPrice { get; set; }
        public decimal? TajilPrice { get; set; }
        public string? EzafekarTime { get; set; }
        public string? KasrkarTime { get; set; }
        public string? GhebatTime { get; set; }
        public string? MamurieatTime { get; set; }
        public string? ShabkaryTime { get; set; }
        public string? TakhirTime { get; set; }
        public string? TajilTime { get; set; }
    }

    public class SalaryPayslipAttendanParameterUpdateVM
    {
        public int WorkingDays { get; set; }
        public decimal? EzafekarPrice { get; set; }
        public decimal? KasrkarPrice { get; set; }
        public decimal? GhebatPrice { get; set; }
        public decimal? MamurieatPrice { get; set; }
        public decimal? ShabkaryPrice { get; set; }
        public decimal? TakhirPrice { get; set; }
        public decimal? TajilPrice { get; set; }
        public string? EzafekarTime { get; set; }
        public string? KasrkarTime { get; set; }
        public string? GhebatTime { get; set; }
        public string? MamurieatTime { get; set; }
        public string? ShabkaryTime { get; set; }
        public string? TakhirTime { get; set; }
        public string? TajilTime { get; set; }
    }

    public class GetSalaryPayslipVM
    {
        public int Userid { get; set; }
        public int PositionId { get; set; }
        public int OrgId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
    }
}
