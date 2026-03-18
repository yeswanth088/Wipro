var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error.html");
}

app.UseHttpsRedirection();


app.Use(async (context, next) =>
{
    Console.WriteLine("Request Path: " + context.Request.Path);

    await next();

    Console.WriteLine("Response Status Code: " + context.Response.StatusCode);
});


app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Content-Security-Policy","default-src 'self';");

    await next();
});

app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

app.Run();