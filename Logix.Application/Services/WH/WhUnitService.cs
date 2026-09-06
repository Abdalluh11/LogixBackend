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

    public class WhUnitService : GenericQueryService<WhUnit, WhUnitDto>, IWhUnitService
    {
        #region Fields
        private readonly IWHRepositoryManager _wHRepositoryManager;
        private readonly IUnitOfWork _unitOfWork;
        //private readonly ISessionHelper _sessionHelper;
        #endregion


        #region Constructor
        public WhUnitService(
                    IWHRepositoryManager wHRepositoryManager,
                    IUnitOfWork unitOfWork,
                    IMapper mapper,
                    IQueryRepository<WhUnit> queryRepository,
                    ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            _wHRepositoryManager = wHRepositoryManager;
            _unitOfWork = unitOfWork;
            //_mapper = mapper;
            //_sessionHelper = session;
        }

        #endregion





        public async Task<IResult<WhUnitDto>> Add(
              WhUnitDto entity,
              CancellationToken cancellationToken = default)
        {
            try
            {

                WhUnit unit = _mapper.Map<WhUnit>(entity);
                WhUnit newitem = await _wHRepositoryManager.WhUnitRepository.AddAndReturn(unit);
                _ = await _wHRepositoryManager.UnitOfWork.CompleteAsync();
                WhUnitDto result = _mapper.Map<WhUnitDto>(newitem);

                return await Result<WhUnitDto>.SuccessAsync(
                    result, _localization.Get(WHResourcesKeys.UNIT_SUCCESS_ADD)
                    , 201
                    );
            }
            catch (Exception ex)
            {
                return await Result<WhUnitDto>.FailAsync(
                    ex.Message,
                    500);
            }
        }


        public async Task<IResult> Remove(
            long Id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                WhUnit? entity = await _wHRepositoryManager.WhUnitRepository.GetById(Id);
                if (entity == null)
                {
                    return await Result.FailAsync(
                     _localization.Get(WHResourcesKeys.UNIT_NOT_FOUND),
                        404);
                }

                _wHRepositoryManager.WhUnitRepository.Remove(entity);
                _ = await _unitOfWork.CompleteAsync();
                return Result.Success(
                   _localization.Get(WHResourcesKeys.UNIT_SUCCESS_DELETE),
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
                WhUnit? model = await _wHRepositoryManager.WhUnitRepository.GetById((long)entity.UnitId!);

               _mapper.Map(entity, model);
                _wHRepositoryManager.WhUnitRepository.Update(model!);
               await _wHRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventorySectionEditDto>.SuccessAsync(
                                                            _mapper.Map<WhInventorySectionEditDto>(model),
                                                            _localization.Get(WHResourcesKeys.UNIT_SUCCESS_UPDATE),200);
            }
            catch (Exception exp)
            {
                return await Result<WhInventorySectionEditDto>.FailAsync(
                exp.Message,
                500);
            }
        }
    }
}


