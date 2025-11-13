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
    public class CreateSalaryDynamicParameterVM
    {
        public string Name { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public OperandType operandType { get; set; }

    }
    public class UpdateSalaryDynamicParameterVM
    {
        public string Name { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public OperandType operandType { get; set; }
    } 
    public class GetPagedListSalaryDynamicParameterVM
    {
    } 
    public class SalaryDynamicParameterDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public OperandType operandType { get; set; }
    }

    public class SalaryDynamicParameterForPaySlipDto
    {

        public string Name { get; set; }
        public string Description { get; set; }
        public OperandType operandType { get; set; }
        public int? Value { get; set; }
    }
}
