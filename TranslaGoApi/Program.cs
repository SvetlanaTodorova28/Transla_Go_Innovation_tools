using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.ML;
using TranslaGoApi.Data;
using TranslaGoApi.Entities;
using TranslaGoApi.Services;
using TranslaGoApi.Services.Background;
using TranslaGoApi.Services.Interfaces;
using TranslaGoModel.Model;

var builder = WebApplication.CreateBuilder(args);
DotNetEnv.Env.Load();
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("AZURE_SQL_CONNECTIONSTRING"));
});
builder.Services.AddIdentity<User, IdentityRole>(options => {
        //only for testing purposes
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 4;
        options.SignIn.RequireConfirmedEmail = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IClaimsService, ClaimsService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IFastApiSpeechService, FastApiSpeechService>();
builder.Services.AddScoped<IAzureKeyService, AzureKeyService>();
builder.Services.AddScoped<ITranslationFlowService, TranslationFlowService>();
builder.Services.AddScoped<IAzureTranslationService, AzureTranslationService>();
builder.Services.AddScoped<ILanguageSuggestionService, LanguageSuggestionService>();
builder.Services.AddScoped<ICoquiTtsService, CoquiTtsService>();
builder.Services.AddHostedService<AudioCleanupService>();

builder.Services.AddHttpClient("OpenCage", client =>
{
    client.BaseAddress = new Uri("https://api.opencagedata.com/");
});

builder.Services.AddHttpClient("RestCountries", client =>
{
    client.BaseAddress = new Uri("https://restcountries.com/");
});
builder.Services.AddHttpClient("AzureTranslator", client =>
{
    client.BaseAddress = new Uri("https://api.cognitive.microsofttranslator.com/");
});

//register own model
var modelPath = Path.Combine(builder.Environment.ContentRootPath, "..", "TranslaGoModel", "bin", "Debug", "net8.0", "model.zip");

builder.Services.AddPredictionEnginePool<LanguageData, LanguagePrediction>()
    .FromFile(modelPath, watchForChanges: true);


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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()){
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

/*
app.UseHttpsRedirection();
*/
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();