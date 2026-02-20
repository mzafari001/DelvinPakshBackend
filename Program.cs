using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DelvinPakhshBackend.Dbcontextes;
using DelvinPakhshBackend.DTOs.Auth;
using DelvinPakhshBackend.DTOs.Common;
using DelvinPakhshBackend.DTOs.Products;
using DelvinPakhshBackend.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors();
builder.Services.AddDbContext<DelvinDB>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "delvin.pakhsh.ir",
        ValidAudience = "delvin.pakhsh.ir",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("fddddddddgffffffffffjhhiyiu****ly5fdfrd$hgfjgtf5KGjghjfjfjhjyjrtyytyyy"))
    };
});

builder.Services.AddAuthorization();
var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();


}
app.UseCors(policy =>
{
    policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin();
});
app.UseHttpsRedirection();

app.MapGet("api/v1/public/products/list", async ([FromServices] DelvinDB db) =>

{

    var result = await db.Products.Select(p => new ProductListDto
    {
        Id = p.Guid,
        Name = p.Name,
        Price = p.Price,
        Description = p.Description,
        ImageUrl = p.ImageUrl

    }).ToListAsync();
    return result;
});


app.MapGet("api/v1/products/list", async ([FromServices] DelvinDB db) =>

{

    var result = await db.Products.Select(p => new ProductListDto
    {
        Id = p.Guid,
        Name = p.Name,
        Price = p.Price,
        Description = p.Description,
        ImageUrl = p.ImageUrl

    }).ToListAsync();
    return result;
}).RequireAuthorization();


app.MapPost("api/v1/products/create", async (
    [FromServices] DelvinDB db,
    [FromBody] ProductAddDto productAddDto) =>

{
    var product = new Product
    {
        Name = !string.IsNullOrEmpty(productAddDto.Name) ? productAddDto.Name : "بی عنوان",

        Price = productAddDto.Price,
        Description = productAddDto.Description,
        ImageUrl = productAddDto.Description

    };
    await db.Products.AddAsync(product);
    await db.SaveChangesAsync();
    return new CommandResultDto
    {
        Message = "found",
        Successfull = true
    };
}).RequireAuthorization();
app.MapPut("api/v1/products/update/{guid}", async (
    [FromServices] DelvinDB db,
    [FromRoute] string guid,
    [FromBody] ProductUpdateDto productUpdateDto) =>

{
    var p = await db.Products.FirstOrDefaultAsync(m => m.Guid == guid);
    if (p == null)
    // var p = db.Products.Find(id);
    // if (p == null)
    {
        return new CommandResultDto
        {
            Message = " not found",
            Successfull = false
        };
    }
    p.Name = productUpdateDto.Name ?? "بی نام";
    p.Price = productUpdateDto.Price;
    p.Description = productUpdateDto.Description;
    p.ImageUrl = productUpdateDto.ImageUrl;
    await db.SaveChangesAsync();
    return new CommandResultDto
    {
        Message = "  found",
        Successfull = true
    };
}).RequireAuthorization();
app.MapDelete("api/v1/products/remove/{guid}", async (
    [FromServices] DelvinDB db,
    [FromRoute] string guid) =>

{

    var product = await db.Products.FirstOrDefaultAsync(m => m.Guid == guid);
    if (product == null)
    {
        return new CommandResultDto
        {
            Message = " not found",
            Successfull = false
        };
    }
    db.Products.Remove(product);
    await db.SaveChangesAsync();
    return new CommandResultDto
    {
        Message = "  found",
        Successfull = true
    };

}).RequireAuthorization();
app.MapPost("api/v1/auth/login", async Task<LoginResultDto> ([FromServices] DelvinDB db, [FromBody] LoginDto dto) =>
        {
            if (!await db.Admins.AnyAsync())

            {
                await db.Admins.AddAsync(new Admin
                {
                    Username = "admin",
                    Password = "admin",
                    Fullname = "modir"
                });
                //سیلد کردن جدول ادمین
                await db.SaveChangesAsync();


            }

            var admin = await db.Admins.FirstOrDefaultAsync(m => m.Username == dto.Username && m.Password == dto.Password);
            if (admin != null)
            {
                var claims = new[]
                {
                    // new Claim(JwtRegisteredClaimNames.Sub, username),
                    // new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    //داده حساس نباید تو کلیم باشه 
                    new Claim("guid",admin.Guid),
                    new Claim("fullname",admin.Fullname??"بی نام")
                    };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("fddddddddgffffffffffjhhiyiu****ly5fdfrd$hgfjgtf5KGjghjfjfjhjyjrtyytyyy"));

                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);


                var token = new JwtSecurityToken(
                    //kare in object token sazie
                    issuer: "delvin.pakhsh.ir",
                    audience: "delvin.pakhsh.ir",
                    claims: claims,
                    expires: DateTime.Now.AddMonths(6),
                    signingCredentials: creds);
                var tokenstring = new JwtSecurityTokenHandler().WriteToken(token);

                return new LoginResultDto
                {
                    Token = tokenstring,
                    Successfull = true

                };
            }
            return new LoginResultDto
            {

                Successfull = false,
                Message = "نام کاربری اشتباه"

            };
        });

app.Run();


