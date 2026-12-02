using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

using TodoApi.Configuration;
using TodoApi.Models;

internal class Program
{
	private static void Main(string[] args)
	{
		WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

		string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
		builder.Services.AddDbContext<TodoContext>(options =>
			options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

		builder.Services.Configure<JwtConfig>(builder.Configuration.GetSection("JwtConfig"));
		builder.Services.AddControllers();
		builder.Services.AddAuthentication(opt =>
		{
			opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
			opt.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
			opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
		}).AddJwtBearer(jwt =>
		{
			byte[] key = Encoding.ASCII.GetBytes(builder.Configuration["JwtConfig:Secret"]!);

			jwt.SaveToken = true;
			jwt.TokenValidationParameters = new TokenValidationParameters
			{
				// Same algorithm as in AuthManagementController.GenerateJwtToken
				ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha512 },
				IssuerSigningKey = new SymmetricSecurityKey(key),
				ValidateIssuer = false,
				ValidateAudience = false,
				RequireExpirationTime = false,
				ValidateLifetime = true
			};
		});

		// Identity for an API (no cookies, no Razor pages)
		builder.Services.AddIdentityCore<IdentityUser>()
			.AddEntityFrameworkStores<TodoContext>();

		builder.Services.AddCors(options =>
		{
			options.AddPolicy("AllowSpecificOrigin", policy =>
			{
				policy.WithOrigins("https://localhost:7048", "http://localhost:5095")
					  .AllowAnyMethod()
					  .AllowAnyHeader();
			});
		});

		builder.Services.AddEndpointsApiExplorer();
		builder.Services.AddSwaggerGen();

		WebApplication app = builder.Build();

		app.UseSwagger();
		app.UseSwaggerUI();

		app.UseCors("AllowSpecificOrigin");

		app.UseHttpsRedirection();

		app.UseAuthentication();
		app.UseAuthorization();

		app.MapControllers();

		// The start page "/" opens Swagger instead of a 404
		app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

		app.Run();
	}
}
