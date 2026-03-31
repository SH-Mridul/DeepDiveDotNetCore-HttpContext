var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//regular middleware # 1
app.Use( async (HttpContext context,RequestDelegate next) => 
{
    await context.Response.WriteAsync("Middleware number #1:before calling next\n");
    await next(context);
    await context.Response.WriteAsync("Middleware number #1:after calling next\n");
});


//we will use it when we want more complex filtering logic or conditions, for example we want to execute the middleware
//in the branch only when the request path starts with /employees and contains a query string with key id,
//it will execute the middleware in the branch and then return to the main pipeline and continue executing
//the middleware in the main pipeline
app.MapWhen((context) =>
               context.Request.Path.StartsWithSegments("/employees") && context.Request.Query.ContainsKey("id"),
            (applicationBuilder) => 
{ 
        applicationBuilder.Use(async (HttpContext context, RequestDelegate next) =>
        {
            await context.Response.WriteAsync("Middleware number #6:before calling next\n");
            await next(context);
            await context.Response.WriteAsync("Middleware number #6:after calling next\n");
        });
 });


//middleware branching,it will call when the request path starts with /employees,
//it will execute the middleware in the branch and then return to the main pipeline and continue executing the middleware in the main pipeline
//it work when starts with /employees, it will execute the middleware in the branch
//and then return to the main pipeline and continue executing the middleware in the main pipeline
app.Map("/employees", applicationBuilder =>
{
    applicationBuilder.Use(async (HttpContext context, RequestDelegate next) =>
    {
        await context.Response.WriteAsync("Middleware number #4:before calling next\n");
        await next(context);
        await context.Response.WriteAsync("Middleware number #4:after calling next\n");
    });

    applicationBuilder.Use(async (HttpContext context, RequestDelegate next) =>
    {
        await context.Response.WriteAsync("Middleware number #5:before calling next\n");
        await next(context);
        await context.Response.WriteAsync("Middleware number #5:after calling next\n");
    });

});


//it work when starts with /products, it will execute the middleware in the branch then it will return
//to the main pipeline and continue executing the middleware in the main pipeline
app.UseWhen((context) =>
               context.Request.Path.StartsWithSegments("/products"),
            (applicationBuilder) =>
            {
                applicationBuilder.Use(async (HttpContext context, RequestDelegate next) =>
                {
                    await context.Response.WriteAsync("Middleware number #7:before calling next\n");
                    await next(context);
                    await context.Response.WriteAsync("Middleware number #7:after calling next\n");
                });
});


//regular middleware # 2
app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware number #2:before calling next\n");
    await next(context); //short circuit the pipeline if we dont call next, the next middleware will not be executed and the response will be sent to the client immediately
    await context.Response.WriteAsync("Middleware number #2:after calling next\n");
});



// terminal middleware(it not gonna call next middleware)
//app.Run( async context =>
//{
//    await context.Response.WriteAsync("terminal middleware\n");
//});


//regular middleware # 3
app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware number #3:before calling next\n");
    await next(context);
    await context.Response.WriteAsync("Middleware number #3:after calling next\n");
});

app.Run();
