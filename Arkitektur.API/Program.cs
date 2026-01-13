using Arkitektur.Business.Extensions;
using Arkitektur.DataAccess.Extensions;
using Scalar.AspNetCore;
using FluentValidation;
using Arkitektur.Business.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddRepositories(builder.Configuration);
builder.Services.AddServicesExt(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();


var app = builder.Build();
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;

        await context.Response.WriteAsync(exception?.ToString() ?? "Unknown error");
    });
});


if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();            // 🔴 BU EKSİKTİ

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
