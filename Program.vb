Imports Clase15.Data
Imports Clase15.Middleware
Imports Clase15.Repositories
Imports Clase15.Services
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.AspNetCore.Builder
Imports Microsoft.AspNetCore.Hosting
Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting

Module Program

    Sub Main(args As String())
        Dim builder As WebApplicationBuilder = WebApplication.CreateBuilder(args)

        Dim connectionString As String = builder.Configuration.GetConnectionString("DefaultConnection")

        builder.Services.AddDbContext(Of AppDbContext)(Sub(options) options.UseSqlServer(connectionString))
        builder.Services.AddScoped(Of ICategoriaRepository, CategoriaRepository)()
        builder.Services.AddScoped(Of IProductoRepository, ProductoRepository)()
        builder.Services.AddScoped(Of IProductoService, ProductoService)()
        builder.Services.AddControllers().ConfigureApiBehaviorOptions(
            Sub(opciones)
                opciones.InvalidModelStateResponseFactory =
                    Function(ctx)
                        Dim campos = ctx.ModelState.
                            Where(Function(kv) kv.Value.Errors.Count > 0).
                            Select(Function(kv) If(String.IsNullOrEmpty(kv.Key), "solicitud", kv.Key)).
                            ToList()
                        Dim mensaje As String = String.Join(" ", campos.Select(Function(c) $"El parámetro '{c}' no es válido."))
                        Dim error400 As New ErrorRespuesta(StatusCodes.Status400BadRequest, mensaje)
                        Return New ContentResult With {
                            .StatusCode = StatusCodes.Status400BadRequest,
                            .ContentType = "application/json; charset=utf-8",
                            .Content = error400.ToJson()
                        }
                    End Function
            End Sub)
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        Dim app As WebApplication = builder.Build()

        app.UseMiddleware(Of ManejoErroresMiddleware)()

        If app.Environment.IsDevelopment() Then
            app.UseSwagger()
            app.UseSwaggerUI()
        End If

        app.UseHttpsRedirection()
        app.UseAuthorization()
        app.MapControllers()

        app.Run()
    End Sub

End Module
