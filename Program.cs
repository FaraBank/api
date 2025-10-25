
using Autofac;
using Autofac.Extensions.DependencyInjection;

using System.Reflection;

namespace Farabank;

/// <summary>
/// 
/// </summary>
public class Program
{
    private static IContainer? Container { get; set; }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="args">
    /// 
    /// </param>
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
                .UseServiceProviderFactory(new AutofacServiceProviderFactory());

        InitializeDependencyInjector();

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        //builder.Services.AddOpenApi();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            options.IncludeXmlComments(Assembly.GetExecutingAssembly());

        });

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();


        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }

	private static void InitializeDependencyInjector()
	{
        var autofacBuilder = new ContainerBuilder();
        Container = autofacBuilder.Build();
	}
}
