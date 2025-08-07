Public Class Form1
    Private selectedOperator As String = ""

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        selectedOperator = "+"
    End Sub

    Private Sub btnSubtract_Click(sender As Object, e As EventArgs) Handles btnSubtract.Click
        selectedOperator = "-"
    End Sub

    Private Sub btnMultiply_Click(sender As Object, e As EventArgs) Handles btnMultiply.Click
        selectedOperator = "*"
    End Sub

    Private Sub btnDivide_Click(sender As Object, e As EventArgs) Handles btnDivide.Click
        selectedOperator = "/"
    End Sub
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        Dim val1, val2, result As Double

        If Not Double.TryParse(txtValue1.Text, val1) Then
            MessageBox.Show("Please enter a valid number for value 1.")
            Exit Sub
        End If

        If Not Double.TryParse(txtValue2.Text, val2) Then
            MessageBox.Show("Please enter a valid number for Value 2.")
            Exit Sub
        End If

        Select Case selectedOperator
            Case "+"
                result = val1 + val2
            Case "-"
                result = val1 - val2
            Case "*"
                result = val1 * val2
            Case "/"
                If val2 = 0 Then
                    MessageBox.Show("Cannot divide by zero.")
                    Exit Sub
                End If
                result = val1 / val2
            Case Else
                MessageBox.Show("Please select an operator before computing.")
                Exit Sub
        End Select

        lblResult.Text = "Result: " & result.ToString()
    End Sub
End Class
