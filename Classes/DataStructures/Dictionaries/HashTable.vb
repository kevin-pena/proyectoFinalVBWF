Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text

Public Class HashTable(Of TKey, TValue)
    Private Const TAMANO As Integer = 10
    Private tabla(TAMANO - 1) As LinkedList(Of (clave As TKey, valor As TValue))

    Public Sub New()
        ' Inicializa tabla (cada posición se inicializa cuando se inserta)
    End Sub

    Private Function FuncionHash(clave As TKey) As Integer
        Dim hash = clave.GetHashCode()
        If hash < 0 Then hash = -hash
        Return hash Mod TAMANO
    End Function

    Public Function Insertar(clave As TKey, valor As TValue) As Boolean
        Dim indice = FuncionHash(clave)

        If tabla(indice) Is Nothing Then
            tabla(indice) = New LinkedList(Of (TKey, TValue))()
        End If

        For Each par In tabla(indice)
            If par.clave.Equals(clave) Then
                tabla(indice).Remove(par)
                tabla(indice).AddLast((clave, valor))
                Return False ' clave reemplazada
            End If
        Next

        tabla(indice).AddLast((clave, valor))
        Return True ' clave nueva
    End Function

    Public Function TryGetValue(clave As TKey, ByRef valor As TValue) As Boolean
        Dim indice = FuncionHash(clave)

        If tabla(indice) IsNot Nothing Then
            For Each par In tabla(indice)
                If par.clave.Equals(clave) Then
                    valor = par.valor
                    Return True
                End If
            Next
        End If

        valor = Nothing
        Return False
    End Function

    Public Function Eliminar(clave As TKey) As Boolean
        Dim indice = FuncionHash(clave)
        If tabla(indice) IsNot Nothing Then
            For Each par In tabla(indice)
                If par.clave.Equals(clave) Then
                    tabla(indice).Remove(par)
                    Return True
                End If
            Next
        End If
        Return False
    End Function

    Public Sub Clear()
        For i = 0 To TAMANO - 1
            If tabla(i) IsNot Nothing Then tabla(i).Clear()
        Next
    End Sub

    Public Function Count() As Integer
        Return tabla.Where(Function(l) l IsNot Nothing).Sum(Function(l) l.Count)
    End Function

    Public Function GetKeys() As List(Of TKey)
        Return tabla.Where(Function(l) l IsNot Nothing).SelectMany(Function(l) l.Select(Function(p) p.clave)).ToList()
    End Function

    Public Function GetValues() As List(Of TValue)
        Return tabla.Where(Function(l) l IsNot Nothing).SelectMany(Function(l) l.Select(Function(p) p.valor)).ToList()
    End Function

    Public Function ContainsKey(clave As TKey) As Boolean
        Dim indice = FuncionHash(clave)
        Return If(tabla(indice)?.Any(Function(x) x.clave.Equals(clave)), False)
    End Function

    Public Function Buscar(filtro As String) As List(Of (Clave As TKey, Valor As TValue))
        Dim resultado As New List(Of (TKey, TValue))()
        If String.IsNullOrEmpty(filtro) Then Return resultado

        For i = 0 To TAMANO - 1
            If tabla(i) IsNot Nothing Then
                For Each par In tabla(i)
                    Dim claveStr = par.clave.ToString()
                    Dim valorStr = If(par.valor IsNot Nothing, par.valor.ToString(), "")

                    If claveStr.Contains(filtro) OrElse valorStr.Contains(filtro) Then
                        resultado.Add((par.clave, par.valor))
                    End If
                Next
            End If
        Next

        Return resultado
    End Function

    Public Function Mostrar() As String
        Dim sb As New StringBuilder()
        sb.AppendLine("TABLA HASH")
        For i = 0 To TAMANO - 1
            sb.Append("[" & i & "] ")
            If tabla(i) IsNot Nothing AndAlso tabla(i).Count > 0 Then
                sb.Append(String.Join(" -> ", tabla(i).Select(Function(p) $"({p.clave}, {p.valor})")))
            Else
                sb.Append("Vacío")
            End If
            sb.AppendLine()
        Next
        Return sb.ToString()
    End Function

End Class

