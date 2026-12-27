using MVC1_part2.CustomMiddleWare;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();
// 
app.UseMiddleware<RequestTimingMiddleware>();




// context : http context , next is request delidate 
app.Use(async (context, next) =>
    {
        // before invoke request , after invoke response
        Console.WriteLine("Hello"); //request
        await next.Invoke(context);
        Console.WriteLine("Bye"); //Will appear in response

    });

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
    name: "hamada",
    pattern: "hamada/{ID}" ,// i make this id mandatory
    defaults: new
    {
        Controller = "Product" , 
        action = "GetProductbyId"
    }
    );


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

#region 1. MiddleWares
/*
a piece of code in the pipline .every request pases through the middelwares in order

 request (from browser) => exception handler(middelware) => static files(middleware) => Routing(middleware) => Authorization (Middleware) => EndPoint(controller Action) => Response
response goes to all middleware but in oppesite direction

USE , RUN , MAP 
app.Use(...) => Runs code before & after next middleware , call _ await next()
app.Run(...) => Terminate middleware , ends the pipline , no call next
app.Map ("/path" , ...) => Branches the pipline for a URL path , call it's own branch

order in middleware
useExceptionHandler (to catch error)=> useStaticFiles (so css/js skip mvc) => Routing (it knows which endPoint was chosen) => Authorization => Map ControllerRoute
 */

#endregion

#region Routing 
/*
 Routing maps an incoming URL to a controller and an action
//http://localhost/
// base url => Home controller , index action
baseurl / product => product controller , index action
baseurl / product / GetProducts(action) => product controller ,Getproducts action
baseurl / product / GetProducts By ID/11=> product controller ,Getproducts action , ID =11

==============================================
1. Conventional Routing
baseURL / hamada => product Controller , index action
but how ?
 */
#endregion