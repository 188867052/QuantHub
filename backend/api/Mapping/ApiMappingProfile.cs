using AutoMapper;
using QuantFold.Api.Controllers;
using QuantFold.Api.Models;
using QuantFold.Api.Services.Sync;

namespace QuantFold.Api.Mapping;

/// <summary>
/// 实体到接口 DTO 的集中映射配置。
/// 只收录字段一一对应的简单映射；带外部上下文（如运行状态、注册表、分组聚合）的
/// DTO 仍由各自的 Controller 组装，避免把业务逻辑塞进映射配置。
/// 构造参数为 positional record，按参数名与源属性名自动匹配；不一致处用 ForCtorParam 显式声明。
/// </summary>
public sealed class ApiMappingProfile : Profile
{
    public ApiMappingProfile()
    {
        CreateMap<ApiLog, ApiLogResponse>();

        CreateMap<Notification, NotificationResponse>();

        // 用户可见工单：字段同名，直接从实体投影。
        CreateMap<SupportTicket, SupportTicketResponse>();

        CreateMap<MarketRecord, MarketRecordDto>();

        CreateMap<SyncRunLog, SyncRunLogDto>();

        CreateMap<StockBasic, StockBasicDto>();

        CreateMap<DataApiQuota, DataApiQuotaDto>();

        CreateMap<SyncRun, SyncRunDto>()
            .ForCtorParam("JobKey", opt => opt.MapFrom(r => r.Job != null ? r.Job.JobKey : null))
            .ForCtorParam("JobDisplayName", opt => opt.MapFrom(r => r.Job != null ? r.Job.DisplayName : null))
            .ForCtorParam("Status", opt => opt.MapFrom(r => r.Status.ToString()))
            .ForCtorParam("TriggeredBy", opt => opt.MapFrom(r => r.TriggeredBy.ToString()));

        // 商品：Features/Detail/CreditCategories 是实体上的计算属性，名称与 DTO 参数一致。
        CreateMap<Offer, ProductDto>();

        // 系统变量：Value 需按 IsSecret 脱敏，IsConfigured 由原始值推导。
        CreateMap<SystemVariable, SystemVariableDto>()
            .ForCtorParam("VariableValue", opt => opt.MapFrom(
                v => v.IsSecret ? SystemVariableService.Mask(v.VariableValue) : v.VariableValue))
            .ForCtorParam("IsConfigured", opt => opt.MapFrom(
                v => !string.IsNullOrWhiteSpace(v.VariableValue)));
    }
}
