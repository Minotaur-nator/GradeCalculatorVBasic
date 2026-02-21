Public Class Form1
    Dim Score As Integer
    Private Sub CalcBtn_Click(sender As Object, e As EventArgs) Handles CalcBtn.Click
        Score = CInt(ScoreTxt.Text)
        If Score > 0 Then
            If Score <= 30 Then
                MessageBox.Show("You Failed Woefully F!")
            ElseIf Score <= 40 Then
                MessageBox.Show("You Got a D!")
            ElseIf Score <= 50 Then
                MessageBox.Show("You Got a C!")
            ElseIf Score <= 60 Then
                MessageBox.Show("You Got a B!")
            Else
                MessageBox.Show("Wow! you Got an A!")
            End If
        Else
            MessageBox.Show("Please Enter a Valid Score!")
        End If
    End Sub

    Private Sub CloseBtn_Click(sender As Object, e As EventArgs) Handles CloseBtn.Click
        Me.Close()
    End Sub
End Class
