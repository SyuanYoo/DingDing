using Dapper;

namespace DingDing.Infrastructure.Data;

/// <summary>
/// 設定 Dapper 欄位對應（PostgreSQL snake_case → C# PascalCase）
/// </summary>
public static class DapperConfig
{
    public static void Configure()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
    }
}
