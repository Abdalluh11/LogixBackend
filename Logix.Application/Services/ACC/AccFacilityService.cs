using AutoMapper;
using Logix.Domain.ACC;
using Logix.Application.Common;
using Logix.Application.DTOs.ACC;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.ACC;
using Logix.Application.Wrapper;
using System.Linq.Expressions;

namespace Logix.Application.Services.ACC
{
    public class AccFacilityService : GenericQueryService<AccFacility, AccFacilityDto, AccFacilitiesVw>, IAccFacilityService
    {
        private readonly IAccRepositoryManager _accRepositoryManager;
       
        private readonly ISessionHelper session;

        public AccFacilityService(IQueryRepository<AccFacility> queryRepository,
            IMapper mapper,
            IAccRepositoryManager accRepositoryManager,
            ISessionHelper session,
            ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this._accRepositoryManager = accRepositoryManager;
            this.session = session;
        }

        public async Task<IResult<AccFacilityDto>> Add(AccFacilityDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccFacilityDto>.FailAsync($"{_localization.Get("Messages", "AddNullEntity")}");

            try
            {
                var newEntity = await _accRepositoryManager.AccFacilityRepository.AddAndReturn(_mapper.Map<AccFacility>(entity));

                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<AccFacilityDto>(newEntity);

                return await Result<AccFacilityDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<AccFacilityDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult<AccFacilityEditDto>> Update(AccFacilityEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccFacilityEditDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");
            try
            {
                var item = await _accRepositoryManager.AccFacilityRepository.GetById(entity.FacilityId);

                if (item == null) return await Result<AccFacilityEditDto>.FailAsync($"--- there is no Data with this id: {entity.FacilityId}---");
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = (int?)session.UserId;

                _mapper.Map(entity, item);

                _accRepositoryManager.AccFacilityRepository.Update(item);

                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFacilityEditDto>.SuccessAsync(_mapper.Map<AccFacilityEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<AccFacilityEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }


        //More function
        public async Task<IResult> UpdateStamp(long facilityId, string newStampUrl, CancellationToken cancellationToken = default)
        {
            var item = await _accRepositoryManager.AccFacilityRepository.GetOne(f => f.FacilityId == facilityId);
            if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {facilityId}---");
            try
            {
                item.Stamp = newStampUrl;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;

                _accRepositoryManager.AccFacilityRepository.Update(item);
                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result.SuccessAsync("record Update");
            }
            catch (Exception exp)
            {
                return await Result.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<AccFacilityEditProfileDto>> GetForUpdateProfile(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _accRepositoryManager.AccFacilityRepository.GetById(Id);
                if (item == null) return Result<AccFacilityEditProfileDto>.Fail($"--- there is no Data with this id: {Id}---");
                var newEntity = _mapper.Map<AccFacilityEditProfileDto>(item);
                return await Result<AccFacilityEditProfileDto>.SuccessAsync(newEntity, "");
            }
            catch (Exception ex)
            {
                return Result<AccFacilityEditProfileDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
            }
        }

        public async Task<IResult> UpdateLogo(long ID, string value, long TypeID, CancellationToken cancellationToken = default)
        {
            var item = await _accRepositoryManager.AccFacilityRepository.GetById(ID);
            if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {ID}---");
            try
            {
                if (TypeID == 1)
                {
                    item.FacilityLogo = value;
                }
                else if (TypeID == 2)
                {
                    item.LogoPrint = value;
                }
                else if (TypeID == 3)
                {
                    item.ImgFooter = value;
                }

                _accRepositoryManager.AccFacilityRepository.Update(item);
                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<AccFacilityDto>.SuccessAsync(_mapper.Map<AccFacilityDto>(item), " record Update");
            }
            catch (Exception exp)
            {
                return await Result<AccFacilityDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<AccFacilityEditProfileDto>> UpdateProfile(AccFacilityEditProfileDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccFacilityEditProfileDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _accRepositoryManager.AccFacilityRepository.GetById(entity.FacilityId);

            if (item == null) return await Result<AccFacilityEditProfileDto>.FailAsync($"--- there is no Data with this id: {entity.FacilityId}---");
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = (int?)session.UserId;

            _mapper.Map(entity, item);

            _accRepositoryManager.AccFacilityRepository.Update(item);

            try
            {
                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFacilityEditProfileDto>.SuccessAsync(_mapper.Map<AccFacilityEditProfileDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<AccFacilityEditProfileDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<AccFacilityProfileDto>> UpdateProfileEdit(AccFacilityProfileDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<AccFacilityProfileDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");
            try
            {
                var item = await _accRepositoryManager.AccFacilityRepository.GetById(entity.FacilityId);

                if (item == null) return await Result<AccFacilityProfileDto>.FailAsync($"--- there is no Data with this id: {entity.FacilityId}---");
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = (int?)session.UserId;

                _mapper.Map(entity, item);

                _accRepositoryManager.AccFacilityRepository.Update(item);


                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFacilityProfileDto>.SuccessAsync(_mapper.Map<AccFacilityProfileDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<AccFacilityProfileDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> UpdateValue(long ID, long value, long TypeID, CancellationToken cancellationToken = default)
        {
            var item = await _accRepositoryManager.AccFacilityRepository.GetById(ID);
            if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {ID}---");
            if (TypeID == 1)
            {
                item.AccountCash = value;

            }
            else if (TypeID == 2)
            {
                item.AccountChequ = value;

            }
            else if (TypeID == 3)
            {
                item.AccountSupplier = value;

            }
            else if (TypeID == 4)
            {
                item.AccountChequUnderCollection = value;

            }
            else if (TypeID == 5)
            {
                item.AccountCashSales = value;

            }
            else if (TypeID == 6)
            {
                item.AccountSalesProfits = value;

            }
            else if (TypeID == 7)
            {
                item.AccountSales = value;

            }
            else if (TypeID == 8)
            {
                item.AccountMerchandiseInventory = value;

            }
            else if (TypeID == 9)
            {
                item.AccountCostGoodsSold = value;

            }
            else if (TypeID == 10)
            {
                item.AccountCashSales = value;

            }
            else if (TypeID == 11)
            {
                item.AccountReceivablesSales = value;

            }
            else if (TypeID == 12)
            {
                item.AccountInventoryTransit = value;

            }
            else if (TypeID == 13)
            {
                item.AccountBranches = value;

            }
            else if (TypeID == 14)
            {
                item.GroupIncame = value;

            }
            else if (TypeID == 15)
            {
                item.GroupExpenses = value;

            }
            else if (TypeID == 16)
            {
                item.GroupAssets = value;

            }
            else if (TypeID == 17)
            {
                item.GroupLiabilities = value;

            }

            else if (TypeID == 18)
            {
                item.GroupCopyrights = value;

            }
            else if (TypeID == 19)
            {
                item.AccountContractors = value;

            }
            else if (TypeID == 20)
            {
                item.CcIdProjects = value;

            }
            else if (TypeID == 21)
            {
                item.LnkInoviceInventory = (int)value;

            }
            else if (TypeID == 22)
            {
                item.LnkBillInventroy = (int)value;

            }
            else if (TypeID == 23)
            {
                item.DiscountAccountId = value;

            }
            else if (TypeID == 24)
            {
                item.DiscountCreditAccountId = value;

            }
            else if (TypeID == 25)
            {
                item.Posting = (int)value;

            }
            else if (TypeID == 26)
            {
                item.SalesAccountType = (int)value;

            }
            else if (TypeID == 27)
            {
                item.ProfitAndLossAccountId = (int)value;

            }
            else if (TypeID == 28)
            {
                item.PurchaseAccountId = (int)value;

            }
            else if (TypeID == 29)
            {
                item.AccountMembers = value;

            }
            else if (TypeID == 30)
            {
                item.IdentitiType = (int)value;

            }
            _accRepositoryManager.AccFacilityRepository.Update(item);
            try
            {
                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFacilityDto>.SuccessAsync(_mapper.Map<AccFacilityDto>(item), " record Update");
            }
            catch (Exception exp)
            {
                return await Result<AccFacilityDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> UpdateValueVAT(long ID, long value, long value2, CancellationToken cancellationToken = default)
        {
            var item = await _accRepositoryManager.AccFacilityRepository.GetById(ID);
            if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {ID}---");
            item.SalesVatAccountId = value;
            item.PurchasesVatAccountId = value2;

            _accRepositoryManager.AccFacilityRepository.Update(item);
            try
            {
                await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<AccFacilityDto>.SuccessAsync(_mapper.Map<AccFacilityDto>(item), " record Update");
            }
            catch (Exception exp)
            {
                return await Result<AccFacilityDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<R>> Find<R>(Expression<Func<AccFacilityDto, R>> selector, Expression<Func<AccFacilityDto, bool>> expression, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<AccFacility, bool>>>(expression);
                var mapExpr2 = _mapper.Map<Expression<Func<AccFacility, R>>>(selector);
                var items = await _accRepositoryManager.AccFacilityRepository.GetAll(mapExpr2, mapExpr);
                // var itemMap = _mapper.Map<IEnumerable<AccFacilityDto>>(items);

                return await Result<R>.SuccessAsync(items.FirstOrDefault());
            }
            catch (Exception exp)
            {
                return await Result<R>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
            }
        }
    }

    //public class AccFacilityService : IAccFacilityService
    //{
    //    private readonly IAccRepositoryManager _accRepositoryManager;
    //    private readonly IMapper _mapper;
    //    private readonly ISessionHelper session;
    //    private readonly ILocalizationService localization;

    //    public AccFacilityService(IAccRepositoryManager accRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization)
    //    {
    //        this._accRepositoryManager = accRepositoryManager;
    //        this._mapper = mapper;
    //        this.session = session;
    //        this.localization = localization;
    //    }

    //    public async Task<IResult<AccFacilityEditProfileDto>> GetForUpdateProfile(long Id, CancellationToken cancellationToken = default)
    //    {
    //        try
    //        {
    //            var item = await _accRepositoryManager.AccFacilityRepository.GetById(Id);
    //            if (item == null) return Result<AccFacilityEditProfileDto>.Fail($"--- there is no Data with this id: {Id}---");
    //            var newEntity = _mapper.Map<AccFacilityEditProfileDto>(item);
    //            return await Result<AccFacilityEditProfileDto>.SuccessAsync(newEntity, "");

    //        }
    //        catch (Exception ex)
    //        {
    //            return Result<AccFacilityEditProfileDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
    //        }
    //    }
    //    public async Task<IResult<AccFacilityEditProfileDto>> UpdateProfile(AccFacilityEditProfileDto entity, CancellationToken cancellationToken = default)
    //    {
    //        if (entity == null) return await Result<AccFacilityEditProfileDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

    //        var item = await _accRepositoryManager.AccFacilityRepository.GetById(entity.FacilityId);

    //        if (item == null) return await Result<AccFacilityEditProfileDto>.FailAsync($"--- there is no Data with this id: {entity.FacilityId}---");
    //        item.ModifiedOn = DateTime.UtcNow;
    //        item.ModifiedBy = (int?)session.UserId;

    //        _mapper.Map(entity, item);

    //        _accRepositoryManager.AccFacilityRepository.Update(item);

    //        try
    //        {
    //            await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

    //            return await Result<AccFacilityEditProfileDto>.SuccessAsync(_mapper.Map<AccFacilityEditProfileDto>(item), "Item updated successfully");
    //        }
    //        catch (Exception exp)
    //        {
    //            Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //            return await Result<AccFacilityEditProfileDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //        }
    //    }
    //    public async Task<IResult<AccFacilityProfileDto>> UpdateProfileEdit(AccFacilityProfileDto entity, CancellationToken cancellationToken = default)
    //    {
    //        if (entity == null) return await Result<AccFacilityProfileDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

    //        var item = await _accRepositoryManager.AccFacilityRepository.GetById(entity.FacilityId);

    //        if (item == null) return await Result<AccFacilityProfileDto>.FailAsync($"--- there is no Data with this id: {entity.FacilityId}---");
    //        item.ModifiedOn = DateTime.UtcNow;
    //        item.ModifiedBy = (int?)session.UserId;

    //        _mapper.Map(entity, item);

    //        _accRepositoryManager.AccFacilityRepository.Update(item);

    //        try
    //        {
    //            await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

    //            return await Result<AccFacilityProfileDto>.SuccessAsync(_mapper.Map<AccFacilityProfileDto>(item), "Item updated successfully");
    //        }
    //        catch (Exception exp)
    //        {
    //            Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //            return await Result<AccFacilityProfileDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //        }
    //    }
    //    public async Task<IResult> UpdateValue(long ID, long value, long TypeID, CancellationToken cancellationToken = default)
    //    {
    //        var item = await _accRepositoryManager.AccFacilityRepository.GetById(ID);
    //        if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {ID}---");
    //        if (TypeID == 1)
    //        {
    //            item.AccountCash = value;

    //        }
    //        else if (TypeID == 2)
    //        {
    //            item.AccountChequ = value;

    //        }
    //        else if (TypeID == 3)
    //        {
    //            item.AccountSupplier = value;

    //        }
    //        else if (TypeID == 4)
    //        {
    //            item.AccountChequUnderCollection = value;

    //        }
    //        else if (TypeID == 5)
    //        {
    //            item.AccountCashSales = value;

    //        }
    //        else if (TypeID == 6)
    //        {
    //            item.AccountSalesProfits = value;

    //        }
    //        else if (TypeID == 7)
    //        {
    //            item.AccountSales = value;

    //        }
    //        else if (TypeID == 8)
    //        {
    //            item.AccountMerchandiseInventory = value;

    //        }
    //        else if (TypeID == 9)
    //        {
    //            item.AccountCostGoodsSold = value;

    //        }
    //        else if (TypeID == 10)
    //        {
    //            item.AccountCashSales = value;

    //        }
    //        else if (TypeID == 11)
    //        {
    //            item.AccountReceivablesSales = value;

    //        }
    //        else if (TypeID == 12)
    //        {
    //            item.AccountInventoryTransit = value;

    //        }
    //        else if (TypeID == 13)
    //        {
    //            item.AccountBranches = value;

    //        }
    //        else if (TypeID == 14)
    //        {
    //            item.GroupIncame = value;

    //        }
    //        else if (TypeID == 15)
    //        {
    //            item.GroupExpenses = value;

    //        }
    //        else if (TypeID == 16)
    //        {
    //            item.GroupAssets = value;

    //        }
    //        else if (TypeID == 17)
    //        {
    //            item.GroupLiabilities = value;

    //        }

    //        else if (TypeID == 18)
    //        {
    //            item.GroupCopyrights = value;

    //        }
    //        else if (TypeID == 19)
    //        {
    //            item.AccountContractors = value;

    //        }
    //        else if (TypeID == 20)
    //        {
    //            item.CcIdProjects = value;

    //        }
    //        else if (TypeID == 21)
    //        {
    //            item.LnkInoviceInventory = (int)value;

    //        }
    //        else if (TypeID == 22)
    //        {
    //            item.LnkBillInventroy = (int)value;

    //        }
    //        else if (TypeID == 23)
    //        {
    //            item.DiscountAccountId = value;

    //        }
    //        else if (TypeID == 24)
    //        {
    //            item.DiscountCreditAccountId = value;

    //        }
    //        else if (TypeID == 25)
    //        {
    //            item.Posting = (int)value;

    //        }
    //        else if (TypeID == 26)
    //        {
    //            item.SalesAccountType = (int)value;

    //        }
    //        else if (TypeID == 27)
    //        {
    //            item.ProfitAndLossAccountId = (int)value;

    //        }
    //        else if (TypeID == 28)
    //        {
    //            item.PurchaseAccountId = (int)value;

    //        }
    //        else if (TypeID == 29)
    //        {
    //            item.AccountMembers = value;

    //        }
    //        else if (TypeID == 30)
    //        {
    //            item.IdentitiType = (int)value;

    //        }
    //        _accRepositoryManager.AccFacilityRepository.Update(item);
    //        try
    //        {
    //            await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

    //            return await Result<AccFacilityDto>.SuccessAsync(_mapper.Map<AccFacilityDto>(item), " record Update");
    //        }
    //        catch (Exception exp)
    //        {
    //            return await Result<AccFacilityDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //        }
    //    }
    //    public async Task<IResult> UpdateValueVAT(long ID, long value, long value2, CancellationToken cancellationToken = default)
    //    {
    //        var item = await _accRepositoryManager.AccFacilityRepository.GetById(ID);
    //        if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {ID}---");
    //        item.SalesVatAccountId = value;
    //        item.PurchasesVatAccountId = value2;

    //        _accRepositoryManager.AccFacilityRepository.Update(item);
    //        try
    //        {
    //            await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

    //            return await Result<AccFacilityDto>.SuccessAsync(_mapper.Map<AccFacilityDto>(item), " record Update");
    //        }
    //        catch (Exception exp)
    //        {
    //            return await Result<AccFacilityDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //        }
    //    }
    //    public async Task<IResult> UpdateLogo(long ID, string value, long TypeID, CancellationToken cancellationToken = default)
    //    {
    //        var item = await _accRepositoryManager.AccFacilityRepository.GetById(ID);
    //        if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {ID}---");
    //        if (TypeID == 1)
    //        {
    //            item.FacilityLogo = value;
    //        }
    //        else if (TypeID == 2)
    //        {
    //            item.LogoPrint = value;
    //        }
    //        else if (TypeID == 3)
    //        {
    //            item.ImgFooter = value;
    //        }


    //        _accRepositoryManager.AccFacilityRepository.Update(item);
    //        try
    //        {
    //            await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

    //            return await Result<AccFacilityDto>.SuccessAsync(_mapper.Map<AccFacilityDto>(item), " record Update");
    //        }
    //        catch (Exception exp)
    //        {
    //            return await Result<AccFacilityDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //        }
    //    }



    //    public async Task<IResult<AccFacilityDto>> Add(AccFacilityDto entity, CancellationToken cancellationToken = default)
    //    {
    //        if (entity == null) return await Result<AccFacilityDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

    //        try
    //        {
    //            var newEntity = await _accRepositoryManager.AccFacilityRepository.AddAndReturn(_mapper.Map<AccFacility>(entity));

    //            await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

    //            var entityMap = _mapper.Map<AccFacilityDto>(newEntity);

    //            return await Result<AccFacilityDto>.SuccessAsync(entityMap, "item added successfully");
    //        }
    //        catch (Exception exc)
    //        {

    //            return await Result<AccFacilityDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
    //        }
    //    }

    //    public Task<IResult> ChangeActive(AccFacilityDto entity, CancellationToken cancellationToken = default)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public async Task<IResult<IEnumerable<AccFacilityDto>>> GetAll(Expression<Func<AccFacilityDto, bool>> expression, CancellationToken cancellationToken = default)
    //    {
    //        try
    //        {
    //            var mapExpr = _mapper.Map<Expression<Func<AccFacility, bool>>>(expression);
    //            var items = await _accRepositoryManager.AccFacilityRepository.GetAll(mapExpr);
    //            var itemMap = _mapper.Map<IEnumerable<AccFacilityDto>>(items);

    //            return await Result<IEnumerable<AccFacilityDto>>.SuccessAsync(itemMap);
    //        }
    //        catch (Exception exp)
    //        {
    //            return await Result<IEnumerable<AccFacilityDto>>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
    //        }
    //    }
    //    public Task<IResult<DtResult<AccFacilityDto>>> GetAll(DtRequest dtRequest, Expression<Func<AccFacilityDto, bool>> expression, CancellationToken cancellationToken = default)
    //    {

    //        throw new NotImplementedException();
    //    }
    //    public async Task<IResult<R>> Find<R>(Expression<Func<AccFacilityDto, R>> selector, Expression<Func<AccFacilityDto, bool>> expression, CancellationToken cancellationToken = default)
    //    {
    //        try
    //        {
    //            var mapExpr = _mapper.Map<Expression<Func<AccFacility, bool>>>(expression);
    //            var mapExpr2 = _mapper.Map<Expression<Func<AccFacility, R>>>(selector);
    //            var items = await _accRepositoryManager.AccFacilityRepository.GetAll(mapExpr2, mapExpr);
    //            // var itemMap = _mapper.Map<IEnumerable<AccFacilityDto>>(items);

    //            return await Result<R>.SuccessAsync(items.FirstOrDefault());
    //        }
    //        catch (Exception exp)
    //        {
    //            return await Result<R>.FailAsync($"EXP in {this.GetType()} , Message: {exp.Message}");
    //        }
    //    }

    //    public async Task<IResult<IEnumerable<AccFacilityDto>>> GetAll(CancellationToken cancellationToken = default)
    //    {
    //        var items = await _accRepositoryManager.AccFacilityRepository.GetAll();

    //        var itemMap = _mapper.Map<IEnumerable<AccFacilityDto>>(items);
    //        if (items == null) return await Result<IEnumerable<AccFacilityDto>>.FailAsync($"{_localization.Get("Resource1", "NoData")}");
    //        return await Result<IEnumerable<AccFacilityDto>>.SuccessAsync(itemMap, "records retrieved");
    //    }
    //    public async Task<IResult<IEnumerable<AccFacilityDto>>> GetAll(Expression<Func<AccFacilityDto, bool>> expression)
    //    {
    //        var items = await _accRepositoryManager.AccFacilityRepository.GetAll();

    //        if (items == null || !items.Any())
    //        {
    //            return await Result<IEnumerable<AccFacilityDto>>.FailAsync($"{_localization.Get("Resource1", "NoData")}");
    //        }

    //        var itemMap = _mapper.Map<IEnumerable<AccFacilityDto>>(items);
    //        return await Result<IEnumerable<AccFacilityDto>>.SuccessAsync(itemMap, "Records retrieved");
    //    }
    //    public async Task<IResult<IEnumerable<AccFacilitiesVw>>> GetAllVW(CancellationToken cancellationToken = default)
    //    {
    //        var items = await _accRepositoryManager.AccFacilityRepository.GetAllVW();
    //        if (items == null) return await Result<IEnumerable<AccFacilitiesVw>>.FailAsync($"{_localization.Get("Resource1", "NoData")}");
    //        return await Result<IEnumerable<AccFacilitiesVw>>.SuccessAsync(items, "records retrieved");
    //    }
    //    public Task<IResult<DtResult<AccFacilityDto>>> GetAll(DtRequest dtRequest, CancellationToken cancellationToken = default)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public async Task<long> GetAll(Expression<Func<AccFacility, long>> selector)
    //    {
    //        var items = await _accRepositoryManager.AccFacilityRepository.GetAll(selector);
    //        //var itemMap = _mapper.Map<IEnumerable<AccFacilityDto>>(items);
    //        var item = items.FirstOrDefault();

    //        return item;
    //    }

    //    public Task<IResult<AccFacilityDto>> GetById(int Id, CancellationToken cancellationToken = default)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public async Task<IResult<AccFacilityDto>> GetById(long Id, CancellationToken cancellationToken = default)
    //    {
    //        try
    //        {
    //            var item = await _accRepositoryManager.AccFacilityRepository.GetById(Id);
    //            if (item == null) return Result<AccFacilityDto>.Fail($"--- there is no Data with this id: {Id}---");
    //            var newEntity = _mapper.Map<AccFacilityDto>(item);
    //            return await Result<AccFacilityDto>.SuccessAsync(newEntity, "");

    //        }
    //        catch (Exception ex)
    //        {
    //            return Result<AccFacilityDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
    //        }
    //    }

    //    public async Task<IResult<AccFacilityEditDto>> GetForUpdate(long Id, CancellationToken cancellationToken = default)
    //    {
    //        try
    //        {
    //            var item = await _accRepositoryManager.AccFacilityRepository.GetById(Id);
    //            if (item == null) return Result<AccFacilityEditDto>.Fail($"--- there is no Data with this id: {Id}---");
    //            var newEntity = _mapper.Map<AccFacilityEditDto>(item);
    //            return await Result<AccFacilityEditDto>.SuccessAsync(newEntity, "");

    //        }
    //        catch (Exception ex)
    //        {
    //            return Result<AccFacilityEditDto>.Fail($"Exp in get data by Id: {ex.Message} --- {(ex.InnerException != null ? "InnerExp: " + ex.InnerException.Message : "no inner")} .");
    //        }
    //    }

    //    public async Task<IResult<AccFacilityEditDto>> Update(AccFacilityEditDto entity, CancellationToken cancellationToken = default)
    //    {
    //        if (entity == null) return await Result<AccFacilityEditDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

    //        var item = await _accRepositoryManager.AccFacilityRepository.GetById(entity.FacilityId);

    //        if (item == null) return await Result<AccFacilityEditDto>.FailAsync($"--- there is no Data with this id: {entity.FacilityId}---");
    //        item.ModifiedOn = DateTime.UtcNow;
    //        item.ModifiedBy = (int?)session.UserId;

    //        _mapper.Map(entity, item);

    //        _accRepositoryManager.AccFacilityRepository.Update(item);

    //        try
    //        {
    //            await _accRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

    //            return await Result<AccFacilityEditDto>.SuccessAsync(_mapper.Map<AccFacilityEditDto>(item), "Item updated successfully");
    //        }
    //        catch (Exception exp)
    //        {
    //            Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //            return await Result<AccFacilityEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
    //        }
    //    }

    //    public Task<IResult<AccFacilityDto>> Update(AccFacilityDto entity, CancellationToken cancellationToken = default)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
    //    {
    //        throw new NotImplementedException();
    //    }
    //    public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
    //    {
    //        throw new NotImplementedException();
    //    }

    //}

}
