using ExceptionFiltersDemo.Filters;
using ExceptionFiltersDemo.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

/*
// if custom exception handling middleware is not used, you can the exception filter
builder.Services.AddControllers(options =>
{
    // Register the Exception Filter Globally
    options.Filters.Add<CustomExceptionFilter>();
})
.AddJsonOptions(options =>
{
    // Disable camelCase in JSON output, preserve property names as defined in C# classes
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});
*/

// if custom exception handling middleware is used, comment out the exception filter registration above
builder.Services.AddControllers()
.AddJsonOptions(options =>
{
    // Disable camelCase in JSON output, preserve property names as defined in C# classes
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Register the Custom Exception Handling Middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
