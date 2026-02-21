<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        ScoreTxt = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        CalcBtn = New Button()
        CloseBtn = New Button()
        SuspendLayout()
        ' 
        ' ScoreTxt
        ' 
        ScoreTxt.Location = New Point(197, 115)
        ScoreTxt.Name = "ScoreTxt"
        ScoreTxt.Size = New Size(490, 31)
        ScoreTxt.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(270, 50)
        Label1.Name = "Label1"
        Label1.Size = New Size(260, 25)
        Label1.TabIndex = 1
        Label1.Text = "STUDENT GRADE CALCULATOR"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(86, 118)
        Label2.Name = "Label2"
        Label2.Size = New Size(105, 25)
        Label2.TabIndex = 2
        Label2.Text = "Enter Score:"
        ' 
        ' CalcBtn
        ' 
        CalcBtn.Location = New Point(270, 195)
        CalcBtn.Name = "CalcBtn"
        CalcBtn.Size = New Size(260, 84)
        CalcBtn.TabIndex = 3
        CalcBtn.Text = "Calculate"
        CalcBtn.UseVisualStyleBackColor = True
        ' 
        ' CloseBtn
        ' 
        CloseBtn.Location = New Point(270, 304)
        CloseBtn.Name = "CloseBtn"
        CloseBtn.Size = New Size(260, 84)
        CloseBtn.TabIndex = 4
        CloseBtn.Text = "Close"
        CloseBtn.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(CloseBtn)
        Controls.Add(CalcBtn)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(ScoreTxt)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ScoreTxt As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents CalcBtn As Button
    Friend WithEvents CloseBtn As Button

End Class
