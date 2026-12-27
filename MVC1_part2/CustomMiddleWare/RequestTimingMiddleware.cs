using System.Diagnostics;

namespace MVC1_part2.CustomMiddleWare
{
    //The rules of custom middle ware
    // 1. public constructor with parameter of type RequestDelegate
    // 2. Public method named Invoke or InvokAsync
    // this method must return Task , accept a first parameter of type HttpContext
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate next;
        //Read-only property: a property you can read from outside but can't assign to. It has a get and no set.

        public RequestTimingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var watch = Stopwatch.StartNew();
            await next.Invoke(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path} - {watch.ElapsedMilliseconds} ms");
        }
    }

    // Another way  => Extension Method
    public static class RequestTimingMiddlewareBuiltIn
    {
        public static IApplicationBuilder UseRequestCuluter(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestTimingMiddleware>();
        }
    }
}
// Note Extension method => a way to "add" a method to an existing type without editing it or inheriting from it, even a built-in type
