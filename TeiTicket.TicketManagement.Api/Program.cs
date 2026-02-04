using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using TeiTicket.TicketManagement.Application;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Features.Auth.Command;
using TeiTicket.TicketManagement.Infrastructure;
using TeiTicket.TicketManagement.Persistence;
using Microsoft.OpenApi.Models;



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

builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication("Bearer")
.AddJwtBearer("Bearer", options =>
{

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])
            )
    };
});

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TeiTicket API V1", Version = "v1" });

    // JWT Authentication
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' followed by your JWT token"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});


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



app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("Open");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => new
{
    Message = "Tei Ticket Management System",

});


app.Run();
