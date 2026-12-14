using Microsoft.EntityFrameworkCore;
using WorkOrders.API;
using WorkOrders.API.EndPoints;
using WorkOrders.Application;
using WorkOrders.Persistence;

var builder = WebApplication.CreateBuilder(args);

#region Add Services
builder.Services
    .AddApiServices(builder.Configuration)
    .AddApplicationServices()
    .AddPersistenceServices(builder.Configuration);
#endregion

var app = builder.Build();

#region Use Services

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<WorkOrdersDbContext>();
    await db.Database.MigrateAsync();
}

app.MapAllEndpoints();
#endregion

app.Run();