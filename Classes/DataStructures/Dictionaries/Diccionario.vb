Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text

Public Class Diccionario(Of TKey, TValue)
    Private datos As Dictionary(Of TKey, TValue)

    Public Sub New()
        datos = New Dictionary(Of TKey, TValue)()
    End Sub

    Public Function Insertar(clave As TKey, valor As TValue) As Boolean
        If datos.ContainsKey(clave) Then
            datos(clave) = valor
            Return False
        End If
        datos.Add(clave, valor)
        Return True
    End Function

    Public Function TryGetValue(clave As TKey, ByRef valor As TValue) As Boolean
        Return datos.TryGetValue(clave, valor)
    End Function

    Public Function Eliminar(clave As TKey) As Boolean
        Return datos.Remove(clave)
    End Function

    Public Sub Clear()
        datos.Clear()
    End Sub

    Public Function Count() As Integer
        Return datos.Count
    End Function

    Public Function GetKeys() As List(Of TKey)
        Return datos.Keys.ToList()
    End Function

    Public Function GetValues() As List(Of TValue)
        Return datos.Values.ToList()
    End Function

    Public Function ContainsKey(clave As TKey) As Boolean
        Return datos.ContainsKey(clave)
    End Function

    Public Function Buscar(filtro As String) As List(Of (Clave As TKey, Valor As TValue))
        Dim resultado As New List(Of (TKey, TValue))()
        For Each kvp In datos
            Dim claveStr = kvp.Key.ToString()
            Dim valorStr = If(kvp.Value IsNot Nothing, kvp.Value.ToString(), "")

            If claveStr.Contains(filtro) OrElse valorStr.Contains(filtro) Then
                resultado.Add((kvp.Key, kvp.Value))
            End If
        Next
        Return resultado
    End Function

    Public Function Mostrar() As String
        If datos.Count = 0 Then Return "DICCIONARIO" & vbCrLf & "El diccionario está vacío."
        Dim sb As New StringBuilder()
        sb.AppendLine("DICCIONARIO")
        sb.Append(String.Join(Environment.NewLine, datos.Select(Function(p) $"{p.Key} -> {p.Value}")))
        Return sb.ToString()
    End Function

End Class

