Imports System.Text.RegularExpressions

Public Class Day04
    Implements IDay

    Dim colors As New List(Of String)({"r", "o", "y", "g", "b", "v"})

    Public Sub New()

    End Sub

    Public Sub ButtonSolutionPart1Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart1Click
        Dim result As Integer = 0
        Dim tmpResult As Integer = 0

        For Each line In New Helpers().ReadLineByLine("Day04.txt")
            If line Is Nothing Then
                Continue For
            End If

            tmpResult = GetLowestPossbileInstructions(line)
            Console.WriteLine("Input: " + line + " / Result: " + tmpResult.ToString())
            result += tmpResult
        Next

        MessageBox.Show("Result = " + result.ToString(), "Solution / Day 04 / Part 1 (Result copied to clipboard)")
        Clipboard.SetText(result.ToString())
    End Sub

    Private Function GetLowestPossbileInstructions(ByVal target As String, Optional ByVal input As String = "", Optional ByVal start As Integer = 0) As Integer

        If input = "" Then
            input = target
        End If

        Dim length As Integer = target.Length
        Dim tmpInput As String = input
        Dim tmpResult As Integer = length
        Dim curLowest As Integer = length

        For i As Integer = start To length - 1
            Dim test As String = input.Substring(0, i + 1)

            If test(i) <> "?"c Then
                If matchTestToOriginal(test, target) Then
                    Return test.Length
                End If
                Continue For
            End If

            For Each color As String In colors
                tmpInput = test
                tmpInput = tmpInput.Remove(i, 1).Insert(i, color)
                If matchTestToOriginal(tmpInput, target) Then
                    Return tmpInput.Length
                End If

                tmpResult = GetLowestPossbileInstructions(target, input.Remove(0, i + 1).Insert(0, tmpInput), start + 1)
                If tmpResult < curLowest Then
                    curLowest = tmpResult
                End If
            Next

            Exit For
        Next

        Return curLowest
    End Function

    Private Function matchTestToOriginal(ByVal test As String, ByVal original As String) As Boolean
        Dim multiplier As Single = Math.Ceiling(original.Length / test.Length)
        Dim repeatedTest As String = String.Concat(Enumerable.Repeat(test, multiplier))
        Dim concatenatedTest As String = repeatedTest.Substring(0, original.Length)

        Dim reg As Regex = New Regex(original.Replace("?", "."))
        Return reg.IsMatch(concatenatedTest)
    End Function

    Public Sub ButtonSolutionPart2Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart2Click
        Dim result As Integer = 0

        Dim content As String = New Helpers().ReadInputFile("Day04Part2.txt", "TaskTests")
        content = content.Replace(vbLf, String.Empty)

        MessageBox.Show("Result = " + result.ToString(), "Solution / Day 04 / Part 1 (Result copied to clipboard)")
        Clipboard.SetText(result.ToString())
    End Sub

End Class