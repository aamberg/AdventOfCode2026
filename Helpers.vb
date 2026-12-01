Imports System.IO

Public Class Helpers
    Public Function ReadInputFile(path As String) As String
        Return My.Computer.FileSystem.ReadAllText("TaskInputs\" + path)
    End Function

    Public Iterator Function ReadLineByLine(path As String) As System.Collections.Generic.IEnumerable(Of String)
        Dim reader As StreamReader = My.Computer.FileSystem.OpenTextFileReader("TaskInputs\" + path)
        Dim a As String

        Do
            a = reader.ReadLine
            Yield a
        Loop Until a Is Nothing

        reader.Close()
    End Function
End Class
