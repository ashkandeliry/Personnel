using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Messaging.Core.Model
{
    public class AttachmentInputDTO
    {
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string FileExtention { get; set; }
        public byte[] FileData { get; set; }
    }
    
    //public class AttachmentOutputDTO
    //{
    //    public Guid Id { get; set; }
    //    public string FileName { get; set; }
    //    public long FileSize { get; set; }
    //    public string FileExtention { get; set; }
    //    public string FileData { get; set; }
    //    public DateTime CreationDate { get; set; }
    //}

    public class AttachmentVM
    {
        public Guid Id { get; set; }
        public string Extention { get; set; }
        public byte[] Data { get; set; }
        public bool Removed  { get; set; }
        public bool IsProfile { get; set; }
    }
}
