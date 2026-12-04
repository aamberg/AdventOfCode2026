Imports System.IO

Public Class Helpers
    Public Overloads Function ReadInputFile(filename As String) As String
        Return ReadInputFile(filename, "TaskInputs")
    End Function

    Public Overloads Function ReadInputFile(filename As String, path As String) As String
        Return My.Computer.FileSystem.ReadAllText(path + "\" + filename)
    End Function

    Public Overloads Iterator Function ReadLineByLine(filename As String) As System.Collections.Generic.IEnumerable(Of String)
        Dim reader As StreamReader = My.Computer.FileSystem.OpenTextFileReader("TaskInputs\" + filename)
        Dim a As String

        Do
            a = reader.ReadLine
            Yield a
        Loop Until a Is Nothing

        reader.Close()
    End Function

    Public Overloads Iterator Function ReadLineByLine(filename As String, folder As String) As System.Collections.Generic.IEnumerable(Of String)
        Dim reader As StreamReader = My.Computer.FileSystem.OpenTextFileReader(folder + "\" + filename)
        Dim a As String

        Do
            a = reader.ReadLine
            Yield a
        Loop Until a Is Nothing

        reader.Close()
    End Function
End Class
