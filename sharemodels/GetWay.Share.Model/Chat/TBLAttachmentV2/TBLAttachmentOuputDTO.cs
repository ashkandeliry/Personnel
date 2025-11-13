using System;
using System.Collections.Generic;

namespace Massaging.Core.Model;

public class TBLAttachmentOuputDTO
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = null!;

    public long FileSize { get; set; }

    public string FileExtention { get; set; } = null!;

    public DateTime CreationDate { get; set; }

    public List<AttachmentOutputDTO> FileData { get; set; }

    public Guid FileId { get; set; }
}
