Public Class Day02
    Implements IDay

    Dim waypointsToValues As New Dictionary(Of String, Integer)()
    Dim curPosition As String = "r"
    Dim curPositionValue As Integer = 1
    Dim newPosition As String = ""
    Dim newPositionValue As Integer = 0
    Dim resultDistance As Integer = 0

    Public Sub New()
        waypointsToValues.Add("r", 1)
        waypointsToValues.Add("o", 2)
        waypointsToValues.Add("y", 3)
        waypointsToValues.Add("g", 4)
        waypointsToValues.Add("b", 5)
        waypointsToValues.Add("v", 6)
    End Sub

    Public Sub ButtonSolutionPart1Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart1Click
        Dim input As String = New Helpers().ReadInputFile("Day02.txt")
        Reset()

        For Each character As Char In input
            If waypointsToValues.ContainsKey(character.ToString()) Then
                newPosition = character.ToString()
                newPositionValue = waypointsToValues(newPosition)

                If newPositionValue > curPositionValue Then
                    resultDistance += newPositionValue - curPositionValue
                Else
                    resultDistance += (newPositionValue + 6) - curPositionValue
                End If

                curPosition = newPosition
                curPositionValue = newPositionValue
            Else
                MessageBox.Show("Invalid character found: " + character.ToString(), "Error")
                Exit For
            End If
        Next

        MessageBox.Show("Result = " + resultDistance.ToString(), "Solution / Day 02 / Part 1 (Result copied to clipboard)")
        Clipboard.SetText(resultDistance.ToString())
    End Sub

    Public Sub ButtonSolutionPart2Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart2Click
        Dim input As String = New Helpers().ReadInputFile("Day02.txt")
        Dim waypointsOccurrence As New Dictionary(Of String, Integer)()
        Reset()

        For Each character As Char In input
            If waypointsOccurrence.ContainsKey(character.ToString()) Then
                waypointsOccurrence(character.ToString()) += 1
            Else
                waypointsOccurrence.Add(character.ToString(), 1)
            End If
        Next

        'real order is r, o, y, g, b, v - but we have to travel the furthest, so we will travel in reverse order: r, v, b, g, y, o
        Dim waypointOrder As New List(Of String)({"r", "v", "b", "g", "y", "o"})
        For Each waypoint As String In waypointOrder
            If waypointsOccurrence.ContainsKey(waypoint) Then
                newPosition = waypoint
                newPositionValue = waypointsToValues(waypoint)
                If newPosition = curPosition Then
                    resultDistance += (waypointsOccurrence(waypoint) * 6)
                Else
                    If newPositionValue > curPositionValue Then
                        resultDistance += (newPositionValue - curPositionValue) + (waypointsOccurrence(waypoint) - 1) * 6
                    Else
                        resultDistance += ((newPositionValue + 6) - curPositionValue) + (waypointsOccurrence(waypoint) - 1) * 6
                    End If
                End If

                curPosition = newPosition
                curPositionValue = newPositionValue
            End If
        Next

        MessageBox.Show("Result = " + resultDistance.ToString(), "Solution / Day 02 / Part 2 (Result copied to clipboard)")
        Clipboard.SetText(resultDistance.ToString())
    End Sub

    Private Sub Reset()
        resultDistance = 0
        curPosition = "r"
        curPositionValue = 1
    End Sub
End Class
