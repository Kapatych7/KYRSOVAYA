using EventService.Consumers;
using EventService.Models;
using EventService.Services;
using Jwt;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
// Добавляем MassTransit
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<EventTicketInfoUpdatedConsumer>();
    x.AddConsumer<TicketTypeCreatedConsumer>();
    x.AddConsumer<OrderCreatedConsumer>();
    x.AddConsumer<TicketPurchaseEmailConsumer>();
    x.AddConsumer<EventCacheUpdateConsumer>();
    x.AddConsumer<EventPopularityConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var config = builder.Configuration.GetSection("RabbitMQ");
        cfg.Host(config["Host"] ?? "localhost", "/", h =>
        {
            h.Username(config["Username"] ?? "guest");
            h.Password(config["Password"] ?? "guest");
        });

        cfg.ReceiveEndpoint("event-service-queue", e =>
        {
            e.ConfigureConsumer<EventTicketInfoUpdatedConsumer>(context);
            e.ConfigureConsumer<TicketTypeCreatedConsumer>(context);
            e.ConfigureConsumer<OrderCreatedConsumer>(context);
            e.ConfigureConsumer<TicketPurchaseEmailConsumer>(context);
            e.ConfigureConsumer<EventCacheUpdateConsumer>(context);
            e.ConfigureConsumer<EventPopularityConsumer>(context);
        });
    });
});
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<EventService.Services.IEventService, EventService.Services.EventService>();
builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtOptions.Issuer,
        ValidAudience = jwtOptions.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtOptions.Key)
        ),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Auth Service API",
        Version = "v1"
    });

    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT Authorization header using the Bearer scheme."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("bearer", document)] = []
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth Service V1");
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();