using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args); //setup and create kestrel server
var app = builder.Build(); //returns a WebApplication instance which is used to configure the HTTP request pipeline and define endpoints

//app.MapGet("/", () => "Hello World!"); //middleware pipeline component
app.Run(async (HttpContext httpContext) =>
{

if (httpContext.Request.Headers["Name"] == "mridul" && httpContext.Request.Headers["Password"] == "123456")
{

    await httpContext.Response.WriteAsync($"Authorized user:{httpContext.Request.Headers["Name"]}\n");

    if (httpContext.Request.Path.StartsWithSegments("/"))
        {
             httpContext.Response.Headers["Content-Type"] = "text/html";
            await httpContext.Response.WriteAsync($"Method:{httpContext.Request.Method}\n");
            await httpContext.Response.WriteAsync($"Path:{httpContext.Request.Path}\n");

            await httpContext.Response.WriteAsync("----------------Headers----------------\n");
            foreach (var key in httpContext.Request.Headers.Keys)
            {
                await httpContext.Response.WriteAsync($"{key}:{httpContext.Request.Headers[key]}\n");
            }
        }
        else if (httpContext.Request.Path.StartsWithSegments("/employees"))
        {
            if(httpContext.Request.Method == "GET" && httpContext.Request.Query.Any())
            {
                httpContext.Response.Headers["Content-Type"] = "text/html";

                if (httpContext.Request.Query.ContainsKey("id")) 
                {
                    bool getId = int.TryParse(httpContext.Request.Query["id"],out int id);
                    var employee = EmployeeRepository.GetEmployees().FirstOrDefault(x => x.Id == id);
                    await httpContext.Response.WriteAsync($"name:{employee.Name}|position:{employee.Position}");
                }
                else
                {
                   httpContext.Response.StatusCode = 400;
                   await httpContext.Response.WriteAsync($"bad query");
                }
            }
            else if(httpContext.Request.Method == "GET" && !httpContext.Request.Query.Any())
            {
                httpContext.Response.Headers["Content-Type"] = "text/html";
                foreach (var employee in EmployeeRepository.GetEmployees())
                {
                    await httpContext.Response.WriteAsync($"Id: {employee.Id}, Name: {employee.Name}, Position: {employee.Position}\n");
                }
            }
            else if (httpContext.Request.Method == "POST")
            {
               
                    using var reader = new StreamReader(httpContext.Request.Body);
                    var body = await reader.ReadToEndAsync();
                    var employee = JsonSerializer.Deserialize<Employee>(body);

                    if (employee != null)
                    {
                        EmployeeRepository.AddEmployee(employee);
                        await httpContext.Response.WriteAsync($"Employee added");
                    }
                    else
                    {
                        await httpContext.Response.WriteAsync($"bad input");
                    }
            }
            else
            {
                httpContext.Response.StatusCode = 405; // Method Not Allowed
            }
        }
        else 
        {
            httpContext.Response.StatusCode = 404;
            return;
        }
    }
    else
    {
        httpContext.Response.StatusCode = 401; // Unauthorized
        await httpContext.Response.WriteAsync("Unauthorized: Invalid Name or Password");
    }
});

app.Run(); // runs the web application and start the Kestrel web server, listening for incoming HTTP requests and processing them according to the defined middleware pipeline and endpoints.


public static class EmployeeRepository
{
    private static List<Employee> employees = new List<Employee>
    {
        new Employee { Id = 1, Name = "John Doe", Position = "Software Engineer" },
        new Employee { Id = 2, Name = "Jane Smith", Position = "Project Manager" },
        new Employee { Id = 3, Name = "Bob Johnson", Position = "QA Engineer" }
    };

    public static List<Employee> GetEmployees()
    {
        return employees;
    }

    public static void AddEmployee(Employee employee)
    {
        employees.Add(employee);
    }
}

public class Employee
{
    public int Id { get; set; } 
    public string Name { get; set; } = null!;
    public string Position { get; set; } = null!;
}