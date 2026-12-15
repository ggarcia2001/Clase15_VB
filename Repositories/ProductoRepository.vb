Imports Microsoft.EntityFrameworkCore
Imports Clase15.Data
Imports Clase15.DTOs
Imports Clase15.Models

Namespace Repositories

    Public Class ProductoRepository
        Implements IProductoRepository

        Private ReadOnly _context As AppDbContext

        Public Sub New(context As AppDbContext)
            _context = context
        End Sub

        Public Async Function GetByCategoriaIdAsync(categoriaId As Integer, precioMinimo As Decimal?, pagina As Integer, tamanioPagina As Integer) As Task(Of PaginadoDTO(Of ProductoResponseDTO)) Implements IProductoRepository.GetByCategoriaIdAsync
            Dim query As IQueryable(Of Producto) = _context.Productos _
                .AsNoTracking() _
                .Where(Function(p) p.CategoriaId = categoriaId)

            If precioMinimo.HasValue Then
                query = query.Where(Function(p) p.Precio > precioMinimo.Value)
            End If

            Dim totalRegistros As Integer = Await query.CountAsync()
            Dim totalPaginas As Integer = CInt(Math.Ceiling(totalRegistros / CDbl(tamanioPagina)))

            Dim offset As Long = CLng(pagina - 1) * tamanioPagina
            Dim items As New List(Of ProductoResponseDTO)
            If offset <= Integer.MaxValue Then
                items = Await query _
                    .OrderBy(Function(p) p.Precio) _
                    .ThenBy(Function(p) p.Id) _
                    .Skip(CInt(offset)) _
                    .Take(tamanioPagina) _
                    .Select(Function(p) New ProductoResponseDTO With {
                        .Id = p.Id,
                        .Nombre = p.Nombre,
                        .Precio = p.Precio,
                        .CategoriaId = p.CategoriaId,
                        .CategoriaNombre = p.Categoria.Nombre
                    }) _
                    .ToListAsync()
            End If

            Return New PaginadoDTO(Of ProductoResponseDTO) With {
                .Items = items,
                .Pagina = pagina,
                .TamanioPagina = tamanioPagina,
                .TotalRegistros = totalRegistros,
                .TotalPaginas = totalPaginas
            }
        End Function

    End Class

End Namespace
