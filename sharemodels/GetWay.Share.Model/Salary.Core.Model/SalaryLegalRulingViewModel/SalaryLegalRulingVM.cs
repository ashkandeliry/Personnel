using HRBoxLibrary.Helper.Models;
using GetWay.Share.Model.Enums;
using Newtonsoft.Json;
using static Salary.Core.Model.Enums;
using HRBoxLibrary.Helper.Enum;

namespace Salary.Core.Model
{
    public class CloneByOrganPositionForTaxOrInsuranceBranchVM
    {
        public BranchType BranchType { get; set; }
        public Guid BranchId { get; set; }
        public int OrganId { get; set; }
    }
    public class CloneSalaryLegalRulingVM
    {
        public BranchType BranchType { get; set; }
        public Guid TaxBranchId { get; set; }
        public Guid InsuranceBranchId { get; set; }
        public Guid NewTaxBranchId { get; set; }
        public Guid NewInsuranceBranchId { get; set; }
        public int OrganId { get; set; }
    }
    public class CreateLegalRulingByGroupVM
    {
        public PersonnelBySectionSplitor GroupBy { get; set; }
        public int? DepartmentId { get; set; }
        public int? OrganizationId { get; set; }
        public CreateSalaryLegalRulingByGroupVM RulingInfo { get; set; }
    }

    public class CreateSalaryLegalRulingByGroupVM
    {
        public DateTime? FromDate { get; set; }
        public bool ChangeFinancialParams { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }

        public int? JobId { get; set; }
        public Guid? SalaryCostItemId { get; set; }
        public Guid? RulingTypeId { get; set; }
        public decimal? bimehKargar { get; set; }
        public decimal? bimehKarfarma { get; set; }
        public decimal? bimehBikari { get; set; }
        public Guid InsuranceBranchId { get; set; }
        public Guid TaxBranchId { get; set; }
        public Guid? CategoryId { get; set; }
        public bool EditTax { get; set; }
        public int? TaxValue { get; set; }
        public List<CreateSalaryLegalRulingDetaileVM> RulingDetailes { get; set; }
    }

