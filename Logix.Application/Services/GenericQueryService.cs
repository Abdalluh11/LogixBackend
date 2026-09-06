using System.Linq.Expressions;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Localization;
using Logix.Application.Wrapper;

namespace Logix.Application.Services
{
    public class GenericQueryService<TModel, TDto> : IGenericQueryService<TDto> where TModel : class where TDto : class
    {
        protected readonly ILocalizationService _localization;
        protected IQueryRepository<TModel> queryRepository;
        protected IMapper _mapper;

        public GenericQueryService(IQueryRepository<TModel> queryRepository, IMapper mapper, ILocalizationService localization)
        {
            this.queryRepository = queryRepository;
            _mapper = mapper;
            _localization = localization;
        }


        public async Task<IResult<IEnumerable<TDto>>> GetAll(CancellationToken cancellationToken = default)
        {
            try
            {
                IEnumerable<TModel> items = await queryRepository.GetAll();


                if (items == null)
                {
                    return await Result<IEnumerable<TDto>>.FailAsync(
                    _localization.Get(CommonResourcesKeys.NO_DATA_FOUND));
                }

                IEnumerable<TDto> itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap,
                    _localization.Get(CommonResourcesKeys.RECORDS_RETRIEVED));

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                Expression<Func<TModel, bool>> mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                IEnumerable<TModel> items = await queryRepository.GetAll(mapExpr);
                if (items == null)
                {
                    return await Result<IEnumerable<TDto>>.FailAsync(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND));
                }

                IEnumerable<TDto> itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap,
                    _localization.Get(CommonResourcesKeys.RECORDS_RETRIEVED));

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<TDto>>> GetAll(Expression<Func<TDto, bool>> expression, int skip, int take, CancellationToken cancellationToken = default)
        {
            try
            {
                Expression<Func<TModel, bool>> mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                IEnumerable<TModel> items = await queryRepository.GetAll(mapExpr, skip, take);
                if (items == null)
                {
                    return await Result<IEnumerable<TDto>>.FailAsync(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND));
                }

                IEnumerable<TDto> itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TDto>>.SuccessAsync(itemMap,
                    _localization.Get(CommonResourcesKeys.RECORDS_RETRIEVED));

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TDto>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<TDto, R>> selector, CancellationToken cancellationToken = default)
        {
            try
            {
                Expression<Func<TModel, R>> mapExpr = _mapper.Map<Expression<Func<TModel, R>>>(selector);
                IEnumerable<R> items = await queryRepository.GetAll(mapExpr);
                return items == null
                    ? await Result<IEnumerable<R>>.FailAsync(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND))
                    : await Result<IEnumerable<R>>.SuccessAsync(items,
                    _localization.Get(CommonResourcesKeys.RECORDS_RETRIEVED));
            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<R>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<IEnumerable<R>>> GetAll<R>(Expression<Func<TDto, R>> selector, Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                Expression<Func<TModel, R>> mapSelectExpr = _mapper.Map<Expression<Func<TModel, R>>>(selector);
                Expression<Func<TModel, bool>> mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                IEnumerable<R> items = await queryRepository.GetAll(mapSelectExpr, mapExpr);
                return items == null
                    ? await Result<IEnumerable<R>>.FailAsync(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND))
                    : await Result<IEnumerable<R>>.SuccessAsync(items,
                    _localization.Get(CommonResourcesKeys.RECORDS_RETRIEVED));
            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<R>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }
        public async Task<IResult<TDto>> GetOne(Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                Expression<Func<TModel, bool>> mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                TModel? item = await queryRepository.GetOne(mapExpr);
                if (item == null)
                {
                    return Result<TDto>.Fail(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND));
                }

