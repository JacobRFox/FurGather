using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FurGather.Core.Data;
using FurGather.Core.Models;
using FurGather.Api.Dtos;
using FurGather.Core.Services.Storage;
using FurGather.Core.Services.Interfaces;
using FurGather.Core.Services;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthentication();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var blobConnection = builder.Configuration["Storage:ConnectionString"];
if(!string.IsNullOrEmpty(blobConnection)){
    var container = new BlobContainerClient(blobConnection, builder.Configuration["Storage:Container"] ?? "photos");
    builder.Services.AddSingleton<IPhotoStorage>(new AzureBlobPhotoStorage(container));
} else {
    var path = builder.Configuration["Storage:Path"] ?? Path.Combine(builder.Environment.ContentRootPath, "uploads");
    builder.Services.AddSingleton<IPhotoStorage>(new LocalPhotoStorage(path));
}

builder.Services.AddScoped<IEventsService, EventsService>();

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(builder.Configuration["DataProtection:KeysPath"] ?? "keys"));

var app = builder.Build();

if(app.Configuration.GetValue<bool>("MigrateOnStartup")){
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapIdentityApi<ApplicationUser>();

app.MapGroup("/api/auth").MapIdentityApi<ApplicationUser>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
