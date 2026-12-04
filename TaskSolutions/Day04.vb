Imports System.Runtime.Remoting.Contexts
Imports System.Text.RegularExpressions

Public Class Day04
    Implements IDay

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

    Public Sub ButtonSolutionPart2Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart2Click
        Dim result As Integer

        Dim content As String = New Helpers().ReadInputFile("Day04.txt")
        content = content.Replace(vbLf, String.Empty)

        result = GetLowestPossbileInstructions(content)

        MessageBox.Show("Result = " + result.ToString(), "Solution / Day 04 / Part 2 (Result copied to clipboard)")
        Clipboard.SetText(result.ToString())
    End Sub

    Private Function GetLowestPossbileInstructions(ByVal input As String) As Integer
        Dim result As Integer = input.Length
        Dim chunks As String(,)
        Dim success As Boolean
        Dim firstValue As String

        For countOfChunks As Integer = 1 To input.Length
            success = True
            chunks = New String(countOfChunks, Math.Ceiling(input.Length / countOfChunks)) {}

            For iPosition As Integer = 0 To input.Length - 1
                Dim chunkIndex As Integer = iPosition Mod countOfChunks
                Dim chunkPosition As Integer = Math.Floor(iPosition / countOfChunks)
                chunks(chunkIndex, chunkPosition) = input(iPosition)
            Next

            For iChunkIndex As Integer = 0 To chunks.GetUpperBound(0)
                firstValue = Nothing
                For iChunkPosition As Integer = 0 To chunks.GetUpperBound(1)
                    If chunks(iChunkIndex, iChunkPosition) Is Nothing Or chunks(iChunkIndex, iChunkPosition) = "?" Then
                        Continue For
                    End If

                    If firstValue Is Nothing Then
                        firstValue = chunks(iChunkIndex, iChunkPosition)
                        Continue For
                    End If

                    If Not firstValue.Equals(chunks(iChunkIndex, iChunkPosition)) AndAlso Not chunks(iChunkIndex, iChunkPosition) = "?" Then
                        success = False
                        Exit For
                    End If
                Next
            Next

            If success Then
                Return countOfChunks
            End If

        Next

        Return result
    End Function

End Class