using FluentValidation;
using Microsoft.EntityFrameworkCore;
using CQRS.Common.Behaviors;
using CQRS.Common.Middleware;
using CQRS.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Controller & Views যোগ করা
builder.Services.AddControllersWithViews();

// 2. Microsoft SQL Server (LocalDB) ডাটাবেজ কনফিগারেশন
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3. FluentValidation রেজিস্টার করা
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// 4. MediatR কনফিগারেশন + Logging ও Validation Pipeline Behaviors যুক্ত করা
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));    // পারফরম্যান্স ও ডায়াগনস্টিক লগিং পাইপলাইন
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>)); // স্বয়ংক্রিয় ইনপুট ভ্যালিডেশন পাইপলাইন
});

// 5. Swagger / OpenAPI ডকুমেন্টেশন ও টেস্টিং টুল
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "CQRS & MediatR CRUD Demo API (LocalDB)", Version = "v1" });
});

var app = builder.Build();

// 6. গ্লোবাল এক্সেপশন ও ভ্যালিডেশন মিডলওয়্যার (API এর জন্য)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 7. LocalDB-তে ডাটাবেজ নিশ্চিত করা ও সিড ডাটা লোড করা
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// HTTP request pipeline কনফিগারেশন
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CQRS Demo API v1");
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Controllers ম্যাপিং
app.MapControllers();

// ডিফল্ট রুট হিসেবে ProductController/Index সেট করা হলো
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
