
Imports System.Diagnostics

Public Class Form1
    Private WithEvents cmdProcess As Process

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RichTextBox1.Text = "CMD Wrapper"

        RichTextBox1.ReadOnly = True
        'RichTextBox1.BackColor = Color.Black
        'RichTextBox1.ForeColor = Color.Lime
        RichTextBox1.Font = New Font("Consolas", 10)
        RichTextBox1.WordWrap = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cmdProcess IsNot Nothing AndAlso Not cmdProcess.HasExited Then
            Return
        End If

        RichTextBox1.Clear()

        cmdProcess = New Process()

        With cmdProcess.StartInfo
            .FileName = "cmd.exe"
            .Arguments = "/c " & TextBox1.Text
            .UseShellExecute = False
            .CreateNoWindow = True
            .RedirectStandardOutput = True
            .RedirectStandardError = True
        End With

        AddHandler cmdProcess.OutputDataReceived, AddressOf OutputReceived
        AddHandler cmdProcess.ErrorDataReceived, AddressOf OutputReceived

        cmdProcess.Start()
        cmdProcess.BeginOutputReadLine()
        cmdProcess.BeginErrorReadLine()
    End Sub

    Private Sub OutputReceived(sender As Object, e As DataReceivedEventArgs)
        If e.Data Is Nothing Then Return

        If RichTextBox1.IsDisposed Then Return

        Try
            RichTextBox1.BeginInvoke(Sub()
                                         RichTextBox1.AppendText(e.Data & Environment.NewLine)
                                         RichTextBox1.SelectionStart = RichTextBox1.TextLength
                                         RichTextBox1.ScrollToCaret()
                                     End Sub)
        Catch ex As InvalidOperationException
            ' The form may be closing.
        End Try
    End Sub
    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Button1.PerformClick()
        End If
    End Sub

End Class
