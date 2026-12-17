using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using OperationAPI.Application.Contracts.Services;
using OperationAPI.Domain;
using OperationAPI.Presistence.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationAPI.Presistence.Repositories
{
  public class ServiceRequestDetailRepository : GenericRepository<ServiceRequestDetailDomain, ServiceRequestDetail>, IServiceRequestDetailService
    {
        public ServiceRequestDetailRepository(Entities context, IMapper mapper) : base(context, mapper)
        {
        }

        //public async Task<ServiceRequestDetailDomain> CreatelService(ServiceRequestDetailDomain model)
        //{
        //    if (model == null)
        //        throw new ArgumentNullException(nameof(model));

        //    using var transaction = await Context.Database.BeginTransactionAsync();
        //    try
        //    {
        //        var masterEntity = Mapper.Map<ServiceRequest>(model);

        //        await Context.ServiceRequests.AddAsync(masterEntity);
        //        await Context.SaveChangesAsync(); // هنا يتم توليد الـ Id الخاص بـ ServiceRequest

        //        var detailEntity = Mapper.Map<ServiceRequestDetail>(model);

        //        detailEntity.ServiceRequestId = masterEntity.Id; // ربط المفتاح الأجنبي
        //        detailEntity.RequestedAt ??= DateTime.UtcNow;    // تعيين التاريخ الحالي إذا كان فارغاً

        //        await Context.ServiceRequestDetails.AddAsync(detailEntity);
        //        await Context.SaveChangesAsync();

        //        await transaction.CommitAsync();

        //        model.Id = detailEntity.Id;
        //        //model.ServiceRequestId = masterEntity.Id;

        //        return model;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}



        public async Task<ServiceRequestDetailmodel> CreatelService(ServiceRequestDetailmodel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            int? resolvedTowerDataId = null;

            if (model.TowerDataId.HasValue && model.TowerDataId.Value > 0)
            {
                var towerData = await Context.TowerData
                    .AsNoTracking()
                    .FirstOrDefaultAsync(td => td.Id == model.TowerDataId.Value);

                if (towerData != null)
                {
                    resolvedTowerDataId = towerData.Id;

                    if (!model.AirlineId.HasValue || model.AirlineId.Value == 0)
                    {
                        model.AirlineId = towerData.AirLineId;
                    }
                }
            }

            using var transaction = await Context.Database.BeginTransactionAsync();
            try
            {
                ServiceRequest? masterEntity = null;

                // إذا كان TowerDataId محدداً، نبحث عن ServiceRequest موجود مسبقاً لنفس البرج
                if (resolvedTowerDataId.HasValue)
                {
                    masterEntity = await Context.ServiceRequests
                        .FirstOrDefaultAsync(sr => sr.TowerDataId == resolvedTowerDataId.Value);
                }

                // إذا لم يوجد سجل أب مسبق (أو كان TowerDataId = null للإضافة المنفردة)، ننشئ واحداً جديداً
                if (masterEntity == null)
                {
                    masterEntity = new ServiceRequest
                    {
                        TowerDataId = resolvedTowerDataId,
                        AirlineId = model.AirlineId
                    };

                    await Context.ServiceRequests.AddAsync(masterEntity);
                    await Context.SaveChangesAsync();
                }
                else if ((!masterEntity.AirlineId.HasValue || masterEntity.AirlineId.Value == 0)
                         && model.AirlineId.HasValue && model.AirlineId.Value > 0)
                {
                    // تحديث AirlineId في الأب إذا كان فارغاً وتم إرساله الآن
                    masterEntity.AirlineId = model.AirlineId;
                    await Context.SaveChangesAsync();
                }

                // إضافة تفصيل الخدمة الجديد وربطه بنفس ServiceRequestId
                var detailEntity = Mapper.Map<ServiceRequestDetail>(model);
                detailEntity.Id = 0;
                detailEntity.ServiceRequestId = masterEntity.Id;
                detailEntity.RequestedAt ??= DateTime.UtcNow;
                detailEntity.RequestStatus = 1;

                await Context.ServiceRequestDetails.AddAsync(detailEntity);
                await Context.SaveChangesAsync();

                await transaction.CommitAsync();

                model.Id = detailEntity.Id;
                model.TowerDataId = resolvedTowerDataId;
                // model.ServiceRequestId = masterEntity.Id; // فعّل هذا السطر إذا أردت إرجاع رقم الطلب

                return model;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<ServiceRequestDetailViewDomain>> GetIServiceRequestDetailServiceByTowerId(int? TowerId)
        {
            if (!TowerId.HasValue)
                return new List<ServiceRequestDetailViewDomain>();

            return await Context.ServiceRequestDetails
                .AsNoTracking()
                .Where(x => x.ServiceRequest.TowerDataId == TowerId.Value)
                .ProjectTo<ServiceRequestDetailViewDomain>(Mapper.ConfigurationProvider)
                .ToListAsync();
        }







        //public async Task<ServiceRequestDetailDomain> UpdateService(ServiceRequestDetailDomain model)
        //{
        //    if (model == null)
        //        throw new ArgumentNullException(nameof(model));

        //    using var transaction = await Context.Database.BeginTransactionAsync();
        //    try
        //    {
        //        // 1. جلب سجل التفاصيل (Detail) من قاعدة البيانات للتأكد من وجوده
        //        var detailEntity = await Context.ServiceRequestDetails.FirstOrDefaultAsync(x => x.Id == model.Id);

        //        if (detailEntity == null)
        //            throw new KeyNotFoundException($"ServiceRequestDetail with Id {model.Id} was not found.");

        //        // 2. تحديث الجدول الأول (Master - ServiceRequest) إذا كان مرتبطاً
        //        var serviceRequestId = detailEntity.ServiceRequestId;
        //        if (serviceRequestId.HasValue)
        //        {
        //            var masterEntity = await Context.ServiceRequests
        //                .FirstOrDefaultAsync(x => x.Id == serviceRequestId.Value);

        //            if (masterEntity != null)
        //            {
        //                // يقوم AutoMapper بتحديث خصائص الكائن الموجود مباشرة (OfficerDataId, AirlineId)
        //                Mapper.Map(model, masterEntity);

        //                Context.ServiceRequests.Update(masterEntity);
        //                await Context.SaveChangesAsync();
        //            }
        //        }

        //        // الاحتفاظ بقيمة المفتاح الأجنبي وتاريخ الطلب الأصلي قبل عمل Map
        //        var originalRequestId = detailEntity.ServiceRequestId;
        //        var originalRequestedAt = detailEntity.RequestedAt;

        //        // 3. تحديث الجدول الثاني (Detail - ServiceRequestDetail)
        //        Mapper.Map(model, detailEntity);

        //        // ضمان عدم ضياع الربط أو التاريخ الأصلي في حال جاءت فارغة في الـ model
        //        detailEntity.ServiceRequestId = originalRequestId;
        //        detailEntity.RequestedAt = model.RequestedAt ?? originalRequestedAt;

        //        Context.ServiceRequestDetails.Update(detailEntity);
        //        await Context.SaveChangesAsync();

        //        // 4. اعتماد التعديلات في قاعدة البيانات
        //        await transaction.CommitAsync();

        //        //model.ServiceRequestId = detailEntity.ServiceRequestId;
        //        return model;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}
        //public async Task<ServiceRequestDetailmodel> UpdateService(ServiceRequestDetailmodel model)
        //{
        //    if (model == null)
        //        throw new ArgumentNullException(nameof(model));
        //    if (model.AirlineId == null || model.AirlineId == 0)
        //    {
        //        var towerData = await Context.TowerData.FirstOrDefaultAsync(td => td.Id == model.TowerDataId);
        //        model.AirlineId = towerData?.AirLineId;
        //    }
        //    using var transaction = await Context.Database.BeginTransactionAsync();
        //    try
        //    {
        //        // 1. جلب سجل التفاصيل (Detail) من قاعدة البيانات للتأكد من وجوده
        //        var detailEntity = await Context.ServiceRequestDetails.FirstOrDefaultAsync(x => x.ServiceRequestId == model.Id);

        //        if (detailEntity == null)
        //            throw new KeyNotFoundException($"ServiceRequestDetail with Id {model.Id} was not found.");

        //        // 2. تحديث الجدول الأول (Master - ServiceRequest) يدوياً بدون AutoMapper
        //        var serviceRequestId = detailEntity.ServiceRequestId;
        //        if (serviceRequestId.HasValue)
        //        {
        //            var masterEntity = await Context.ServiceRequests
        //                .FirstOrDefaultAsync(x => x.Id == serviceRequestId.Value);

        //            if (masterEntity != null)
        //            {
        //                // تحديث الحقلين يدوياً
        //                masterEntity.TowerDataId = model.TowerDataId;
        //                masterEntity.AirlineId = model.AirlineId;

        //                Context.ServiceRequests.Update(masterEntity);
        //                await Context.SaveChangesAsync();
        //            }
        //        }

        //        // الاحتفاظ بقيمة المفتاح الأجنبي وتاريخ الطلب الأصلي قبل عمل Map
        //        var originalRequestId = detailEntity.ServiceRequestId;
        //        var originalRequestedAt = detailEntity.RequestedAt;

        //        // 3. تحديث الجدول الثاني (Detail - ServiceRequestDetail) باستخدام AutoMapper
        //        Mapper.Map(model, detailEntity);

        //        // ضمان عدم ضياع الربط أو التاريخ الأصلي في حال جاءت فارغة في الـ model
        //        detailEntity.ServiceRequestId = originalRequestId;
        //        detailEntity.RequestedAt = model.RequestedAt ?? originalRequestedAt;


        //        // تغيير RequestStatus تلقائياً بناءً على المرحلة الحالية (أو الاعتماد على القيمة القادمة من الـ model)
        //        if (!string.IsNullOrEmpty(detailEntity.ConfirmAgentBy))
        //        {
        //            detailEntity.RequestStatus = 3;
        //        }
        //        else if (!string.IsNullOrEmpty(detailEntity.AcceptedBy))
        //        {
        //            detailEntity.RequestStatus = 2;
        //        }
        //        else if (!string.IsNullOrEmpty(detailEntity.RequestedBy))
        //        {
        //            detailEntity.RequestStatus = 1;
        //        }


        //        Context.ServiceRequestDetails.Update(detailEntity);
        //        await Context.SaveChangesAsync();

        //        // 4. اعتماد التعديلات في قاعدة البيانات
        //        await transaction.CommitAsync();

        //        //model.ServiceRequestId = detailEntity.ServiceRequestId;
        //        return model;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}


        public async Task<ServiceRequestDetailmodel> UpdateService(ServiceRequestDetailmodel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            using var transaction = await Context.Database.BeginTransactionAsync();
            try
            {
                // 1. جلب سجل التفاصيل مباشرة باستخدام Id الخاص بـ ServiceRequestDetail
                var servicedetail = await Context.ServiceRequestDetails
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (servicedetail == null)
                    throw new KeyNotFoundException($"ServiceRequestDetail with Id {model.Id} was not found.");

                int? resolvedTowerDataId = null;
                int? resolvedAirlineId = null;

                // 2. تحديث الجدول الأب (ServiceRequest) دون اشتراط إرسال AirlineId من العميل
                if (servicedetail.ServiceRequestId.HasValue)
                {
                    var servicerequest = await Context.ServiceRequests
                        .FirstOrDefaultAsync(x => x.Id == servicedetail.ServiceRequestId.Value);

                    if (servicerequest != null)
                    {
                        // تحديد TowerDataId: إذا أُرسل رقم برج صحيح وموجود نستخدمه، وإلا نبقي على القيمة الحالية في الأب
                        if (model.TowerDataId.HasValue && model.TowerDataId.Value > 0)
                        {
                            var towerData = await Context.TowerData
                                .AsNoTracking()
                                .FirstOrDefaultAsync(td => td.Id == model.TowerDataId.Value);

                            if (towerData != null)
                            {
                                resolvedTowerDataId = towerData.Id;
                                resolvedAirlineId = towerData.AirLineId;
                                servicerequest.TowerDataId = towerData.Id;
                            }
                            else
                            {
                                resolvedTowerDataId = servicerequest.TowerDataId;
                            }
                        }
                        else
                        {
                            resolvedTowerDataId = servicerequest.TowerDataId;
                        }

                        // تحديد AirlineId تلقائياً:
                        // 1) من بيانات البرج إذا تم جلبها
                        // 2) وإلا من القيمة الموجودة مسبقاً في masterEntity
                        // 3) وإلا إذا أُرسلت قيمة صالحة (> 0) في model ولم يكن هناك برج
                        if (!resolvedAirlineId.HasValue && servicerequest.AirlineId.HasValue && servicerequest.AirlineId.Value > 0)
                        {
                            resolvedAirlineId = servicerequest.AirlineId.Value;
                        }
                        else if (!resolvedAirlineId.HasValue && model.AirlineId.HasValue && model.AirlineId.Value > 0)
                        {
                            var airlineExists = await Context.AirLines
                                .AsNoTracking()
                                .AnyAsync(a => a.Id == model.AirlineId.Value);

                            if (airlineExists)
                                resolvedAirlineId = model.AirlineId.Value;
                        }

                        servicerequest.AirlineId = resolvedAirlineId;

                        Context.ServiceRequests.Update(servicerequest);
                        await Context.SaveChangesAsync();
                    }
                }

                // الاحتفاظ بالقيم الأساسية قبل عملية Mapper.Map
                var originalId = servicedetail.Id;
                var originalServiceRequestId = servicedetail.ServiceRequestId;
                var originalRequestedAt = servicedetail.RequestedAt;

                // 3. تحديث سجل التفاصيل عبر AutoMapper
                Mapper.Map(model, servicedetail);

                // ضمان الحفاظ على المعرّف والربط وتاريخ الطلب الأصلي
                servicedetail.Id = originalId;
                servicedetail.ServiceRequestId = originalServiceRequestId;
                servicedetail.RequestedAt = model.RequestedAt ?? originalRequestedAt;

                // تحديث RequestStatus بناءً على المرحلة الحالية
                if (!string.IsNullOrEmpty(servicedetail.ConfirmAgentBy))
                {
                    servicedetail.RequestStatus = 3;
                }
                else if (!string.IsNullOrEmpty(servicedetail.AcceptedBy))
                {
                    servicedetail.RequestStatus = 2;
                }
                else if (!string.IsNullOrEmpty(servicedetail.RequestedBy))
                {
                    servicedetail.RequestStatus = 1;
                }

                Context.ServiceRequestDetails.Update(servicedetail);
                await Context.SaveChangesAsync();

                await transaction.CommitAsync();

                model.Id = servicedetail.Id;
                model.TowerDataId = resolvedTowerDataId;
                model.AirlineId = resolvedAirlineId;

                return model;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        public async Task<ServiceRequestDetailDomain> AcceptOfficer(confirmServiceDetailDomain model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var detailEntity = await Context.ServiceRequestDetails.Include(x => x.ServiceRequest).FirstOrDefaultAsync(x => x.Id == model.Id);

            if (detailEntity == null)
                throw new KeyNotFoundException($"ServiceRequestDetail with Id {model.Id} was not found.");

            // تحديث حقول القبول فقط
            detailEntity.AcceptedAt =  DateTime.Now;
            detailEntity.AcceptedBy = model.By;
            detailEntity.RequestStatus = 2; // 2 = تم القبول من الضابط

            Context.ServiceRequestDetails.Update(detailEntity);
            await Context.SaveChangesAsync();

            // تحويل الكيان المحدث إلى Domain وإرجاعه
            return Mapper.Map<ServiceRequestDetailDomain>(detailEntity);
        }

        public async Task<ServiceRequestDetailDomain> ConfirmAgent(confirmServiceDetailDomain model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var detailEntity = await Context.ServiceRequestDetails.Include(x => x.ServiceRequest).FirstOrDefaultAsync(x => x.Id == model.Id);

            if (detailEntity == null)
                throw new KeyNotFoundException($"ServiceRequestDetail with Id {model.Id} was not found.");

            // تحديث حقول تأكيد الوكيل فقط
            detailEntity.ConfirmAgentAt = DateTime.Now;
            detailEntity.ConfirmAgentBy = model.By;
            detailEntity.RequestStatus = 3; // 3 = تم التأكيد من الوكيل

            Context.ServiceRequestDetails.Update(detailEntity);
            await Context.SaveChangesAsync();

            // تحويل الكيان المحدث إلى Domain وإرجاعه
            return Mapper.Map<ServiceRequestDetailDomain>(detailEntity);
        }

        public async Task<ServiceRequestDetailDomain> CreatelServiceDetailList(int TowerDataId, List<ServiceRequestDetailmodelDomain> model)
        {
            if (model == null || !model.Any())
                throw new ArgumentNullException(nameof(model), "قائمة التفاصيل لا يمكن أن تكون فارغة.");

            // جلب بيانات البرج للحصول على AirlineId
            var towerData = await Context.TowerData.FirstOrDefaultAsync(td => td.Id == TowerDataId);
            if (towerData == null)
                throw new Exception($"لا توجد بيانات برج مرتبطة بالمعرف {TowerDataId}");

            using var transaction = await Context.Database.BeginTransactionAsync();
            try
            {
                // 1. تعبئة جدول الأب يدوياً بدون AutoMapper
                var masterEntity = new ServiceRequest
                {
                    TowerDataId = TowerDataId,
                    AirlineId = towerData.AirLineId
                };

                await Context.ServiceRequests.AddAsync(masterEntity);
                await Context.SaveChangesAsync(); // هنا يتم توليد الـ Id الخاص بـ ServiceRequest

                // 2. استخدام AutoMapper لتحويل القائمة إلى كيانات التفاصيل
                var detailEntities = Mapper.Map<List<ServiceRequestDetail>>(model);

                foreach (var detail in detailEntities)
                {
                    detail.ServiceRequestId = masterEntity.Id; // ربط المفتاح الأجنبي
                    detail.RequestedAt ??= DateTime.UtcNow;    // تعيين التاريخ الحالي إذا كان فارغاً
                    detail.RequestStatus = 1;                  // تعيين الحالة الافتراضية
                }

                // إضافة جميع التفاصيل دفعة واحدة لتحسين الأداء
                await Context.ServiceRequestDetails.AddRangeAsync(detailEntities);
                await Context.SaveChangesAsync();

                await transaction.CommitAsync();

                // تحويل أول عنصر تم حفظه لإرجاعه (بما أن الدالة ترجع عنصراً واحداً من نوع ServiceRequestDetailDomain)
                var result = Mapper.Map<ServiceRequestDetailDomain>(detailEntities.First());
                result.TowerDataId = TowerDataId;
                result.AirlineId = towerData.AirLineId;

                return result;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        //public async Task<ServiceRequestDetailDomain> UpdateServiceDetailList(int TowerDataId, List<ServiceRequestDetailmodelDomain> model)
        //{
        //    if (model == null || !model.Any())
        //        throw new ArgumentNullException(nameof(model));

        //    var towerData = await Context.TowerData.FirstOrDefaultAsync(td => td.Id == TowerDataId);
        //    var airlineId = towerData?.AirLineId;

        //    using var transaction = await Context.Database.BeginTransactionAsync();
        //    try
        //    {
        //        var updatedEntities = new List<ServiceRequestDetail>();
        //        int? serviceRequestId = null;

        //        // 1. المرور على العناصر وتحديثها واحداً تلو الآخر لتجنب مشكلة Contains مع SQL Server
        //        foreach (var itemModel in model)
        //        {
        //            var detailEntity = await Context.ServiceRequestDetails
        //                .FirstOrDefaultAsync(x => x.Id == itemModel.Id);

        //            if (detailEntity == null)
        //                throw new KeyNotFoundException($"ServiceRequestDetail with Id {itemModel.Id} was not found.");

        //            serviceRequestId ??= detailEntity.ServiceRequestId;

        //            var originalRequestId = detailEntity.ServiceRequestId;
        //            var originalRequestedAt = detailEntity.RequestedAt;

        //            Mapper.Map(itemModel, detailEntity);

        //            detailEntity.ServiceRequestId = originalRequestId;
        //            detailEntity.RequestedAt = itemModel.RequestedAt ?? originalRequestedAt;

        //            if (!string.IsNullOrEmpty(detailEntity.ConfirmAgentBy))
        //                detailEntity.RequestStatus = 3;
        //            else if (!string.IsNullOrEmpty(detailEntity.AcceptedBy))
        //                detailEntity.RequestStatus = 2;
        //            else if (!string.IsNullOrEmpty(detailEntity.RequestedBy))
        //                detailEntity.RequestStatus = 1;

        //            Context.ServiceRequestDetails.Update(detailEntity);
        //            updatedEntities.Add(detailEntity);
        //        }

        //        // 2. تحديث جدول الأب (ServiceRequest) مرة واحدة
        //        if (serviceRequestId.HasValue)
        //        {
        //            var masterEntity = await Context.ServiceRequests
        //                .FirstOrDefaultAsync(x => x.Id == serviceRequestId.Value);

        //            if (masterEntity != null)
        //            {
        //                masterEntity.TowerDataId = TowerDataId;
        //                masterEntity.AirlineId = airlineId;
        //                Context.ServiceRequests.Update(masterEntity);
        //            }
        //        }

        //        await Context.SaveChangesAsync();
        //        await transaction.CommitAsync();

        //        var result = Mapper.Map<ServiceRequestDetailDomain>(updatedEntities.First());
        //        result.TowerDataId = TowerDataId;
        //        result.AirlineId = airlineId;

        //        return result;
        //    }
        //    catch (Exception)
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}


        public async Task<ServiceRequestDetailDomain> UpdateServiceDetailList(int TowerDataId, List<ServiceRequestDetailmodelDomain> model)
        {
            if (model == null || !model.Any())
                throw new ArgumentNullException(nameof(model));

            var towerData = await Context.TowerData.FirstOrDefaultAsync(td => td.Id == TowerDataId);
            var airlineId = towerData?.AirLineId;

            using var transaction = await Context.Database.BeginTransactionAsync();
            try
            {
                // 1. جلب سجل الأب (ServiceRequest) عن طريق TowerDataId كما طلبت
                var masterEntity = await Context.ServiceRequests
                    .Where(x => x.TowerDataId == TowerDataId)
                    .FirstOrDefaultAsync();

                if (masterEntity == null)
                    throw new KeyNotFoundException($"ServiceRequest with TowerDataId {TowerDataId} was not found.");

                int serviceRequestId = masterEntity.Id;

                // 2. حذف جميع التفاصيل القديمة المرتبطة بـ ServiceRequestId
                var oldDetails = await Context.ServiceRequestDetails
                    .Where(x => x.ServiceRequestId == serviceRequestId)
                    .ToListAsync();

                if (oldDetails.Any())
                {
                    Context.ServiceRequestDetails.RemoveRange(oldDetails);
                }

                // 3. تجهيز وإضافة التفاصيل الجديدة
                var newEntities = new List<ServiceRequestDetail>();

                foreach (var itemModel in model)
                {
                    var newDetailEntity = Mapper.Map<ServiceRequestDetail>(itemModel);

                    // تصفير الـ Id ليتم إدخاله كسجل جديد في قاعدة البيانات
                    newDetailEntity.Id = 0;
                    newDetailEntity.ServiceRequestId = serviceRequestId;
                    newDetailEntity.RequestedAt = itemModel.RequestedAt ?? DateTime.Now;

                    if (!string.IsNullOrEmpty(newDetailEntity.ConfirmAgentBy))
                        newDetailEntity.RequestStatus = 3;
                    else if (!string.IsNullOrEmpty(newDetailEntity.AcceptedBy))
                        newDetailEntity.RequestStatus = 2;
                    else if (!string.IsNullOrEmpty(newDetailEntity.RequestedBy))
                        newDetailEntity.RequestStatus = 1;

                    newEntities.Add(newDetailEntity);
                }

                await Context.ServiceRequestDetails.AddRangeAsync(newEntities);

                // 4. تحديث بيانات الأب (ServiceRequest) مباشرة لأننا جلبناه مسبقاً
                masterEntity.TowerDataId = TowerDataId;
                masterEntity.AirlineId = airlineId;
                Context.ServiceRequests.Update(masterEntity);

                // 5. حفظ جميع التغييرات واعتماد الـ Transaction
                await Context.SaveChangesAsync();
                await transaction.CommitAsync();

                var result = Mapper.Map<ServiceRequestDetailDomain>(newEntities.First());
                result.TowerDataId = TowerDataId;
                result.AirlineId = airlineId;

                return result;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<ServiceRequestDetailDomain>> GetIServiceDetail(int? TowerId)
        {
           //تم التحسين ب gemini
            var rows = await (
                from serviceType in Context.ServiceTypes.AsNoTracking()
                join detail in Context.ServiceRequestDetails
                    .AsNoTracking()
                    .Include(d => d.ServiceRequest)
                    .Where(d =>
                        TowerId.HasValue &&
                        d.ServiceRequest != null &&
                        d.ServiceRequest.TowerDataId == TowerId.Value)
                    on serviceType.Id equals detail.ServiceTypeId into detailsGroup
                from detail in detailsGroup.DefaultIfEmpty()
                select new
                {
                    ServiceType = serviceType,
                    Detail = detail
                }
            ).ToListAsync();

            var domainRows = rows.Select(r =>
            {
                var serviceTypeDomain = Mapper.Map<ServiceTypeDomain>(r.ServiceType);
                var detailDomain = r.Detail != null
                    ? Mapper.Map<ServiceRequestDetailDomain>(r.Detail)
                    : new ServiceRequestDetailDomain();

                detailDomain.ServiceTypeId = serviceTypeDomain.Id;
                detailDomain.ServiceType = serviceTypeDomain;

                return new ServiceRequestDetailWithTypeDomain
                {
                    Detail = detailDomain
                };
            }).ToList();

            return Mapper.Map<List<ServiceRequestDetailDomain>>(domainRows);
        }

       public async Task<bool> IsUniqueObject(ServiceRequestDetailmodel model)
{
    if (model?.TowerDataId == null || model.TowerDataId <= 0 || model.ServiceTypeId == null)
        return true;

    var serviceRequestId = await Context.ServiceRequests
        .Where(sr => sr.TowerDataId == model.TowerDataId)
        .Select(sr => (int?)sr.Id)
        .FirstOrDefaultAsync();

    if (serviceRequestId == null)
        return false;

    var isUnique = await Context.ServiceRequestDetails
        .AnyAsync(d => d.ServiceRequestId == serviceRequestId
                    && d.ServiceTypeId == model.ServiceTypeId
                    && d.Id != model.Id);

    return isUnique;
}
    }
}
