﻿using Microsoft.EntityFrameworkCore;
using OgretmenPerformansTakip.Components;
using OgretmenPerformansTakip.Data;
using OgretmenPerformansTakip.Models;
using Providers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using OgretmenPerformansTakip.Components.Account;
using QuestPDF.Infrastructure;
using System.IO;
using System.Text.RegularExpressions;

QuestPDF.Settings.License = LicenseType.Community;
var builder = WebApplication.CreateBuilder(args);

// --- BAĞLANTI AYARLARI ---
// Docker ise "db", Local ise "localhost" ayarını otomatik alır.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<OgretmenContext>(options =>
    options.UseSqlServer(connectionString));

// --- Identity ve Diğer Servisler (AYNEN KALIYOR) ---
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<IdentityUserAccessor>();
builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
})
    .AddIdentityCookies();

builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 3;
})
    .AddRoles<IdentityRole>() // MADDE 18: Rol Servisini Ekledik
    .AddEntityFrameworkStores<OgretmenContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IEmailSender<IdentityUser>, IdentityNoOpEmailSender>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<TeacherProvider>();
builder.Services.AddScoped<PerformanceCriterionProvider>();
builder.Services.AddScoped<PerformanceProvider>();
builder.Services.AddScoped<ReportProvider>();
builder.Services.AddScoped<LoggerProvider>();

// MADDE 19c: FileLogger (Dosyaya Loglama) Entegrasyonu
var logFilePath = Path.Combine(builder.Environment.ContentRootPath, "app_logs.txt");
builder.Logging.AddProvider(new FileLoggerProvider(logFilePath));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllers();

var app = builder.Build();

// --- OTOMATİK MIGRATION (DÜZELTİLMİŞ HALİ) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var context = services.GetRequiredService<OgretmenContext>();

        logger.LogInformation("Veritabanı migration işlemi başlatılıyor...");

        // DÜZELTME: CanConnect kontrolünü kaldırdık. 
        // Direkt Migrate yapıyoruz ki veritabanı yoksa OLUŞTURSUN.
        int retryCount = 0;
        bool done = false;

        while (retryCount < 5 && !done)
        {
            try
            {
                context.Database.Migrate(); // Bu komut DB yoksa oluşturur!
                logger.LogInformation("Veritabanı başarıyla oluşturuldu/güncellendi!");

                // --- EKLENEN KISIM: SQL Script Dosyasını Çalıştır ---
                // Bu kısım DbSetupScripts.sql dosyasını okur ve SP/Trigger'ları oluşturur.
                var scriptPath = Path.Combine(app.Environment.ContentRootPath, "DbSetupScripts.sql");
                if (File.Exists(scriptPath))
                {
                    var scriptContent = File.ReadAllText(scriptPath);
                    // "GO" komutlarını ayır (EF Core ExecuteSqlRaw "GO"yu tanımaz)
                    var commands = Regex.Split(scriptContent, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                    foreach (var command in commands)
                    {
                        if (!string.IsNullOrWhiteSpace(command))
                        {
                            try
                            {
                                context.Database.ExecuteSqlRaw(command);
                            }
                            catch (Exception dbEx) { logger.LogWarning($"Script çalıştırılırken uyarı (önemsiz olabilir): {dbEx.Message}"); }
                        }
                    }
                    logger.LogInformation("SQL Scriptleri (SP, Trigger) başarıyla çalıştırıldı.");
                }

                // --- MADDE 18: OTOMATİK ROL OLUŞTURMA (SEEDING) ---
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                string[] roleNames = { "Admin", "User" };
                foreach (var roleName in roleNames)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }

                // --- ADMIN KULLANICI ATAMA ---
                var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
                var adminEmail = "berkeceylan297@gmail.com";
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser != null)
                {
                    if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                    {
                        await userManager.AddToRoleAsync(adminUser, "Admin");
                        logger.LogInformation($"Admin yetkisi verildi: {adminEmail}");
                    }
                }
                // ----------------------------------------------------

                done = true;
            }
            catch (Exception ex)
            {
                // Eğer hata alırsak (SQL Server henüz uyanmadıysa) bekleyip tekrar deneriz.
                logger.LogWarning($"Veritabanına bağlanılamadı, tekrar deneniyor... ({retryCount + 1}/5) Hata: {ex.Message}");
                System.Threading.Thread.Sleep(5000);
                retryCount++;
            }
        }

        if (!done) logger.LogError("Veritabanı oluşturulamadı!");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Kritik hata: Migration işlemi yapılamadı.");
    }
}
// --------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

var supportedCultures = new[] { "tr-TR", "en-US" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("tr-TR")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);
app.UseAntiforgery();

app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

app.Run();