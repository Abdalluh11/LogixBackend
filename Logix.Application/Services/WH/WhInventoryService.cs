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
    public class WhInventoryService : GenericQueryService<WhInventory, WhInventoryDto, WhInventoriesVw>, IWhInventoryService
    {

        private readonly IWHRepositoryManager _wHRepositoryManager;
        private readonly ISessionHelper session;

        public WhInventoryService(IQueryRepository<WhInventory> queryRepository,
                                    IWHRepositoryManager wHRepositoryManager,
                                    IMapper mapper,
                                    ISessionHelper session,
                                    ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            _wHRepositoryManager = wHRepositoryManager;
            _mapper = mapper;
            this.session = session;

        }
        public async Task<IResult<WhInventoryDto>> Add(WhInventoryDto entity, CancellationToken cancellationToken = default)
        {
            try
            {

                var inventory = _mapper.Map<WhInventory>(entity);
                var newitem = await _wHRepositoryManager.WhInventoryRepository.AddAndReturn(inventory);
                await _wHRepositoryManager.UnitOfWork.CompleteAsync();
                var result = _mapper.Map<WhInventoryDto>(newitem);

                return await Result<WhInventoryDto>.SuccessAsync(
                    result, _localization.Get(WHResourcesKeys.INVENTORY_SUCCESS_ADD)
					, 201
                    );
            }
            catch (Exception ex)
            {
                return await Result<WhInventoryDto>.FailAsync(
                    ex.Message,
                    500);
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var entity = await _wHRepositoryManager.WhInventoryRepository.GetById(Id);
                if (entity == null)
                {
                    return await Result.FailAsync(
                     _localization.Get(WHResourcesKeys.INVENTORY_NOT_FOUND),
                        404);
                }
                _wHRepositoryManager.WhInventoryRepository.Remove(entity);
                await _wHRepositoryManager.UnitOfWork.CompleteAsync();
                return await Result.SuccessAsync(
                   _localization.Get(WHResourcesKeys.INVENTORY_SUCCESS_DELETE),
                    200);
            }
            catch (Exception ex)
            {
                return await Result.FailAsync(
                    ex.Message,
                    500);
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<WhInventoryEditDto>> Update(WhInventoryEditDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var model = await _wHRepositoryManager.WhInventoryRepository.GetById((long)entity.Id!);

                _mapper.Map(entity, model);
                _wHRepositoryManager.WhInventoryRepository.Update(model!);
                await _wHRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventoryEditDto>.SuccessAsync(
                                                            _mapper.Map<WhInventoryEditDto>(model),
															_localization.Get(WHResourcesKeys.INVENTORY_SUCCESS_UPDATE), 200);
            }
            catch (Exception exp)
            {
                return await Result<WhInventoryEditDto>.FailAsync(
                exp.Message,
                500);
            }


        }
    }
}

