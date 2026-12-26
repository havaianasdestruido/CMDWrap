
Imports System.Diagnostics

Public Class Form1
    Private WithEvents cmdProcess As Process

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "CMD Wrapper"
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cmdProcess IsNot Nothing AndAlso Not cmdProcess.HasExited Then
            Return
        End If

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
        AddHandler cmdProcess.ErrorDataReceived, AddressOf ErrorReceived

        cmdProcess.Start()
        cmdProcess.BeginOutputReadLine()
        cmdProcess.BeginErrorReadLine()
    End Sub

    Private Sub OutputReceived(sender As Object, e As DataReceivedEventArgs)
        If e.Data IsNot Nothing Then
            Me.BeginInvoke(Sub()
                               Label1.Text = e.Data
                           End Sub)
        End If
    End Sub

    Private Sub ErrorReceived(sender As Object, e As DataReceivedEventArgs)
        If e.Data IsNot Nothing Then
            Me.BeginInvoke(Sub()
                               Label1.Text = e.Data
                           End Sub)
        End If
    End Sub
End Class
