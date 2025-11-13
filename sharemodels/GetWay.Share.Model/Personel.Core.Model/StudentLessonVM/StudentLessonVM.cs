using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetWay.Share.Model.Personel.Core.Model
{
    public class CreateInputStudentLessonVM
    {
        public int UserId { get; set; }
        public int LessonId { get; set; }

    }

    public class UpdateInputStudentLessonVM
    {
        public int UserId { get; set; }
        public int LessonId { get; set; }
        public int Id { get; set; }

    }
    //output
    public class GetStudentLessonVM
    {
        public int UserId { get; set; }
        public int LessonId { get; set; }
        public int Id { get; set; }

    }
    //input list
    public class ListInputStudentLessonVM
    {
        public int? PageSize { get; set; }
        public int? PageIndex { get; set; }

    }
}
