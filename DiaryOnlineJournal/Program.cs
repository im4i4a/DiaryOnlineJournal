using DiaryOnlineJournal.Data;
using DiaryOnlineJournal.Data.Repositories;
using DiaryOnlineJournal.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace DiaryOnlineJournal
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            //добавления контекста в сбборку
            builder.Services.AddDbContext<DiaryDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")), ServiceLifetime.Scoped);
            
            // подключение автомаппера
            var assembly = Assembly.GetAssembly(typeof(MappingProfile));
            builder.Services.AddAutoMapper(assembly);


            builder.Services.AddScoped<IDiaryRepository, DiaryRepository>();
            builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();


            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
         
            var app = builder.Build();

            // Configure the HTTP request pipeline.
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
