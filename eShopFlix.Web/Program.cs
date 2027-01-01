using eShopFlix.Web.HttpClients;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();


// Register the AuthServiceClient with HttpClient
builder.Services.AddHttpClient("HttpClient", client =>  
{
    client.BaseAddress = new Uri(builder.Configuration["ApigatewayAddress"]);
});


// Register the AuthServiceClient with dependency injection
// This code registers the AuthServiceClient class with the dependency injection container, allowing it to be injected into controllers or other services that require it.
// It uses the IHttpClientFactory to create an instance of HttpClient with the specified base address from the configuration.
builder.Services.AddScoped<AuthServiceClient>(provider =>
{
    var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient("HttpClient");
    return new AuthServiceClient(httpClient);
}); 

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
