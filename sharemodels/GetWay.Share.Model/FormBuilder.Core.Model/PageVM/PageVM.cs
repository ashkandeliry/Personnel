using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormGenerator.Core.Model
{
    public class CreatePageVM
    {

        public Guid FormId { get; set; }
        public int CreatedByUserId { get; set; }
        public string Name { get; set; } = null!;
        public string? TopDescription { get; set; }
        public string? BottomDescription { get; set; }
        public List<CreateQuestionPageVM> CreateQuestionPageVMs { get; set; }

    }
    public class CreateQuestionPageVM
    {


        public Guid PageId { get; set; }

        public Guid? ChoiceSetId { get; set; }

        public string Name { get; set; } = null!;

        public string PreDefiendText { get; set; } = null!;

        public string? Description { get; set; }

        public bool? IsRepeatable { get; set; }

        public bool? IsMandatory { get; set; }

        public bool? IsParentChild { get; set; }

        public bool? HasComment { get; set; }

        public int? QuestionOrder { get; set; }

        public Guid? ElementId { get; set; }

    }
    public class EditPageVM
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? TopDescription { get; set; }

        public string? BottomDescription { get; set; }

    }
   public class PageDto
    {
        public Guid Id { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string Name { get; set; } = null!;

        public string? TopDescription { get; set; }

        public string? BottomDescription { get; set; }

    }
    public class PageForQuestionDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? TopDescription { get; set; }

        public string? BottomDescription { get; set; }

    }
    public class PageForQuestionAnswerDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? TopDescription { get; set; }

        public string? BottomDescription { get; set; }

    }

    public class PageInput
    {
        public Guid FormId { get; set; }

    }
}
