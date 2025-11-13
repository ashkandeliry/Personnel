using GetWay.Share.Model.Enums;

namespace FormGenerator.Core.Model
{
    public class CreateAnswerInstanceVM
    {

        public Guid FormId { get; set; }

        public string? FinalReslt { get; set; }

        public int? State { get; set; }

        public decimal? TotalFormulaResalt { get; set; }

    }
    public class EditAnswerInstanceVM
    {
        public Guid FormId { get; set; }

        public string? FinalReslt { get; set; }

        public int? State { get; set; }

        public decimal? TotalFormulaResalt { get; set; }

    }
    public class GetAnswerInstanceVM
    {
        public Guid FormId { get; set; }
        public int OrgnizationId { get; set; }
    }
    public class AnswerInstanceDto
    {
        public Guid Id { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string? FinalReslt { get; set; }

        public int? State { get; set; }

        public decimal? TotalFormulaResalt { get; set; }

    }


    public class SaveUserAnswerVM
    {

        public Guid FormId { get; set; }

        public List<AnswerVm> AnswersOfQuestions { get; set; }
        public string AnswersOfQuestionsJsonStr { get; set; }

    }
    public class SaveUserAnswerVMV1
    {
        public Guid FormId { get; set; }

        public List<AnswerVm> AnswersOfQuestions { get; set; }

    }

    public class UpdateUserAnswerVM
    {
        public List<AnswerVm> AnswersOfQuestions { get; set; }
        public string AnswersOfQuestionsJsonStr { get; set; }
    }

    public class UpdateAnswerVm
    {
        public Guid QAnswerId { get; set; }
        public Guid QuestionId { get; set; }

        public string Answer { get; set; } = null!;

        public string? Comment { get; set; }

        public Guid? ChoiceId { get; set; }

    }
    
    public class AnswerVm
    {
        public Guid QuestionId { get; set; }

        public string? Answer { get; set; }

        public string? Comment { get; set; }

        public Guid? ChoiceId { get; set; }

    }


    public class ClaculateAnserInstanceVM
    {
        public Guid FormId { get; set; }
    }

    public class FormResultByTokenDTO
    {
        public FormDTOQuestionAnswersResult FormDetailes { get; set; }
        public AnswerInstanceResultDTO Result { get; set; }

        public QuestionAnswersResultFactorDTO Factor { get; set; }
    }
    public class FormDTOQuestionAnswersResult
    {
        public Guid Id { get; set; }

        public DateTime CreatedOnDate { get; set; }
        public string FormName { get; set; } = null!;

        public string? FormDescription { get; set; }

        public DateTime? FormDateBegin { get; set; }

        public DateTime? FormDateEnd { get; set; }

        public int? FormMaxAnswerNumber { get; set; }

        public bool? FormIsSingleAnswer { get; set; }

        public bool? FormTraceCodeEnabled { get; set; }
        public bool? FormIsEditable { get; set; }

        public FormTypes FormType { get; set; }

        public int? QuestionTime { get; set; }
    }

    public class AnswerInstanceResultDTO
    {
        public Guid Id { get; set; }

        public Guid FormId { get; set; }

        public DateTime CreatedOnDate { get; set; }

        public int CreatedByUserId { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public int? LastModifiedByUserId { get; set; }

        public string? FinalReslt { get; set; }
    }

    public class QuestionAnswersResultFactorDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;

        public string FriendlyName { get; set; } = null!;

        public int? Type { get; set; }

        public string GeneralComment { get; set; } = null!;

    }


}
