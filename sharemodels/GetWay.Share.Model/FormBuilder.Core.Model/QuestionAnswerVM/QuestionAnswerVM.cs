namespace FormGenerator.Core.Model
{
    public class CreateQuestionAnswerVM
    {

        public Guid AnswerInstanceId { get; set; }

        public Guid QuestionId { get; set; }

        public string Answer { get; set; } = null!;

        public string? Comment { get; set; }
        public Guid? ChoiceId { get; set; }


    }
    public  class EditQuestionAnswerVM
    {

        public Guid AnswerInstanceId { get; set; }

        public Guid QuestionId { get; set; }

        public string Answer { get; set; } = null!;

        public string? Comment { get; set; }

        public Guid? ChoiceId { get; set; }


    }
    public class GetQuestionAnswerDto
    {
        public Guid Id { get; set; }

        public Guid AnswerInstanceId { get; set; }

        public Guid QuestionId { get; set; }

        public string Answer { get; set; } = null!;

        public DateTime CreatedOnDate { get; set; }

        public DateTime? LastModifiedOnDate { get; set; }

        public string? Comment { get; set; }

        public FormForQuestionAnswerDto Form { get; set; }


    }
    public class QuestionAnswerListInput
    {

        public Guid AnswerInstanceId { get; set; }
    }
}
