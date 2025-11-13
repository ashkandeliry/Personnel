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
	public class DocumentLogService : Service<DocumentLog,DocumentLogInsertInputVM,BoolResult,DocumentLogUpdateInputVM,BoolResult,object,BoolResult,object,DocumentLogOuputDTO,DocumentLogListFilterVM,DocumentLogOuputDTO>,IDocumentLogService
	{
		private readonly IDocumentLogRepository _DocumentLogRepository;
		private readonly CorePagingSettings _pagingSettings;
		private readonly IMapper _mapper;
		public DocumentLogService(IDocumentLogRepository DocumentLogRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings , IMapper mapper) : base(DocumentLogRepository, mapper)
		{
			_DocumentLogRepository = DocumentLogRepository;
			_pagingSettings = pagingSettings.Value;
			_mapper = mapper;
		}

        public async Task CreateAsync(Document dto, CancellationToken cancellationToken)
        {
            DocumentLog obj = dto.Adapt<DocumentLog>();
            obj.RecordId = dto.Id;
            obj.Id = 0;
            await _DocumentLogRepository.AddAsync(obj, cancellationToken);
        }

    }
}

