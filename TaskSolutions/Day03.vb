Public Class Day03
    Implements IDay

    Public Sub ButtonSolutionPart1Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart1Click
        Dim resultSquares As Integer = GetSquaresInGrid()

        MessageBox.Show("Result = " + resultSquares.ToString(), "Solution / Day 03 / Part 1 (Result copied to clipboard)")
        Clipboard.SetText(resultSquares.ToString())
    End Sub

    Private Function GetSquaresInGrid() As Integer
        Dim resultSquares As Integer = 0
        Dim grid As Boolean(,) = GenerateGridFromInput()

        For curYposition As Integer = 0 To grid.GetUpperBound(0)
            For curXposition As Integer = 0 To grid.GetUpperBound(1)
                If grid(curYposition, curXposition) Then
                    resultSquares += NumberPossibleSquares(grid, curXposition, curYposition)
                End If
            Next
        Next

        Return resultSquares
    End Function

    Private Function GenerateGridFromInput() As Boolean(,)
        ' could read the input and find out the maxX and maxY, but I know the input is 141 x 141, so just hardcode it
        Dim maxX As Integer = 141
        Dim maxY As Integer = 141
        Dim grid As Boolean(,) = New Boolean(maxY, maxX) {}
        Dim xPosition As Integer = 0
        Dim yPosition As Integer = 0
        For Each line In New Helpers().ReadLineByLine("Day03.txt")
            If line Is Nothing Then
                Continue For
            End If
            For Each character As String In line
                grid(yPosition, xPosition) = If(character = "#", True, False)
                xPosition += 1
            Next
            yPosition += 1
            xPosition = 0
        Next
        Return grid
    End Function

    Private Function NumberPossibleSquares(ByVal grid As Boolean(,), ByVal curXposition As Integer, ByVal curYposition As Integer) As Integer
        Dim iDifference As Integer = 0
        Dim result As Integer = 0

        For tmpXposition As Integer = curXposition + 1 To grid.GetUpperBound(1)
            If grid(curYposition, tmpXposition) Then
                iDifference = tmpXposition - curXposition
                If curYposition + iDifference > grid.GetUpperBound(0) Then
                    Exit For 'exit for loop, since we are already out of bounds
                End If

                If grid(curYposition + iDifference, curXposition) AndAlso grid(curYposition + iDifference, tmpXposition) Then
                    result += 1
                End If

            End If
        Next

        Return result

    End Function

    Public Sub ButtonSolutionPart2Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Implements IDay.ButtonSolutionPart2Click
        Dim grid As Boolean(,) = GenerateGridFromInput()
        Dim resultSquares As Integer = GetSquaresInGrid() ' Previous result is still usable for part 2, so we can just reuse it. We only have to add the rotation part to the solution.

        For curYposition As Integer = 0 To grid.GetUpperBound(0)
            For curXposition As Integer = 0 To grid.GetUpperBound(1)
                If grid(curYposition, curXposition) Then
                    resultSquares += NumberPossibleRotationSquares(grid, curXposition, curYposition)
                End If
            Next
        Next

        MessageBox.Show("Result = " + resultSquares.ToString(), "Solution / Day 03 / Part 2 (Result copied to clipboard)")
        Clipboard.SetText(resultSquares.ToString())
    End Sub

    Private Function NumberPossibleRotationSquares(ByVal grid As Boolean(,), ByVal curXposition As Integer, ByVal curYposition As Integer) As Integer
        'we are looking for all trees to the right and under the current tree as the stating point. If we find a tree, we check if the other two corners of the square are also trees. If they are, we have found a square.

        Dim xDifference As Integer = 0
        Dim yDifference As Integer = 0
        Dim result As Integer = 0
        Dim diagonalDifference As Integer = 0

        Dim bottomTreeX As Integer = 0
        Dim bottomTreeY As Integer = 0

        Dim leftTreeX As Integer = 0
        Dim leftTreeY As Integer = 0

        For tmpYposition As Integer = curYposition + 1 To grid.GetUpperBound(0)
            For tmpXposition As Integer = curXposition + 1 To grid.GetUpperBound(1)

                If grid(tmpYposition, tmpXposition) Then
                    'found the right part of a possible square, now do some calculation for the other two possible corners of the square.

                    xDifference = tmpXposition - curXposition
                    yDifference = tmpYposition - curYposition

                    bottomTreeY = tmpYposition + xDifference
                    bottomTreeX = tmpXposition - yDifference

                    leftTreeY = bottomTreeY - yDifference
                    leftTreeX = bottomTreeX - xDifference

                    If (bottomTreeY > grid.GetUpperBound(0) Or bottomTreeX > grid.GetUpperBound(1) Or bottomTreeY < 0 Or bottomTreeX < 0 Or
                        leftTreeY > grid.GetUpperBound(0) Or leftTreeX > grid.GetUpperBound(1) Or leftTreeY < 0 Or leftTreeX < 0) Then
                        Continue For ' if the square is out of bounds, continue. Could optimze this by breaking the loop under some conditions, but I don't want to overcomplicate the code.
                    End If

                    If grid(bottomTreeY, bottomTreeX) AndAlso grid(leftTreeY, leftTreeX) Then
                        result += 1
                    End If

                End If

            Next
        Next

        Return result
    End Function

End Class
