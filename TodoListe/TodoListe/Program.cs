using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TodoList.Interface;
using TodoList.Services;
using TodoListe;
using TodoListe.Interface;
using TodoListe.Services;

namespace TodoList
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddScoped<ITodoService, TodoService>();
			builder.Services.AddScoped<IPersonService, PersonService>();
            builder.Services.AddScoped<IStatusService, StatusService>();
			builder.Services.AddScoped<IPriorityService, PriorityService>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddScoped(sp =>
            {
                var customHandler = new CustomHttpHandler
                {
                    InnerHandler = new HttpClientHandler()
                };
                var httpClient = new HttpClient(customHandler)
                {
                    BaseAddress = new Uri("https://localhost:7233/")
                };
                return httpClient;
            });

            builder.Services.AddLogging();
            await builder.Build().RunAsync();

        }
    }
}