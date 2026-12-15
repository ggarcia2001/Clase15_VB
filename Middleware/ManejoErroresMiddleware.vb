Imports Microsoft.AspNetCore.Http
Imports Microsoft.Extensions.Logging
Imports System.Text.Json
Imports System.Text.Encodings.Web
Imports Clase15.Exceptions

Namespace Middleware

    Public Class ManejoErroresMiddleware

        Private Const MensajeErrorInesperado As String = "Ocurrió un problema inesperado. Por favor, intentá nuevamente más tarde."

        Private ReadOnly _next As RequestDelegate
        Private ReadOnly _logger As ILogger(Of ManejoErroresMiddleware)

        Public Sub New(nextDelegate As RequestDelegate, logger As ILogger(Of ManejoErroresMiddleware))
            _next = nextDelegate
            _logger = logger
        End Sub

        Public Async Function InvokeAsync(context As HttpContext) As Task
            Dim codigo As Integer = 0
            Dim mensaje As String = String.Empty

            Try
                Await _next(context)
            Catch ex As NotFoundException
                codigo = StatusCodes.Status404NotFound
                mensaje = ex.Message
            Catch ex As BadRequestException
                codigo = StatusCodes.Status400BadRequest
                mensaje = ex.Message
            Catch ex As BadHttpRequestException
                codigo = StatusCodes.Status400BadRequest
                mensaje = "No pudimos leer los datos enviados. Revisá que el formato sea correcto."
            Catch ex As Exception
                _logger.LogError(ex, "Error inesperado procesando {Metodo} {Ruta}", context.Request.Method, context.Request.Path)
                codigo = StatusCodes.Status500InternalServerError
                mensaje = MensajeErrorInesperado
            End Try

            If codigo = 0 AndAlso context.Response.StatusCode >= 400 AndAlso Not context.Response.HasStarted AndAlso context.Response.ContentType Is Nothing Then
                codigo = context.Response.StatusCode
                mensaje = ObtenerMensajeEstandar(codigo)
            End If

            If codigo <> 0 Then
                Await ResponderAsync(context, codigo, mensaje)
            End If
        End Function

        Private Shared Function ObtenerMensajeEstandar(codigo As Integer) As String
            Select Case codigo
                Case StatusCodes.Status404NotFound
                    Return "No encontramos lo que estás buscando. Revisá la dirección e intentá de nuevo."
                Case StatusCodes.Status405MethodNotAllowed
                    Return "Ese método no está permitido para esta dirección."
                Case StatusCodes.Status415UnsupportedMediaType
                    Return "No podemos leer ese formato de datos. Enviá el contenido como JSON."
                Case Else
                    Return "No pudimos procesar tu solicitud. Revisá los datos e intentá de nuevo."
            End Select
        End Function

        Private Shared Async Function ResponderAsync(context As HttpContext, codigo As Integer, mensaje As String) As Task
            If context.Response.HasStarted Then
                Return
            End If

            context.Response.Clear()
            context.Response.StatusCode = codigo
            context.Response.ContentType = "application/json; charset=utf-8"

            Await context.Response.WriteAsync(New ErrorRespuesta(codigo, mensaje).ToJson())
        End Function

    End Class

End Namespace
