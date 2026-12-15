Imports Clase15.DTOs

Namespace Repositories

    Public Interface IProductoRepository

        Function GetByCategoriaIdAsync(categoriaId As Integer, precioMinimo As Decimal?, pagina As Integer, tamanioPagina As Integer) As Task(Of PaginadoDTO(Of ProductoResponseDTO))

    End Interface

End Namespace
