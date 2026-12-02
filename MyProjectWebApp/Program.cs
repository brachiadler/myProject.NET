
using DAL.Data;
using System;
using DAL;
using BL;
using BL.Mapping;
using Microsoft.EntityFrameworkCore;
namespace MyProjectWebApp
{
    using DAL;
    using BL;
    using Microsoft.EntityFrameworkCore;
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();
            builder.Services.AddAutoMapper(typeof(BorrowerProfile));
            builder.Services.AddDbContext<AppDbContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<BorrowerDAL>();
            builder.Services.AddScoped<BorrowerBL>();
            builder.Services.AddDbContext<AppDbContext>();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