    public class CreateSalaryLegalRulingVM
    {
        public DateTime? FromDate { get; set; }
        public bool ChangeFinancialParams { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public int? JobId { get; set; }
        public Guid? SalaryCostItemId { get; set; }
        public Guid? RulingTypeId { get; set; }
        public long? UserId { get; set; }
        public int? OrganId { get; set; }
        public int? PositionId { get; set; }
        public decimal? bimehKargar { get; set; }
        public decimal? bimehKarfarma { get; set; }
        public decimal? bimehBikari { get; set; }
        public Guid InsuranceBranchId { get; set; }
        public Guid TaxBranchId { get; set; }
        public Guid? CategoryId { get; set; }
        public bool EditTax { get; set; }
        public int? TaxValue { get; set; }
        public List<CreateSalaryLegalRulingDetaileVM> RulingDetailes { get; set; }
    }
    public class UpdateSalaryLegalRulingVM
    {
        public bool ChangeFinancialParams { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public DateTime? FromDate { get; set; }
        public int? BaseSalary { get; set; }
        public int? JobId { get; set; }

        public Guid SalaryCostItemId { get; set; }

        public Guid RulingTypeId { get; set; }
        public decimal? bimehKargar { get; set; }
        public decimal? bimehKarfarma { get; set; }
        public decimal? bimehBikari { get; set; }
        public Guid InsuranceBranchId { get; set; }
        public Guid TaxBranchId { get; set; }
        public Guid? CategoryId { get; set; }
        public int OrganId { get; set; }
        public long UserId { get; set; }
        public int? PositionId { get; set; }
        public bool EditTax { get; set; }
        public int? TaxValue { get; set; }
        public List<CreateSalaryLegalRulingDetaileVM> RulingDetailes { get; set; }
        public List<CreateSalaryLegalRulingValueVM> RulingValues { get; set; }

    }
    public class SalaryLegalRulingDto
    {
        public Guid Id { get; set; }
        public long? EmployeeId { get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public int? Base { get; set; }
        public DateTime? FromDate { get; set; }
        public bool ChangeFinancialParams { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? BaseSalary { get; set; }
        public int? JobId { get; set; }
        public int? OrganizationId { get; set; }
        public int? PositionId { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryStr { get; set; }
        public Guid? TypeId { get; set; }
        public decimal? bimehKargar { get; set; }
        public decimal? bimehKarfarma { get; set; }
        public decimal? bimehBikari { get; set; }
        public int? TaxValue { get; set; }
        public string CreationDate { get; set; }
        public SalaryCostItemDto CostItem { get; set; }
        public SalaryLegalRulingTypeDto RulingType { get; set; }
        public UserTaxesDto TaxBranch { get; set; }
        public UserInsuranceDto InsuranceBranch { get; set; }
        public List<SalaryLegalRulingDetaileDto> RulingDetaile { get; set; }
        public List<SalaryLegalRulingValueDto> RulingDynamicParamsValue { get; set; }
        public List<SalaryStaticParameterDto> RulingStaticParamsValue { get; set; }


    }
    
    
    public class SalaryLegalRulingForGroupListDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        
        public string Category { get; set; }
        
        public string SlipType { get; set; }
        public int? Base { get; set; }
        public DateTime? FromDate { get; set; }
        public bool ChangeFinancialParams { get; set; }
        public string Description { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? BaseSalary { get; set; }
        public int? JobId { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryStr { get; set; }
        public Guid? TypeId { get; set; }
        public decimal? bimehKargar { get; set; }
        public decimal? bimehKarfarma { get; set; }
        public decimal? bimehBikari { get; set; }
        public int? TaxValue { get; set; }
        public string CreationDate { get; set; }
    }
    public class SalaryLegalRulingForIndividualListDto
    {
        public Guid Id { get; set; }
        public long? EmployeeId { get; set; }

        public string? FullName { get; set; }

        public string? JobTitle { get; set; }

        public string? Department { get; set; }

        public int? Base { get; set; }
        public DateTime? FromDate { get; set; }
        public bool ChangeFinancialParams { get; set; }
        public string? Description { get; set; }
        public string? Title { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? BaseSalary { get; set; }
        public int? JobId { get; set; }
        public Guid? CategoryId { get; set; }
        public string CategoryStr { get; set; }
        public Guid? TypeId { get; set; }
        public decimal? bimehKargar { get; set; }
        public decimal? bimehKarfarma { get; set; }
        public decimal? bimehBikari { get; set; }
        public int? TaxValue { get; set; }
        public string CreationDate { get; set; }
    }


    public class SalaryLegalRulingForPaySlipDto
    {
        public Guid Id { get; set; }
        public int? Base { get; set; }
        public string? FromDate { get; set; }
        public bool ChangeFinancialParams { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public int? BaseSalary { get; set; }
        public int? JobId { get; set; }

        public SalaryCostItemDto SalaryCostItem { get; set; }

        public SalaryLegalRulingTypeDto salaryLegalRulingType { get; set; }
        public UserTaxesDto userTaxes { get; set; }
        public UserInsuranceDto userInsurance { get; set; }
        public SalaryStaticParameterDto salaryStaticParameter { get; set; }
        public List<SalaryDynamicParameterForPaySlipDto> salaryDynamicParameter { get; set; }

    }

    public class GetPagedListSalaryLegalRulingVM
    {

    }
    public class CreateSalaryLegalRulingByOrganVM
    {
        public int OrgId { get; set; }
        public long UserId { get; set; }
        public int PositionId { get; set; }
        public string? FromDate { get; set; }
        public bool ChangeFinancialParams { get; set; }
        public string Description { get; set; }
        public string Title { get; set; }
        public int? JobId { get; set; }
        public Guid SalaryCostItemId { get; set; }
        public Guid RulingTypeId { get; set; }
        public Guid InsuranceBranchId { get; set; }
        public Guid TaxBranchId { get; set; }
        public List<CreateSalaryLegalRulingDetaileVM> RulingDetailes { get; set; }

    }
}
