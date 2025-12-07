using System.Data.Common;
using DelvinPakhshBackend.Dbcontextes;
using DelvinPakhshBackend.DTOs.Common;
using DelvinPakhshBackend.DTOs.Products;
using DelvinPakhshBackend.Entities;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors();
builder.Services.AddDbContext<DelvinDB>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors(policy =>
{
    policy
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowAnyOrigin();
});
app.UseHttpsRedirection();




app.MapGet("api/v1/products/list", ([FromServices] DelvinDB db) =>

{

    return db.Products.Select(p => new ProductListDto
    //جدول بوکز رو به اسم بی در نظر میگیره
    //یعنی آی دی رو از جدول بوکز اصلا نخوندیم
    {
        Id = p.Guid,
        Name = p.Name,
        Price = p.Price,
        Description = p.Description,
        ImageUrl = p.ImageUrl

    }).ToList();
});
app.MapPost("api/v1/products/create", (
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
    db.Products.Add(product);
    db.SaveChanges();
    return new CommandResultDto
    {
        Message = "found",
        Successfull = true
    };
});
app.MapPut("api/v1/products/update/{guid}", (
    [FromServices] DelvinDB db,
    [FromRoute] string guid,
    [FromBody] ProductUpdateDto productUpdateDto) =>

{
    var p = db.Products.FirstOrDefault(m => m.Guid == guid);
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
    db.SaveChanges();
    return new CommandResultDto
    {
        Message = "  found",
        Successfull = true
    };
});
app.MapDelete("api/v1/products/remove/{guid}", (
    [FromServices] DelvinDB db,
    [FromRoute] string guid) =>

{

    var product = db.Products.FirstOrDefault(m => m.Guid == guid);
    if (product == null)
    {
        return new CommandResultDto
        {
            Message = " not found",
            Successfull = false
        };
    }
    db.Products.Remove(product);
    db.SaveChanges();
       return new CommandResultDto
    {
        Message = "  found",
        Successfull = true
    };

});



app.Run();


