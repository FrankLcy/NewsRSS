using System.Collections.Concurrent;

namespace NewsRss.Api.Services;

public interface IWechatSourceService
{
    IEnumerable<WechatSource> GetAll();
    WechatSource Create(WechatSourceDto dto);
    IResult Update(Guid id, WechatSourceDto dto);
    IResult Delete(Guid id);
}

public class InMemoryWechatSourceService : IWechatSourceService
{
    private readonly ConcurrentDictionary<Guid, WechatSource> _store = new();

    public IEnumerable<WechatSource> GetAll() => _store.Values.OrderBy(x => x.Name);

    public WechatSource Create(WechatSourceDto dto)
    {
        var model = new WechatSource(Guid.NewGuid(), dto.Name, dto.WechatId, dto.IsEnabled, dto.Weight, DateTime.UtcNow, DateTime.UtcNow);
        _store.TryAdd(model.Id, model);
        return model;
    }

    public IResult Update(Guid id, WechatSourceDto dto)
    {
        if (!_store.TryGetValue(id, out var existing)) return Results.NotFound();
        var updated = existing with { Name = dto.Name, WechatId = dto.WechatId, IsEnabled = dto.IsEnabled, Weight = dto.Weight, UpdatedDate = DateTime.UtcNow };
        _store[id] = updated;
        return Results.Ok(updated);
    }

    public IResult Delete(Guid id)
    {
        return _store.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound();
    }
}

public record WechatSource(Guid Id, string Name, string WechatId, bool IsEnabled, int Weight, DateTime CreatedDate, DateTime UpdatedDate);
