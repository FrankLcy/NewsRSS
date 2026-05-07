namespace NewsRss.Api.Services;

public interface IHarvestPipeline
{
    object RunDaily();
}

public class HarvestPipeline : IHarvestPipeline
{
    public object RunDaily()
    {
        // 实际生产中应由调度系统触发，并通过消息队列调用 Playwright Worker。
        var steps = new[]
        {
            "定时任务触发",
            "读取公众号配置",
            "Playwright模拟访问",
            "获取文章列表",
            "加载文章详情",
            "下载文本",
            "内容提取与清洗",
            "相似度去重",
            "结构化存储"
        };

        return new
        {
            Date = DateTime.UtcNow.Date,
            Status = "DryRun",
            Steps = steps
        };
    }
}
