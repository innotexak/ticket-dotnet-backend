using Microsoft.IdentityModel.Tokens;
using System.Text;
using TeiTicket.TicketManagement.Application;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Features.Auth.Command;
using TeiTicket.TicketManagement.Infrastructure;
using TeiTicket.TicketManagement.Persistence;

var builder = WebApplication.CreateBuilder(args);


//Application layer
builder.Services.AddApplicationServices();

//Persistence layer
builder.Services.AddPersistenceServices(builder.Configuration);

//Infrastructure layer
builder.Services.AddInfrastuctureServices(builder.Configuration);

//CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("Open", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});


builder.Services.AddAuthentication("Bearer")
.AddJwtBearer("Bearer", options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
            )
    };
});

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "TeiTicket API V1"));
}
else
{
    app.UseExceptionHandler("/Error");
}


app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Open");

app.MapControllers();
app.MapGet("/", () => new
{
    Message = "Tei Ticket Management System",

});


app.Run();
