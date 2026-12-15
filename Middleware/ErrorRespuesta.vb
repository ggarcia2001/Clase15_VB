Imports System.Text.Encodings.Web
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace Middleware

    Public Class ErrorRespuesta

        <JsonPropertyName("estado")>
        Public Property Estado As Integer

        <JsonPropertyName("mensaje")>
        Public Property Mensaje As String

        Private Shared ReadOnly Opciones As New JsonSerializerOptions With {
            .Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        }

        Public Sub New(estado As Integer, mensaje As String)
            Me.Estado = estado
            Me.Mensaje = mensaje
        End Sub

        Public Function ToJson() As String
            Return JsonSerializer.Serialize(Me, Opciones)
        End Function

    End Class

End Namespace
