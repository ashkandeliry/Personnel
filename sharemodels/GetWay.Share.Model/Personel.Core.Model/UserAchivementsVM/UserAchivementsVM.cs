using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRBoxLibrary.Helper.Models;

namespace GetWay.Share.Model.Personel.Core.Model
{

    public class CreateUserAchivementsVM
    {
        public long UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public Guid AttachmentId { get; set; }
    }

    public class UpdateUserAchivementsVM
    {
        public long UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public Guid AttachmentId { get; set; }
    }
    public class UserAchivementsListVM
    {
        public long userId { get; set; }
    }
    public class UserAchivementsDto
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public Guid? AttachmentId { get; set; }
    }
}
