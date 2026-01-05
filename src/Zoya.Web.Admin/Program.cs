using Avvr.Kappusta.Zoya.Application;
using Avvr.Kappusta.Zoya.Domain;
using Avvr.Kappusta.Zoya.Infrastructure.Persistence;
using Avvr.Kappusta.Zoya.Web.Admin.Data;
using Avvr.Kappusta.Zoya.Web.Admin.DependencyInjection;
using Serilog;
using StackExchange.Redis;

try
{
    var builder = WebApplication.CreateBuilder();
    builder.AddSerilog();
    builder.Configuration.SetBasePath(AppContext.BaseDirectory)
           .AddJsonFile("appsettings.json", optional: false)
           .AddJsonFile("appsettings.Development.json", optional: true)
           .AddEnvironmentVariables()
           .Build();
    builder.Services.AddApplication();
    builder.Services.AddRazorPages();
    builder.Services.AddServerSideBlazor();
    builder.Services.AddScoped<AccountService>();
    builder.Services.AddSingleton(_ =>
    {
        var muxer = ConnectionMultiplexer.Connect("localhost:6379");
        var db    = muxer.GetDatabase();
        return new CachedAccountRepository(db);
    });
    builder.Services.AddScoped<IAccountRepository, AccountRepository>();
    builder.Services.RegisterMapsterConfiguration();

    builder.Services.ConfigureCors();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
        app.UseDeveloperExceptionPage();
    else
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();

    app.UseStaticFiles();

    app.UseRouting();

    app.MapBlazorHub();
    app.MapFallbackToPage("/_Host");

    await app.RunAsync();
}
catch (Exception e)
{
    Log.Fatal(e, "Zoya Web Admin terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}