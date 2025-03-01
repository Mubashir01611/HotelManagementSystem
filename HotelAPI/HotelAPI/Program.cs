using System.Text.Json.Serialization;
using HotelAPI.Controllers;
using HotelAPI.DBC;
using HotelAPI.Extensions;
using HotelAPI.IRepository.Base;
using HotelAPI.IRepository.Booking;
using HotelAPI.IRepository.Complaint;
using HotelAPI.IRepository.Employee;
using HotelAPI.IRepository.Payment;
using HotelAPI.IRepository.Review;
using HotelAPI.IRepository.Room;
using HotelAPI.IRepository.User;
using HotelAPI.Mapper;
using HotelAPI.Repository.Base;
using HotelAPI.Repository.Booking;
using HotelAPI.Repository.Complaint;
using HotelAPI.Repository.Employee;
using HotelAPI.Repository.Payment;
using HotelAPI.Repository.Review;
using HotelAPI.Repository.Room;
using HotelAPI.Repository.User;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();
// Add services to the container.
builder.Services.AddControllers()
   .AddJsonOptions(options =>
   {
       options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
   });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DataContext>( 
                x => x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
    );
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

//app.MapUserEndpoints();

app.Run();
