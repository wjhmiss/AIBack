using SAA.NET.Core;
using SqlSugar;
using System.Configuration;
using Yitter.IdGenerator;
using service;
using entity;
using Scalar.AspNetCore;

namespace backend
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Services.BuildServiceProvider().GetService<IConfiguration>();
            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // 添加缓存
            builder.Services.AddCache();
            
            // 初始化数据库连接池
            builder.Services.AddSqlSugar();

            // 注册SysLogDiffService服务
            builder.Services.AddScoped<SysLogDiffService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                // 添加Scalar UI中间件
                app.MapScalarApiReference();
            }

            app.UseAuthorization();

            // 雪花Id
            var snowIdOptions = new SnowIdOptions();
            configuration?.GetSection("SnowId").Bind(snowIdOptions);
            YitIdHelper.SetIdGenerator(snowIdOptions);
            //end

            // 添加Minimal API端点
            app.MapGet("/SysLogDiff", async (SysLogDiffService sysLogDiffService) =>
            {
                var result = await sysLogDiffService.GetAll();
                return Results.Ok(result);
            });

            app.Run();
        }
        

    }


}