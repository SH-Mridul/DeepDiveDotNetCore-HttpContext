
using DeepDiveMiddleware.MiddleComponents;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<CustomMiddleware>(); // first we have to register the middleware in the DI container, we can register it as transient, scoped or singleton, it depends on our needs, but transient is the most common one for middleware
var app = builder.Build();

app.UseMiddleware<CustomMiddleware>();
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
    //throw new Exception("Something went wrong in middleware number #2");//testing custom middleware, it will catch the exception and return a response to the client with the error message, and it will not execute the next middleware in the pipeline, it will short circuit the pipeline and return the response to the client immediately
    //throw new Exception("Something went wrong in middleware number #2");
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


//we can write middleware in a custom class,we have to implement the IMiddleware interface
//and then we can register it in the DI container and then we can use it in the pipeline
//life time of the middleware is transient by default, we can change it to singleton or scoped if we want
//we can also app.usemiddleware<CustomMiddleware>() to use the middleware in the pipeline
// app.usemiddleware<CustomMiddleware>() life time is transient by default


app.Run();
