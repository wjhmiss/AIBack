
using SAA.NET.Core;
using SqlSugar;
using System.Configuration;
using Yitter.IdGenerator;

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

            

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseAuthorization();

            //缓存
            builder.Services.AddCache();
            
            // 初始化数据库连接池
            builder.Services.AddSqlSugar();

            // 雪花Id
            var snowIdOptions = new SnowIdOptions();
            configuration?.GetSection("SnowId").Bind(snowIdOptions);
            YitIdHelper.SetIdGenerator(snowIdOptions);
            //end

            app.Run();
        }
        

    }


}
