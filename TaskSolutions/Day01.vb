Imports System.Windows.Forms.ImageList

Public Class Day01
    Implements IDay

    Public Sub ButtonSolutionPart1Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart1Click
        Dim IdCollection As New Dictionary(Of String, Integer)()

        For Each line In New Helpers().ReadLineByLine("Day01.txt")
            If line Is Nothing Then
                Continue For
            End If

            If IdCollection.ContainsKey(line) Then
                IdCollection(line) = IdCollection(line) + 1
            Else
                IdCollection.Add(line, 1)
            End If
        Next

        Dim idsWithMaxCount As New List(Of String)()
        Dim removeIDs As New List(Of String)()

        Do While idsWithMaxCount.Count < 3
            Dim maxCount As Integer = IdCollection.Values.Max()
            For Each idValue As KeyValuePair(Of String, Integer) In IdCollection
                Dim id As String = idValue.Key
                Dim value As Integer = idValue.Value

                If value = maxCount Then
                    idsWithMaxCount.Add(id)
                    removeIDs.Add(id)

                End If
            Next

            For Each id In removeIDs
                IdCollection.Remove(id)
            Next
        Loop

        Dim result As Integer = idsWithMaxCount(0) * idsWithMaxCount(1) * idsWithMaxCount(2)
        MessageBox.Show("Result = " + result.ToString(), "Solution / Day 01 / Part 1 (Result copied to clipboard)")
        Clipboard.SetText(result.ToString())
    End Sub

    Public Sub ButtonSolutionPart2Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart2Click
        Dim IdCollection As New Dictionary(Of String, Integer)()

        For Each line In New Helpers().ReadLineByLine("Day01.txt")
            If line Is Nothing Then
                Continue For
            End If

            If IdCollection.ContainsKey(line) Then
                IdCollection(line) = IdCollection(line) + 1
            Else
                IdCollection.Add(line, 1)
            End If
        Next

        Dim idsWithMinCount As New List(Of String)()
        Dim removeIDs As New List(Of String)()

        Do While idsWithMinCount.Count < 3
            Dim minCount As Integer = IdCollection.Values.Min()
            For Each idValue As KeyValuePair(Of String, Integer) In IdCollection
                Dim id As String = idValue.Key
                Dim value As Integer = idValue.Value

                If value = minCount Then
                    idsWithMinCount.Add(id)
                    removeIDs.Add(id)

                End If
            Next

            For Each id In removeIDs
                IdCollection.Remove(id)
            Next
        Loop

        Dim result As Integer = idsWithMinCount(0) * idsWithMinCount(1) * idsWithMinCount(2)
        MessageBox.Show("Result = " + result.ToString(), "Solution / Day 01 / Part 2 (Result copied to clipboard)")
        Clipboard.SetText(result.ToString())
    End Sub
End Class
