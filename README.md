# 微信公众号新闻自动抓取系统（NewsRSS）

本项目提供一个**模块化**的微信公众号新闻自动抓取系统骨架，技术栈优先：

- 后端：.NET 10（当前以可迁移到 .NET 10 的 ASP.NET Core 最小 API + 分层结构实现）
- 管理端：Vue 3 + Element Plus（兼容 Element UI 设计风格）
- 数据库：SQL Server
- 抓取引擎：Playwright（Node Worker），清洗算法预留 Readability/newspaper3k 适配

> ⚠️ 合规提示：请仅抓取有授权或公开允许的数据，尊重 robots.txt、服务条款与频率限制。

## 模块划分

1. 配置管理模块：公众号配置 CRUD、抓取策略管理
2. 数据采集模块：调度触发、Playwright 抓取列表与详情
3. 内容处理与去重模块：URL Bloom Filter + SimHash 相似去重
4. 数据存储模块：SQL Server 结构化存储
5. 调度与监控模块：定时任务、日志、任务状态监控

## 每日抓取流程

定时任务触发 -> 读取公众号配置 -> Playwright 模拟访问 -> 获取文章列表 -> 加载文章详情 -> 下载文本 -> 内容提取与清洗 -> 相似度去重 -> 结构化存储。

## 目录结构

- `backend/NewsRss.Api`：后端 API 与业务服务
- `frontend/admin-ui`：Vue + Element 管理端
- `crawler/playwright-worker`：Playwright 抓取 Worker
- `database/sqlserver`：建表 SQL 与索引脚本

## 下一步建议

- 接入真实 SQL Server 与 EF Core Migrations
- 引入 Quartz.NET/Hangfire 调度
- Playwright Worker 与 API 用消息队列（RabbitMQ/Azure Service Bus）解耦
- 增加 Prometheus + Grafana 监控
