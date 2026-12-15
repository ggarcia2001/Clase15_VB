Imports Clase15.DTOs

Namespace Services

    Public Interface IProductoService

        Function GetByCategoriaIdAsync(categoriaId As Integer, precioMinimo As Decimal?, pagina As Integer, tamanioPagina As Integer) As Task(Of PaginadoDTO(Of ProductoResponseDTO))

    End Interface

End Namespace