                TDto newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, _localization.Get(CommonResourcesKeys.SUCCCESS));

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<R>> GetOne<R>(Expression<Func<TDto, R>> selector, Expression<Func<TDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                Expression<Func<TModel, R>> mapSelectExpr = _mapper.Map<Expression<Func<TModel, R>>>(selector);
                Expression<Func<TModel, bool>> mapExpr = _mapper.Map<Expression<Func<TModel, bool>>>(expression);
                R? item = await queryRepository.GetOne(mapSelectExpr, mapExpr);
                return item == null
                    ? Result<R>.Fail(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND))
                    : await Result<R>.SuccessAsync(item, _localization.Get(CommonResourcesKeys.SUCCCESS));
            }
            catch (Exception ex)
            {
                return Result<R>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


        public async Task<IResult<TDto>> GetById(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                TModel? item = await queryRepository.GetById(Id);
                if (item == null)
                {
                    return Result<TDto>.Fail(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND_WITH_ID, Id));
                }

                TDto newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, _localization.Get(CommonResourcesKeys.SUCCCESS));

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<TEditDto>> GetForUpdate<TEditDto>(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                TModel? item = await queryRepository.GetById(Id);
                if (item == null)
                {
                    return Result<TEditDto>.Fail(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND_WITH_ID, Id));
                }

                TEditDto? newEntity = _mapper.Map<TEditDto>(item);
                return await Result<TEditDto>.SuccessAsync(newEntity, _localization.Get(CommonResourcesKeys.SUCCCESS));

            }
            catch (Exception ex)
            {
                return Result<TEditDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }
        public async Task<IResult<TEditDto>> GetForUpdate<TEditDto>(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                TModel? item = await queryRepository.GetById(Id);
                if (item == null)
                {
                    return Result<TEditDto>.Fail(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND_WITH_ID, Id));
                }

                TEditDto? newEntity = _mapper.Map<TEditDto>(item);
                return await Result<TEditDto>.SuccessAsync(newEntity, _localization.Get(CommonResourcesKeys.SUCCCESS));

            }
            catch (Exception ex)
            {
                return Result<TEditDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


        public async Task<IResult<TDto>> GetById(int Id, CancellationToken cancellationToken = default)
        {
            try
            {
                TModel? item = await queryRepository.GetById(Id);
                if (item == null)
                {
                    return Result<TDto>.Fail(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND_WITH_ID, Id));
                }

                TDto newEntity = _mapper.Map<TDto>(item);
                return await Result<TDto>.SuccessAsync(newEntity, _localization.Get(CommonResourcesKeys.SUCCCESS));

            }
            catch (Exception ex)
            {
                return Result<TDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }


    }

    public class GenericQueryService<TModel, TDto, TView> : GenericQueryService<TModel, TDto>, IGenericQueryService<TDto, TView> where TModel : class where TDto : class where TView : class
    {
        //private IQueryRepository<TModel> queryRepository;
        //private IMapper _mapper;

        public GenericQueryService(IQueryRepository<TModel> queryRepository, IMapper mapper, ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            //this.queryRepository = queryRepository;
            //_mapper = mapper;
        }



        public async Task<IResult<IEnumerable<TView>>> GetAllVW(CancellationToken cancellationToken = default)
        {
            try
            {
                IEnumerable<TView> items = await queryRepository.GetAllFrom<TView>();


                if (items == null)
                {
                    return await Result<IEnumerable<TView>>.FailAsync(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND));
                }
                // var itemMap = _mapper.Map<IEnumerable<TDto>>(items);

                return await Result<IEnumerable<TView>>.SuccessAsync(items, _localization.Get(CommonResourcesKeys.RECORDS_RETRIEVED));

            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TView>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<IEnumerable<TView>>> GetAllVW(Expression<Func<TView, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                IEnumerable<TView> items = await queryRepository.GetAllFrom<TView>(expression);
                return items == null
                    ? await Result<IEnumerable<TView>>.FailAsync(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND))
                    : await Result<IEnumerable<TView>>.SuccessAsync(items, _localization.Get(CommonResourcesKeys.RECORDS_RETRIEVED));
            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<TView>>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<TView>> GetOneVW(Expression<Func<TView, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                TView? item = await queryRepository.GetOneFrom<TView>(expression);
                return item == null
                    ? Result<TView>.Fail(_localization.Get(CommonResourcesKeys.NO_DATA_FOUND))
                    : await Result<TView>.SuccessAsync(item, _localization.Get(CommonResourcesKeys.SUCCCESS));
            }
            catch (Exception ex)
            {
                return Result<TView>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

    }
}
