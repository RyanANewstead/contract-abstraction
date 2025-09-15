using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using AskAI.DAL.DatabaseContexts;
using AskAI.DAL.Entities;
using AskAI.DAL.Services;
using AskAI.WebApp;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<DatabaseContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<ProductTypeService>();
builder.Services.AddScoped<StatusService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<SettingService>();
builder.Services.AddScoped<EmailLogService>();
builder.Services.AddScoped<OrganisationService>();
builder.Services.AddScoped<NotificationTemplateService>();
builder.Services.AddScoped<LoginHistoryService>();
builder.Services.AddScoped<StripeProductService>();
builder.Services.AddScoped<StripeSubscriptionService>();
builder.Services.AddScoped<ConversationService>();
builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<AuditService>();
builder.Services.AddScoped<DeviceLoginRequestService>();
builder.Services.AddScoped<ContractService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 104857600; // Set the limit to 100 MB
});

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
});

// Configure Kestrel server options
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 104857600; // Set the limit to 100 MB
});

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
}
).AddEntityFrameworkStores<DatabaseContext>()
.AddDefaultTokenProviders()
.AddTokenProvider<AskAITokenProvider>("AppTokenProvider");


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else{
    app.UseDeveloperExceptionPage();

}

app.UseAuthentication();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<DatabaseCheckMiddleware>();

app.UseRouting();

app.UseAuthorization();

app.UseSession();
app.UseCors("AllowAll");

app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
});

app.Run();
