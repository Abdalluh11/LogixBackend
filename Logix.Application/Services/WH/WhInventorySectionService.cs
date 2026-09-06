using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WH;
using Logix.Application.Localization;
using Logix.Application.Wrapper;
using Logix.Domain.WH;

namespace Logix.Application.Services.WH
{
    public class WhInventorySectionService : GenericQueryService<WhInventorySection, WhInventorySectionDto, WhInventorySectionsVw>, IWhInventorySectionService
    {
        #region Fields
        private readonly IWHRepositoryManager _wHRepositoryManager;
        private readonly IUnitOfWork _unitOfWork;

        #endregion


        #region Constructor
        public WhInventorySectionService(IWHRepositoryManager wHRepositoryManager,
                                         IUnitOfWork unitOfWork,
                                         IQueryRepository<WhInventorySection> queryRepository,
                                         IMapper mapper,
                                         ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            _wHRepositoryManager = wHRepositoryManager;
            _unitOfWork = unitOfWork;

        }

        #endregion


        #region Functions

        public async Task<IResult<WhInventorySectionDto>> Add(WhInventorySectionDto entity, CancellationToken cancellationToken = default)
        {
            try
            {

                var invSection = _mapper.Map<WhInventorySection>(entity);
                var newitem = await _wHRepositoryManager.WhInvSectionRepository.AddAndReturn(invSection);
                _ = await _wHRepositoryManager.UnitOfWork.CompleteAsync();
                var result = _mapper.Map<WhInventorySectionDto>(newitem);

                return await Result<WhInventorySectionDto>.SuccessAsync(
                    result, _localization.Get(WHResourcesKeys.INV_SEC_SUCCESS_ADD)
                    , 201
                    );
            }
            catch (Exception ex)
            {
                return await Result<WhInventorySectionDto>.FailAsync(
                    ex.Message,
                    500);
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await _wHRepositoryManager.WhInvSectionRepository.GetById(Id);
                if (entity == null)
                {
                    return await Result.FailAsync(
                     _localization.Get(WHResourcesKeys.INV_SEC_NOT_FOUND),
                        404);
                }

                _wHRepositoryManager.WhInvSectionRepository.Remove(entity);
                _ = await _unitOfWork.CompleteAsync();
                return Result.Success(
                   _localization.Get(WHResourcesKeys.INV_SEC_SUCCESS_DELETE),
                    200);
            }
            catch (Exception ex)
            {
                return Result.Fail(
                    ex.Message,
                    500);
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<WhInventorySectionEditDto>> Update(WhInventorySectionEditDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var model = await _wHRepositoryManager.WhInvSectionRepository.GetById((long)entity.Id!);

                _mapper.Map(entity, model);
                _wHRepositoryManager.WhInvSectionRepository.Update(model!);
                await _wHRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventorySectionEditDto>.SuccessAsync(
                                                            _mapper.Map<WhInventorySectionEditDto>(model),
                                                            _localization.Get(WHResourcesKeys.INV_SEC_SUCCESS_UPDATE), 200);
            }
            catch (Exception exp)
            {
                return await Result<WhInventorySectionEditDto>.FailAsync(
                exp.Message,
                500);
            }
        }

        #endregion
    }
}