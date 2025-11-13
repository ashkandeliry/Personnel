using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salary.Core.Model
{
    public class Enums
    {

        public enum BranchType : byte
        {
            Tax = 1,
            Insurance = 2
        }
        public enum Operands : byte
        {
            multiplied = 1,
            addition = 2,
            divide = 3,
            percent = 4,
            minus = 5
        }
        public enum Status : byte
        {
            Waiting = 1,
            Processed = 2
        }
        
        public enum DefaultValue : byte
        {
            IsDefault = 1,
            NoDefault = 2
        }
        
        public enum OperandType : byte
        {
            Increase = 1,
            Descrease = 2
        }

        public enum ThanwatCulculationType : byte
        {
            PerMonth = 1,
            PerYear = 2
        }
        public enum ThanwatStatus : byte
        {
            Paied = 1,
            Confirmed = 2,
            Rejected = 3,
            Wating = 4
        }
        public enum LegalRewardStatus : byte
        {
            Paied = 1,
            Confirmed = 2,
            Rejected = 3,
            Wating = 4
        }
        public enum ActiveFor : byte
        {
            Insurance = 1,
            Tax = 2,
            //عیدی
            Eydi = 3,
            //سنوات
            Thanwat = 4,
            TotalSalary = 5,
        }
        
        public enum StaticParamValuePer : byte
        {
            Price = 1,
            Count = 2
        }
        public enum ActiveParameterDepartment : byte
        {
            Organization = 1,
            Position,
            UserId
        }
        public enum ParameterType : byte
        {
            Dynamic = 1,
            Static = 2,
            Attendance = 3
        }

    }
}
