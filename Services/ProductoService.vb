Imports Clase15.DTOs
Imports Clase15.Exceptions
Imports Clase15.Repositories

Namespace Services

    Public Class ProductoService
        Implements IProductoService

        Private Const TamanioPaginaMaximo As Integer = 50

        Private ReadOnly _productoRepository As IProductoRepository
        Private ReadOnly _categoriaRepository As ICategoriaRepository

        Public Sub New(productoRepository As IProductoRepository, categoriaRepository As ICategoriaRepository)
            _productoRepository = productoRepository
            _categoriaRepository = categoriaRepository
        End Sub

        Public Async Function GetByCategoriaIdAsync(categoriaId As Integer, precioMinimo As Decimal?, pagina As Integer, tamanioPagina As Integer) As Task(Of PaginadoDTO(Of ProductoResponseDTO)) Implements IProductoService.GetByCategoriaIdAsync
            If pagina < 1 Then
                Throw New BadRequestException("La página debe ser mayor o igual a 1.")
            End If
            If tamanioPagina < 1 Then
                Throw New BadRequestException("El tamaño de página debe ser mayor o igual a 1.")
            End If

            If tamanioPagina > TamanioPaginaMaximo Then
                tamanioPagina = TamanioPaginaMaximo
            End If

            Dim existe As Boolean = Await _categoriaRepository.ExisteAsync(categoriaId)
            If Not existe Then
                Throw New NotFoundException($"La categoría con id {categoriaId} no existe.")
            End If

            Return Await _productoRepository.GetByCategoriaIdAsync(categoriaId, precioMinimo, pagina, tamanioPagina)
        End Function

    End Class

End Namespace
