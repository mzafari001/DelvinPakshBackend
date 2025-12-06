var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();




app.MapGet("/api/v1/products/list", () =>

{
    return " list";
});
app.MapPost("/api/v1/products/create", () =>

{
    return " create";
});
app.MapPut("/api/v1/products/update", () =>

{
    return " update";
});
app.MapDelete("/api/v1/products/remove", () =>

{
    return " remove";
});



app.Run();


