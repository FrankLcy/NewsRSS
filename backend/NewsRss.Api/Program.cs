using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NewsRss.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IWechatSourceService, InMemoryWechatSourceService>();
builder.Services.AddSingleton<IHarvestPipeline, HarvestPipeline>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/wechat-sources", (IWechatSourceService service) => service.GetAll());
app.MapPost("/api/wechat-sources", (WechatSourceDto dto, IWechatSourceService service) => service.Create(dto));
app.MapPut("/api/wechat-sources/{id:guid}", (Guid id, WechatSourceDto dto, IWechatSourceService service) => service.Update(id, dto));
app.MapDelete("/api/wechat-sources/{id:guid}", (Guid id, IWechatSourceService service) => service.Delete(id));

app.MapPost("/api/pipeline/run-daily", (IHarvestPipeline pipeline) => pipeline.RunDaily());

app.Run();

public record WechatSourceDto(string Name, string WechatId, bool IsEnabled, int Weight);
