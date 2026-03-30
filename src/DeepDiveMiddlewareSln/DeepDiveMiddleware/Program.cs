var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//regular middleware # 1
app.Use( async (HttpContext context,RequestDelegate next) => 
{
    await context.Response.WriteAsync("Middleware number #1:before calling next\n");
    await next(context);
    await context.Response.WriteAsync("Middleware number #1:after calling next\n");
});


//regular middleware # 2
//app.Use(async (HttpContext context, RequestDelegate next) =>
//{
//    await context.Response.WriteAsync("Middleware number #2:before calling next\n");
//    //await next(context); //short circuit
//    await context.Response.WriteAsync("Middleware number #2:after calling next\n");
//});



// terminal middleware(it not gonna call next middleware)
app.Run( async context =>
{
    await context.Response.WriteAsync("terminal middleware\n");
});

//regular middleware # 3
app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware number #3:before calling next\n");
    await next(context);
    await context.Response.WriteAsync("Middleware number #3:after calling next\n");
});

app.Run();
