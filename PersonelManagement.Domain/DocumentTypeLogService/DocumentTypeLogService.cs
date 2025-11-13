using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Microsoft.Extensions.Options;
using HRBoxLibrary.Helper.Extensions;
using Service.Domain;
using MapsterMapper;
using PersonelManagement.Core.Service;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using Mapster;

namespace PersonelManagement.Domain
{
	public class DocumentTypeLogService : Service<DocumentTypeLog,DocumentTypeLogInsertInputVM,BoolResult,DocumentTypeLogUpdateInputVM,BoolResult,object,BoolResult,object,DocumentTypeLogOuputDTO,DocumentTypeLogListFilterVM,DocumentTypeLogOuputDTO>,IDocumentTypeLogService
	{
		private readonly IDocumentTypeLogRepository _DocumentTypeLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public DocumentTypeLogService(IDocumentTypeLogRepository DocumentTypeLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(DocumentTypeLogRepository, mapper)
		{
			_DocumentTypeLogRepository = DocumentTypeLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(DocumentType dto, CancellationToken cancellationToken)
        {
            DocumentTypeLog obj = dto.Adapt<DocumentTypeLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _DocumentTypeLogRepository.AddAsync(obj, cancellationToken);
        }
    }
}

