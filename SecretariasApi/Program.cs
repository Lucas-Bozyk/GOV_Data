using Microsoft.EntityFrameworkCore;
using SecretariasApi.Infrastructure;
using SecretariasApi.Services;

namespace SecretariasApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // CORS – permite que o frontend acesse a API de qualquer origem
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            // Controllers
            builder.Services.AddControllers()
                .AddJsonOptions(opts =>
                {
                    opts.JsonSerializerOptions.ReferenceHandler =
                        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                    opts.JsonSerializerOptions.DefaultIgnoreCondition =
                        System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
                });

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // MySQL
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(
                    connectionString,
                    ServerVersion.AutoDetect(connectionString)
                )
            );

            // ── Services ────────────────────────────────────────────────────
            builder.Services.AddScoped<SecretariaService>();
            builder.Services.AddScoped<CategoriaService>();
            builder.Services.AddScoped<EnderecoService>();
            builder.Services.AddScoped<PessoaService>();
            builder.Services.AddScoped<ColaboradorService>();
            builder.Services.AddScoped<CidadaoService>();
            builder.Services.AddScoped<InstituicaoService>();
            builder.Services.AddScoped<FinanceiroService>();
            builder.Services.AddScoped<SaudeService>();
            builder.Services.AddScoped<EducacaoService>();
            builder.Services.AddScoped<AssistenciaService>();
            builder.Services.AddScoped<AnalyticsService>();
            builder.Services.AddScoped<DashboardService>();


            // 
            builder.Services.AddScoped<AlertasService>();
            builder.Services.AddScoped<AiService>();

            var app = builder.Build();

            AppDatabaseInitializer.Initialize(app.Services);

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("AllowAll");
            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
