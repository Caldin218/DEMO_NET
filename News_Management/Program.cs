
using Microsoft.EntityFrameworkCore;
using News_Management.Application.Features.Menus.Commands;
using News_Management.Application.Interfaces;
using News_Management.Domain.Entities;
using News_Management.Infrastructure.Persistence;
using News_Management.Infrastructure.Repositories;



////******************************
var builder = WebApplication.CreateBuilder(args);


//Đăng ký dịch vụ vào DI   container: use Database sql server
//hàm AddDbContext mặc định đăng ký với vòng đời Scoped.
builder.Services.AddDbContext<NewsManagementDbContext>(options =>
{
  options.UseSqlServer (builder.Configuration.GetConnectionString("DefaultConnection"));
}
);


//Đăng ký MediatR 
builder.Services.AddMediatR(cfg =>
{   
    cfg.RegisterServicesFromAssembly(typeof(CreateMenuHandler).Assembly);
});

//Repository đăng ký Dependency Injection : Ánh xạ Interface sang Class cụ thể để có thể Inject vào Controller/Service
builder.Services.AddScoped<IMenuRepository, MenuRepository>();



// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
