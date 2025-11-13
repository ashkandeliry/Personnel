using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGenerator.Core.Model
{
    public class CreateFactorResultVM
    {
        public Guid FactorId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid ChoiseId { get; set; }
        public string Value { get; set; }
    }
    public class UpdateFactorResultVM
    {
        public Guid FactorId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid ChoiseId { get; set; }
        public string Value { get; set; }
    }
    public class GetFactorResultVMDto
    {
        public Guid Id { get; set; }
        public Guid FactorId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid ChoiseId { get; set; }
        public string Value { get; set; }
    }

    public class GetFactorResultVMListVM
    {

    }

}
