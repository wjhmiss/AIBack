// 
//

//
// 
//
// 
// 

using entity;
using SqlSugar;

namespace service;

/// <summary>
/// 系统差异日志服务
/// </summary>
public class SysLogDiffService  
{
    private readonly ISqlSugarClient _db;

    public SysLogDiffService(ISqlSugarClient db)
    {
        _db = db;
    }
    /// <summary>
    /// 获取差异日志列表
    /// </summary>
    /// <returns></returns>
    public async Task<List<SysLogDiff>> GetAll()
    {
        return await _db.AsTenant().QueryableWithAttr<SysLogDiff>().ToListAsync();
    }
}