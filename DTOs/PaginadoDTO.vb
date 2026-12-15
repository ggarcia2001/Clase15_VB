Namespace DTOs

    Public Class PaginadoDTO(Of T)

        Public Property Items As IEnumerable(Of T)
        Public Property Pagina As Integer
        Public Property TamanioPagina As Integer
        Public Property TotalRegistros As Integer
        Public Property TotalPaginas As Integer

    End Class

End Namespace
