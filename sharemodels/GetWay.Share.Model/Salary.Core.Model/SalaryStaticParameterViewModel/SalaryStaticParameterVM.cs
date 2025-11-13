using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper.Enum;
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
    public class CreateSalaryStaticParameterVM
    {
        public string Name { get; set; }
        public OperandType OperandType { get; set; }
        public string? Description { get; set; }
        public CreateSalaryStaticParameterValueVM Value { get; set; }
    }
    
    public class CreateSalaryStaticParameterValueVM
    {
        public decimal Value { get; set; }
        public string Year { get; set; }
        public StaticParamValuePer per { get; set; }
        public decimal MaxValuePer { get; set; }

    }

    public class UpdateSalaryStaticParameterVM
    {
        public string Name { get; set; }
        public OperandType operandType { get; set; }
        public string? Description { get; set; }
        public List<UpdateSalaryStaticParameterValueVM> Values { get; set; }
    } 
    public class UpdateSalaryStaticParameterValueVM
    {
        public Guid Id { get; set; }
        public decimal Value { get; set; }
        public string Year { get; set; }
        public StaticParamValuePer per { get; set; }
        public decimal MaxValuePer { get; set; }
    } 

    public class GetPagedListSalaryStaticParameterVM
    {
        public string? Year { get; set; }

    } 
    public class SalaryStaticParameterDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public OperandType operandType { get; set; }
        public string? Description { get; set; }
        public int OrgId { get; set; }
        public List<SalaryStaticParameterValueDto> Values { get; set; }
    }
    public class SalaryStaticParameterValueDto
    {
        public Guid Id { get; set; }
        public decimal Value { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime MiladiFromDate { get; set; }
        public StaticParamValuePer per { get; set; }
        public decimal? MaxValuePer { get; set; }
        public Guid StaticParamId { get; set; }
    }
    
}

public static class SalaryStaticParameterFilteringkeys
{
    public static Guid BaseSalaryId { get; set; } = Guid.Parse("D73D0C59-ED8E-4837-8EE2-BB51BE06AC5B");
    public static Guid ThanWathStaticParamId { get; set; } = Guid.Parse("d279f260-981a-48fb-80a0-992ba63e06cf");
    public static string ChildRightId { get; set; } = "a13c574b-3823-47b4-8385-82ace98d176f";
    
}
