Imports Microsoft.AspNetCore.Mvc
Imports Clase15.DTOs
Imports Clase15.Services

Namespace Controllers

    <ApiController>
    <Route("api/producto")>
    Public Class ProductoController
        Inherits ControllerBase

        Private ReadOnly _service As IProductoService

        Public Sub New(service As IProductoService)
            _service = service
        End Sub

        <HttpGet("categoria/{categoriaId:int}")>
        Public Async Function GetByCategoria(categoriaId As Integer,
                                             <FromQuery> precioMinimo As Decimal?,
                                             <FromQuery> Optional pagina As Integer = 1,
                                             <FromQuery> Optional tamanioPagina As Integer = 10) As Task(Of IActionResult)
            Dim resultado As PaginadoDTO(Of ProductoResponseDTO) = Await _service.GetByCategoriaIdAsync(categoriaId, precioMinimo, pagina, tamanioPagina)
            Return Ok(resultado)
        End Function

    End Class

End Namespace
