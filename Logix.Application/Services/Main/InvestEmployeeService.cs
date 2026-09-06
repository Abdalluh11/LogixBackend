using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.Main;
using Logix.Application.Wrapper;
using InvestEmployee = Logix.Domain.Main.InvestEmployee;

namespace Logix.Application.Services.Main
{
    public class InvestEmployeeService : GenericQueryService<InvestEmployee, InvestEmployeeDto, InvestEmployeeVvw>, IInvestEmployeeService
    {
        private readonly IMainRepositoryManager mainRepositoryManager;

        private readonly ISessionHelper session;

        public InvestEmployeeService(IQueryRepository<InvestEmployee> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager,

            ISessionHelper session,
            ILocalizationService localization) : base(queryRepository, mapper, localization)
        {
            this.mainRepositoryManager = mainRepositoryManager;
       

            this.session = session;
        }

        public async Task<IResult<InvestEmployeeDto>> Add(InvestEmployeeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<InvestEmployeeDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

            try
            {
                //Auto numbering
                if (string.IsNullOrEmpty(entity.EmpId))
                {
                    var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetAll(e => e.IsSub == false);
                    long maxEmpId = Convert.ToInt64(investEmployees.Max(b => b.EmpId)) + 1;
                    entity.EmpId = maxEmpId.ToString();
                }
                else
                {
                    var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetAll(e => e.EmpId == entity.EmpId && e.IsDeleted == false);
                    if (investEmployees.Any())
                    {
                        return await Result<InvestEmployeeDto>.FailAsync("رقم الموظف موجود مسبقا");
                    }
                }
                entity.FacilityId = (int)session.FacilityId;
                entity.CreatedBy = session.UserId;
                entity.CreatedOn = DateTime.Now;
                entity.JobType = 2;
                entity.JobCatagoriesId = 0;
                entity.StatusId = 1;


                var newEntity = await mainRepositoryManager.InvestEmployeeRepository.AddAndReturn(_mapper.Map<InvestEmployee>(entity));

                await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<InvestEmployeeDto>(newEntity);

                return await Result<InvestEmployeeDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<InvestEmployeeDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<InvestEmployeeDto>> Add(InvestEmployeeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<InvestEmployeeDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

            try
            {
                //Auto numbering
                if (string.IsNullOrEmpty(entity.EmpId))
                {
                    var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetAll(e => e.IsSub == false);
                    long maxEmpId = Convert.ToInt64(investEmployees.Max(b => b.EmpId)) + 1;
                    entity.EmpId = maxEmpId.ToString();
                }
                else
                {
                    var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetAll(e => e.EmpId == entity.EmpId && e.IsDeleted == false);
                    if (investEmployees.Any())
                    {
                        return await Result<InvestEmployeeDto>.FailAsync("رقم الموظف موجود مسبقا");
                    }
                }
                entity.FacilityId = (int)session.FacilityId;
                entity.CreatedBy = session.UserId;
                entity.CreatedOn = DateTime.Now;
                entity.JobType = 2;
                entity.JobCatagoriesId = 0;
                entity.StatusId = 1;


                var newEntity = await mainRepositoryManager.InvestEmployeeRepository.AddAndReturn(_mapper.Map<InvestEmployee>(entity));

                await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<InvestEmployeeDto>(newEntity);

                return await Result<InvestEmployeeDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<InvestEmployeeDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<InvestEmployeeDto>> FastAdd(EmployeeFastAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<InvestEmployeeDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

            try
            {
                //Auto numbering
                if (string.IsNullOrEmpty(entity.EmpId))
                {
                    var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetAll(e => e.IsSub == false);
                    long maxEmpId = Convert.ToInt64(investEmployees.Max(b => b.EmpId)) + 1;
                    entity.EmpId = maxEmpId.ToString();
                }
                else
                {
                    var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetAll(e => e.EmpId == entity.EmpId && e.IsDeleted == false);
                    if (investEmployees.Any())
                    {
                        return await Result<InvestEmployeeDto>.FailAsync("رقم الموظف موجود مسبقا");
                    }
                }
                var empDto = _mapper.Map<InvestEmployeeDto>(entity);
                empDto.FacilityId = (int)session.FacilityId;
                empDto.CreatedBy = session.UserId;
                empDto.CreatedOn = DateTime.Now;
                empDto.JobType = entity.JobType ?? 2;
                empDto.JobCatagoriesId = entity.JobCatagoriesId ?? 0;
                empDto.StatusId = 1;


                var newEntity = await mainRepositoryManager.InvestEmployeeRepository.AddAndReturn(_mapper.Map<InvestEmployee>(entity));

                await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<InvestEmployeeDto>(newEntity);

                return await Result<InvestEmployeeDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<InvestEmployeeDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(Id);
            if (item == null) return Result<InvestEmployeeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.Now;
            item.ModifiedBy = session.UserId;
            mainRepositoryManager.InvestEmployeeRepository.Update(item);
            try
            {
                await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<InvestEmployeeDto>.SuccessAsync(_mapper.Map<InvestEmployeeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysAnnouncementDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<InvestEmployeeEditDto>> Update(InvestEmployeeEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        //public async Task<IResult<EmployeeMainInfoDto>> UpdateMain(EmployeeMainInfoDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeMainInfoDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeMainInfoDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeMainInfoDto>.SuccessAsync(_mapper.Map<EmployeeMainInfoDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeMainInfoDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeContactInfoDto>> UpdateContact(EmployeeContactInfoDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeContactInfoDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeContactInfoDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeContactInfoDto>.SuccessAsync(_mapper.Map<EmployeeContactInfoDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeContactInfoDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeAdditionalPropsDto>> UpdateAdditionalProps(EmployeeAdditionalPropsDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeAdditionalPropsDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeAdditionalPropsDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeAdditionalPropsDto>.SuccessAsync(_mapper.Map<EmployeeAdditionalPropsDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeAdditionalPropsDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }


        //}

        //public async Task<IResult<EmployeeConnectAccountsDto>> UpdateConnectAccounts(EmployeeConnectAccountsDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeConnectAccountsDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeConnectAccountsDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeConnectAccountsDto>.SuccessAsync(_mapper.Map<EmployeeConnectAccountsDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeConnectAccountsDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }

        //}

        //public async Task<IResult<EmployeeContractInfoDto>> UpdateContract(EmployeeContractInfoDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeContractInfoDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeContractInfoDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeContractInfoDto>.SuccessAsync(_mapper.Map<EmployeeContractInfoDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeContractInfoDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeDependentsDto>> UpdateDependents(EmployeeDependentsDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeDependentsDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeDependentsDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeDependentsDto>.SuccessAsync(_mapper.Map<EmployeeDependentsDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeDependentsDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeFollowersDto>> UpdateFollowers(EmployeeFollowersDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeFollowersDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeFollowersDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeFollowersDto>.SuccessAsync(_mapper.Map<EmployeeFollowersDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeFollowersDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeJobInfoDto>> UpdateJob(EmployeeJobInfoDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeJobInfoDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeJobInfoDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeJobInfoDto>.SuccessAsync(_mapper.Map<EmployeeJobInfoDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeJobInfoDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeMedicalInsuranceDto>> UpdateMedicalInsurance(EmployeeMedicalInsuranceDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeMedicalInsuranceDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeMedicalInsuranceDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeMedicalInsuranceDto>.SuccessAsync(_mapper.Map<EmployeeMedicalInsuranceDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeMedicalInsuranceDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeePreparingDto>> UpdatePreparing(EmployeePreparingDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeePreparingDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeePreparingDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeePreparingDto>.SuccessAsync(_mapper.Map<EmployeePreparingDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeePreparingDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeSalaryInfoDto>> UpdateSalary(EmployeeSalaryInfoDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeSalaryInfoDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeSalaryInfoDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeSalaryInfoDto>.SuccessAsync(_mapper.Map<EmployeeSalaryInfoDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeSalaryInfoDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeSocialInsuranceDto>> UpdateSocialInsurance(EmployeeSocialInsuranceDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeSocialInsuranceDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeSocialInsuranceDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeSocialInsuranceDto>.SuccessAsync(_mapper.Map<EmployeeSocialInsuranceDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeSocialInsuranceDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        //public async Task<IResult<EmployeeTravelInfoDto>> UpdateTravel(EmployeeTravelInfoDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeTravelInfoDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(entity.Id);

        //    if (item == null) return await Result<EmployeeTravelInfoDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
        //    _mapper.Map(entity, item);

        //    mainRepositoryManager.InvestEmployeeRepository.Update(item);

        //    try
        //    {
        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        return await Result<EmployeeTravelInfoDto>.SuccessAsync(_mapper.Map<EmployeeTravelInfoDto>(item), "Item updated successfully");
        //    }
        //    catch (Exception exp)
        //    {
        //        Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //        return await Result<EmployeeTravelInfoDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
        //    }
        //}

        public async Task<IResult<bool>> ChangeEmployeesStatus(int StatusId, List<long> employeesId, CancellationToken cancellationToken = default)
        {
            try
            {
                await mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

                if (employeesId == null) return await Result<bool>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

                foreach (var element in employeesId)
                {
                    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(element);
                    if (item == null) return await Result<bool>.FailAsync($"Error in {GetType()} : the passed entity IS NOt Found.");

                    item.ModifiedOn = DateTime.UtcNow;
                    item.ModifiedBy = (int)session.UserId;
                    item.StatusId = StatusId;
                    mainRepositoryManager.InvestEmployeeRepository.Update(item);

                    await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                }

                await mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);

                return await Result<bool>.SuccessAsync(true, "Updated successfully");

            }
            catch (Exception exp)
            {

                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<bool>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<bool>> InsuranceUpdate(string Tdate, CancellationToken cancellationToken = default)
        {
            try
            {
                await mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

                var items = mainRepositoryManager.InvestEmployeeRepository.GetAll(x => x.IsDeleted == false && x.Isdel == false);

                if (items == null) return await Result<bool>.FailAsync($"There is no Eployees");

                foreach (var element in items.Result.ToList())
                {
                    var item = await mainRepositoryManager.InvestEmployeeRepository.GetById(element.Id);
                    if (item == null) return await Result<bool>.FailAsync($"Error in {GetType()} : the passed entity IS NOt Found.");

                    item.ModifiedOn = DateTime.UtcNow;
                    item.ModifiedBy = (int)session.UserId;
                    item.InsuranceDateValidity = Tdate;
                    mainRepositoryManager.InvestEmployeeRepository.Update(item);

                    await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                }

                await mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);

                return await Result<bool>.SuccessAsync(true, "Updated successfully");

            }
            catch (Exception exp)
            {

                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<bool>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        //public async Task<IResult<EmployeeSubDto>> AddEmployeeSub(EmployeeSubDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeSubDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

        //    try
        //    {

        //        var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetOne(e => e.EmpId == entity.EmpId && e.IsDeleted == false);
        //        if (investEmployees== null)
        //        {
        //            return await Result<EmployeeSubDto>.FailAsync("  الموظف غير موجود في قائمة الموظفين");
        //        }
        //        else
        //        {
        //                entity.ParentId = investEmployees.Id;  

        //        }
        //        if (entity.ManagerId != null && entity.ManagerId != 0)
        //        {
        //            var checkMangerId = await hrRepositoryManager.HrEmployeeRepository.GetAll(m => m.EmpId == entity.EmpId && m.Isdel == false && m.IsDeleted == false);
        //            if (!checkMangerId.Any())
        //            {
        //                return await Result<EmployeeSubDto>.FailAsync(" المدير المباشر  غير موجود في قائمة الموظفين");
        //            }
        //        }


        //        var DoappointmentDate = DateHelper.StringToDate1(entity.Doappointment);
        //        if (DoappointmentDate.Year <= 1900 || DoappointmentDate.Year >= 2100 || DoappointmentDate.Month < 1 || DoappointmentDate.Month > 12 || DoappointmentDate.Day < 1 || DoappointmentDate.Day > 31)
        //        {
        //            return await Result<EmployeeSubDto>.FailAsync("تاريخ التعيين غير صالح");

        //        }
        //        var projectsId = await mainRepositoryManager.SysDepartmentRepository.GetOne(p => p.Id == entity.Location);
        //        var Allow = await pmRepositoryManager.PMProjectsOperationalControlRepository.GetAll(a => a.IsDeleted == false && a.ProjectId == projectsId.ProjectId && a.JobCatagoriesId == entity.JobCatagoriesId);
        //        var AllowInJob = Allow.Sum(a => a.CountOfEmplyee ?? 0);
        //        var Current = await hrRepositoryManager.HrEmployeeRepository.GetAll(c => (c.StatusId == 1 || c.StatusId == 10) && c.IsDeleted == false && c.Location == entity.Location && c.JobCatagoriesId == entity.JobCatagoriesId);
        //        var CurrentInjob = 0;
        //        CurrentInjob = Current.Count();
        //        if (AllowInJob != 0 && AllowInJob < CurrentInjob + 1)
        //        {
        //            var resultMessage = "عدد الموظفين في الموقع للوظيفة المحددة تتجاوز العدد المسموح به في الضوابط التشغيلية"
        //                + "  العدد المسموح به في الوظيفة للموقع  :" + AllowInJob.ToString()
        //                + "عدد الموظفين على راس العمل / تحت الإجراء  :" + CurrentInjob.ToString();

        //            return await Result<EmployeeSubDto>.FailAsync(resultMessage);
        //        }

        //        // التشييك على رواتب الوظائف والبرامج

        //        var jobsSalary = await pmRepositoryManager.PMJobsSalaryVwRepository.GetOne(j => j.IsDeleted == false && j.ProjectId == projectsId.ProjectId && j.JobCatagoriesId == entity.JobCatagoriesId && j.ProgramId == entity.ProgramId);
        //        var maxSalary = 0.00m;
        //        if (jobsSalary != null)
        //        {
        //            maxSalary = jobsSalary.Maxsalary ?? 0.00m;
        //        }        
        //        if (maxSalary != 0 && maxSalary < entity.Salary)
        //        {
        //            var resultMessage = "راتب الموظف في الموقع للوظيفة المحددة تتجاوز الراتب المسموح به في الضوابط التشغيلية"
        //                + "اعلى راتب للموظف في الموقع يجب الأيتجاوز الحد الأعلى وهو :" + maxSalary.ToString();
        //            return await Result<EmployeeSubDto>.FailAsync(resultMessage);
        //        }
        //        var countSub= await mainRepositoryManager.InvestEmployeeRepository.GetAll(e =>  e.IsDeleted == false&&e.IsSub==true&&e.ParentId==entity.ParentId);
        //        var newInvestEmployee = new InvestEmployeeDto
        //        {
        //            EmpName = entity.EmpName,
        //            BranchId = entity.BranchId,
        //            UserId = session.UserId,
        //            JobType = 2,
        //            JobCatagoriesId = entity.JobCatagoriesId,
        //            StatusId = 10,
        //            FacilityId = entity.FacilityId,
        //            Mobile = "",
        //            Location = entity.Location,
        //            DeptId = entity.DeptId,
        //            Doappointment = entity.Doappointment,
        //            BankId = entity.BankId,
        //            IdNo = entity.IdNo,
        //            NationalityId = entity.NationalityId,
        //            Gender = entity.Gender,
        //            ManagerId = entity.ManagerId,
        //            OthersRequirements = "",
        //            ContractTypeId = 0,
        //            VacationDaysYear = 0,
        //            DailyWorkingHours = entity.DailyWorkingHours,
        //            ContractData = entity.ContractData,
        //            ContractExpiryDate = entity.ContractExpiryDate,
        //            Salary = entity.Salary,
        //            Iban = entity.Iban,
        //            AccountNo = entity.AccountNo,
        //            ProgramId = 0,
        //            ParentId = entity.ParentId,
        //            SalaryGroupId = entity.SalaryGroupId,
        //            EmpId = entity.EmpId + "0" + (countSub.Count() + 1).ToString(),
        //            CreatedBy   = session.UserId,
        //            CreatedOn= DateTime.Now            
        //        };
        //        await mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

        //        var newEntity = await mainRepositoryManager.InvestEmployeeRepository.AddAndReturn(_mapper.Map<InvestEmployee>(newInvestEmployee));

        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

        //        if (entity.ShitID > 0)
        //        {
        //            var attEntity = new HrAttShiftEmployee
        //            {
        //                ShitId=entity.ShitID,
        //                BeginDate= entity.Doappointment,
        //                CreatedBy= session.UserId,
        //                CreatedOn=DateTime.Now,
        //                EmpId= newEntity.Id,
        //                EndDate= "2027/01/01"
        //            };
        //            var hrAttShiftEmployeeEntity = await hrRepositoryManager.HrAttShiftEmployeeRepository.AddAndReturn(attEntity);

        //        }
        //        //  تعديل جميع البيانات
        //        ///////////////////////////////////////////////////////////////////

        //        if (entity.allowance.Any())
        //        {
        //            foreach (var singleItem in entity.allowance)
        //            {
        //                var updateItem = await hrRepositoryManager.HrAllowanceDeductionRepository.GetOne(e => e.Id == singleItem.Id);
        //                if (updateItem != null)
        //                {
        //                    updateItem.Amount = singleItem.AllowanceAmount;
        //                    updateItem.Rate = singleItem.AllowanceRate;
        //                    updateItem.TypeId = singleItem.TypeId;

        //                    hrRepositoryManager.HrAllowanceDeductionRepository.Update(updateItem);
        //                    await hrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
        //                }
        //                else
        //                {
        //                    continue;
        //                }

        //            }

        //        }
        //        if (entity.deduction.Any())
        //        {
        //            foreach (var singleItem in entity.deduction)
        //            {
        //                var updateItem = await hrRepositoryManager.HrAllowanceDeductionRepository.GetOne(e => e.Id == singleItem.Id);
        //                if (updateItem != null)
        //                {
        //                    updateItem.Amount = singleItem.DeductionAmount;
        //                    updateItem.Rate = singleItem.DeductionRate;
        //                    updateItem.TypeId = singleItem.TypeId;


        //                    hrRepositoryManager.HrAllowanceDeductionRepository.Update(updateItem);
        //                    await hrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
        //                }
        //                else
        //                {
        //                    continue;
        //                }

        //            }

        //        }


        //        //////////////////////////////////////////////////////////////////
        //        var entityMap = _mapper.Map<EmployeeSubDto>(newEntity);

        //        await mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);

        //        return await Result<EmployeeSubDto>.SuccessAsync(entityMap, "item added successfully");
        //    }
        //    catch (Exception exc)
        //    {
        //        return await Result<EmployeeSubDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
        //    }

        //}

        //public async Task<IResult<EmployeeSubDto>> UpdateEmployeeSub(EmployeeSubDto entity, CancellationToken cancellationToken = default)
        //{
        //    if (entity == null) return await Result<EmployeeSubDto>.FailAsync($"{_localization.Get("Messages","AddNullEntity")}");

        //    var item = await mainRepositoryManager.InvestEmployeeRepository.GetOne(e=>e.EmpId==entity.EmpId);

        //    if (item == null) return await Result<EmployeeSubDto>.FailAsync($"--- there is no Data with this id: {entity.EmpId}---");
        //    try
        //    {

        //        var investEmployees = await mainRepositoryManager.InvestEmployeeRepository.GetOne(e => e.EmpId == entity.EmpId && e.IsDeleted == false);
        //        if (investEmployees == null)
        //        {
        //            return await Result<EmployeeSubDto>.FailAsync("  الموظف غير موجود في قائمة الموظفين");
        //        }
        //        else
        //        {
        //            entity.ParentId = investEmployees.Id;

        //        }
        //        if (entity.ManagerId != null && entity.ManagerId != 0)
        //        {
        //            var checkMangerId = await hrRepositoryManager.HrEmployeeRepository.GetAll(m => m.EmpId == entity.EmpId && m.Isdel == false && m.IsDeleted == false);
        //            if (!checkMangerId.Any())
        //            {
        //                return await Result<EmployeeSubDto>.FailAsync(" المدير المباشر  غير موجود في قائمة الموظفين");
        //            }
        //        }
        //        var DoappointmentDate = DateHelper.StringToDate1(entity.Doappointment);
        //        if (DoappointmentDate.Year <= 1900 || DoappointmentDate.Year >= 2100 || DoappointmentDate.Month < 1 || DoappointmentDate.Month > 12 || DoappointmentDate.Day < 1 || DoappointmentDate.Day > 31)
        //        {
        //            return await Result<EmployeeSubDto>.FailAsync("تاريخ التعيين غير صالح");

        //        }
        //        var projectsId = await mainRepositoryManager.SysDepartmentRepository.GetOne(p => p.Id == entity.Location);
        //        var Allow = await pmRepositoryManager.PMProjectsOperationalControlRepository.GetAll(a => a.IsDeleted == false && a.ProjectId == projectsId.ProjectId && a.JobCatagoriesId == entity.JobCatagoriesId);
        //        var AllowInJob = Allow.Sum(a => a.CountOfEmplyee ?? 0);
        //        var Current = await hrRepositoryManager.HrEmployeeRepository.GetAll(c => (c.StatusId == 1 || c.StatusId == 10) && c.IsDeleted == false && c.Location == entity.Location && c.JobCatagoriesId == entity.JobCatagoriesId);
        //        var CurrentInjob = 0;
        //        CurrentInjob = Current.Count();
        //        if (AllowInJob != 0 && AllowInJob < CurrentInjob + 1)
        //        {
        //            var resultMessage = "عدد الموظفين في الموقع للوظيفة المحددة تتجاوز العدد المسموح به في الضوابط التشغيلية"
        //                + "  العدد المسموح به في الوظيفة للموقع  :" + AllowInJob.ToString()
        //                + "عدد الموظفين على راس العمل / تحت الإجراء  :" + CurrentInjob.ToString();

        //            return await Result<EmployeeSubDto>.FailAsync(resultMessage);
        //        }

        //        // التشييك على رواتب الوظائف والبرامج

        //        var jobsSalary = await pmRepositoryManager.PMJobsSalaryVwRepository.GetOne(j => j.IsDeleted == false && j.ProjectId == projectsId.ProjectId && j.JobCatagoriesId == entity.JobCatagoriesId && j.ProgramId == entity.ProgramId);
        //        var maxSalary = 0.00m;
        //        if (jobsSalary != null)
        //        {
        //            maxSalary = jobsSalary.Maxsalary ?? 0.00m;
        //        }
        //        if (maxSalary != 0 && maxSalary < entity.Salary)
        //        {
        //            var resultMessage = "راتب الموظف في الموقع للوظيفة المحددة تتجاوز الراتب المسموح به في الضوابط التشغيلية"
        //                + "اعلى راتب للموظف في الموقع يجب الأيتجاوز الحد الأعلى وهو :" + maxSalary.ToString();
        //            return await Result<EmployeeSubDto>.FailAsync(resultMessage);
        //        }
        //        var countSub = await mainRepositoryManager.InvestEmployeeRepository.GetAll(e => e.IsDeleted == false && e.IsSub == true && e.ParentId == entity.ParentId);
        //        var newInvestEmployee = new InvestEmployeeDto
        //        {
        //            EmpName = entity.EmpName,
        //            BranchId = entity.BranchId,
        //            UserId = session.UserId,
        //            JobType = 2,
        //            JobCatagoriesId = entity.JobCatagoriesId,
        //            StatusId = 10,
        //            FacilityId = entity.FacilityId,
        //            Mobile = "",
        //            Location = entity.Location,
        //            DeptId = entity.DeptId,
        //            Doappointment = entity.Doappointment,
        //            BankId = entity.BankId,
        //            IdNo = entity.IdNo,
        //            NationalityId = entity.NationalityId,
        //            Gender = entity.Gender,
        //            ManagerId = entity.ManagerId,
        //            OthersRequirements = "",
        //            ContractTypeId = 0,
        //            VacationDaysYear = 0,
        //            DailyWorkingHours = entity.DailyWorkingHours,
        //            ContractData = entity.ContractData,
        //            ContractExpiryDate = entity.ContractExpiryDate,
        //            Salary = entity.Salary,
        //            Iban = entity.Iban,
        //            AccountNo = entity.AccountNo,
        //            ProgramId = 0,
        //            ParentId = entity.ParentId,
        //            SalaryGroupId = entity.SalaryGroupId,
        //            EmpId = entity.EmpId + "0" + (countSub.Count() + 1).ToString(),
        //            CreatedBy = session.UserId,
        //            CreatedOn = DateTime.Now
        //        };
        //        await mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

        //        var newEntity = await mainRepositoryManager.InvestEmployeeRepository.AddAndReturn(_mapper.Map<InvestEmployee>(newInvestEmployee));

        //        await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
        //        //  تعديل جميع البيانات
        //        ///////////////////////////////////////////////////////////////////

        //        if (entity.allowance.Any())
        //        {
        //            foreach (var singleItem in entity.allowance)
        //            {
        //                var updateItem = await hrRepositoryManager.HrAllowanceDeductionRepository.GetOne(e => e.Id == singleItem.Id);
        //                if (updateItem != null)
        //                {
        //                    updateItem.Amount = singleItem.AllowanceAmount;
        //                    updateItem.Rate = singleItem.AllowanceRate;
        //                    updateItem.TypeId = singleItem.TypeId;

        //                    hrRepositoryManager.HrAllowanceDeductionRepository.Update(updateItem);
        //                    await hrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
        //                }
        //                else
        //                {
        //                    continue;
        //                }

        //            }

        //        }
        //        if (entity.deduction.Any())
        //        {
        //            foreach (var singleItem in entity.deduction)
        //            {
        //                var updateItem = await hrRepositoryManager.HrAllowanceDeductionRepository.GetOne(e => e.Id == singleItem.Id);
        //                if (updateItem != null)
        //                {
        //                    updateItem.Amount = singleItem.DeductionAmount;
        //                    updateItem.Rate = singleItem.DeductionRate;
        //                    updateItem.TypeId = singleItem.TypeId;


        //                    hrRepositoryManager.HrAllowanceDeductionRepository.Update(updateItem);
        //                    await hrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
        //                }
        //                else
        //                {
        //                    continue;
        //                }

        //            }

        //        }
        //        //////////////////////////////////////////////////////////////////

        //        var entityMap = _mapper.Map<EmployeeSubDto>(newEntity);

        //        await mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);

        //        return await Result<EmployeeSubDto>.SuccessAsync(entityMap, "item added successfully");
        //    }
        //    catch (Exception exc)
        //    {
        //        return await Result<EmployeeSubDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
        //    }

        //}

        public async Task<IResult<bool>> ChangeEmployeeManager1(string empId, List<long> employeesId, CancellationToken cancellationToken = default)
        {
            var checkManager = await mainRepositoryManager.InvestEmployeeRepository.GetOne(x => x.EmpId == empId && x.IsDeleted == false && x.Isdel == false);
            if (checkManager == null) return await Result<bool>.FailAsync($"the Manager is not Found");

            try
            {
                await mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

                if (employeesId == null) return await Result<bool>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

                foreach (var element in employeesId)
                {
                    var item = await mainRepositoryManager.InvestEmployeeRepository.GetOne(x => x.Id == element && x.IsDeleted == false && x.Isdel == false);
                    if (item == null) return await Result<bool>.FailAsync(_localization.Get("Resource1", "EmployeeNotFound"));

                    item.ModifiedOn = DateTime.UtcNow;
                    item.ModifiedBy = (int)session.UserId;
                    item.ManagerId = checkManager.Id;
                    mainRepositoryManager.InvestEmployeeRepository.Update(item);
                    await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                }
                await mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);
                return await Result<bool>.SuccessAsync(true, "Updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<bool>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<bool>> ChangeEmployeeManager2(string empId, List<long> employeesId, CancellationToken cancellationToken = default)
        {
            var checkManager = await mainRepositoryManager.InvestEmployeeRepository.GetOne(x => x.EmpId == empId && x.IsDeleted == false && x.Isdel == false);
            if (checkManager == null) return await Result<bool>.FailAsync($"the Manager is not Found");

            try
            {
                await mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

                if (employeesId == null) return await Result<bool>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

                foreach (var element in employeesId)
                {
                    var item = await mainRepositoryManager.InvestEmployeeRepository.GetOne(x => x.Id == element && x.IsDeleted == false && x.Isdel == false);
                    if (item == null) return await Result<bool>.FailAsync(_localization.Get("Resource1", "EmployeeNotFound"));

                    item.ModifiedOn = DateTime.UtcNow;
                    item.ModifiedBy = (int)session.UserId;
                    item.Manager2Id = checkManager.Id;
                    mainRepositoryManager.InvestEmployeeRepository.Update(item);
                    await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                }
                await mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);
                return await Result<bool>.SuccessAsync(true, "Updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<bool>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<bool>> ChangeEmployeeManager3(string empId, List<long> employeesId, CancellationToken cancellationToken = default)
        {
            var checkManager = await mainRepositoryManager.InvestEmployeeRepository.GetOne(x => x.EmpId == empId && x.IsDeleted == false && x.Isdel == false);
            if (checkManager == null) return await Result<bool>.FailAsync($"the Manager is not Found");

            try
            {
                await mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

                if (employeesId == null) return await Result<bool>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

                foreach (var element in employeesId)
                {
                    var item = await mainRepositoryManager.InvestEmployeeRepository.GetOne(x => x.Id == element && x.IsDeleted == false && x.Isdel == false);
                    if (item == null) return await Result<bool>.FailAsync(_localization.Get("Resource1", "EmployeeNotFound"));

                    item.ModifiedOn = DateTime.UtcNow;
                    item.ModifiedBy = (int)session.UserId;
                    item.Manager3Id = checkManager.Id;
                    mainRepositoryManager.InvestEmployeeRepository.Update(item);
                    await mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                }
                await mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);
                return await Result<bool>.SuccessAsync(true, "Updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<bool>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }
}