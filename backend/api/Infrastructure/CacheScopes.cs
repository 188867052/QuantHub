namespace QuantHub.Api.Infrastructure;

/// <summary>缓存作用域：按版本号整组失效，写操作只递增版本号，不必枚举删除缓存键。</summary>
public static class CacheScopes
{
    /// <summary>数据 API（/api/data/{key}/records）查询结果；同步任务成功后整体失效。</summary>
    public const string Data = "data";
}
