
Imports System.Diagnostics
Imports System.Text

Public Class Form1
    Private cmdProcess As Process
    Private shellReady As Boolean = False
    Private outputBuffer As New StringBuilder()
    Private outputLock As New Object()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RichTextBox1.ReadOnly = True
        RichTextBox1.Font = New Font("Consolas", 10)
        RichTextBox1.WordWrap = False

        RadioButton1.Checked = True
        RadioButton2.Checked = False

        StartShell()
    End Sub

    Private Sub StartShell()
        If cmdProcess IsNot Nothing AndAlso Not cmdProcess.HasExited Then
            Return
        End If

        cmdProcess = New Process()

        With cmdProcess.StartInfo
            .FileName = If(RadioButton2.Checked, "powershell.exe", "cmd.exe")
            .Arguments = If(RadioButton2.Checked,
                            "-NoLogo -NoExit -Command ""$OutputEncoding = [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new(); Write-Output 'SHELL_READY'""",
                            "/Q")
            .UseShellExecute = False
            .CreateNoWindow = True
            .RedirectStandardInput = True
            .RedirectStandardOutput = True
            .RedirectStandardError = True
            .StandardOutputEncoding = Encoding.UTF8
            .StandardErrorEncoding = Encoding.UTF8
        End With

        AddHandler cmdProcess.OutputDataReceived, AddressOf OutputReceived
        AddHandler cmdProcess.ErrorDataReceived, AddressOf OutputReceived
        AddHandler cmdProcess.Exited, AddressOf ProcessExited

        cmdProcess.EnableRaisingEvents = True
        cmdProcess.Start()

        cmdProcess.BeginOutputReadLine()
        cmdProcess.BeginErrorReadLine()

        shellReady = True
        RichTextBox1.AppendText(
            If(RadioButton2.Checked, "PowerShell", "CMD") &
            " session started." & Environment.NewLine)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        SendCommand()
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            SendCommand()
        End If
    End Sub

    Private Sub SendCommand()
        If String.IsNullOrWhiteSpace(TextBox1.Text) Then Return

        If cmdProcess Is Nothing OrElse cmdProcess.HasExited Then
            RichTextBox1.AppendText("Shell is not running." & Environment.NewLine)
            Return
        End If

        Dim command As String = TextBox1.Text

        RichTextBox1.AppendText(
            If(RadioButton2.Checked, "PS> ", "> ") &
            command & Environment.NewLine)

        Try
            cmdProcess.StandardInput.WriteLine(command)
            cmdProcess.StandardInput.Flush()
        Catch ex As Exception
            RichTextBox1.AppendText("Error: " & ex.Message & Environment.NewLine)
        End Try

        TextBox1.Clear()
    End Sub

    Private Sub OutputReceived(sender As Object, e As DataReceivedEventArgs)
        If e.Data Is Nothing Then Return

        If RichTextBox1.IsDisposed OrElse Not RichTextBox1.IsHandleCreated Then Return

        Try
            RichTextBox1.BeginInvoke(Sub()
                                         RichTextBox1.AppendText(e.Data & Environment.NewLine)
                                         RichTextBox1.SelectionStart = RichTextBox1.TextLength
                                         RichTextBox1.ScrollToCaret()
                                     End Sub)
        Catch ex As InvalidOperationException
            ' The form is closing.
        End Try
    End Sub

    Private Sub ProcessExited(sender As Object, e As EventArgs)
        If IsDisposed OrElse Not IsHandleCreated Then Return

        Try
            BeginInvoke(Sub()
                            RichTextBox1.AppendText(
                                Environment.NewLine & "Shell exited." & Environment.NewLine)
                        End Sub)
        Catch ex As InvalidOperationException
            ' The form is closing.
        End Try
    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked Then SwitchShell()
    End Sub

    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked Then SwitchShell()
    End Sub

    Private Sub SwitchShell()
        If Not IsHandleCreated OrElse IsDisposed Then Return

        If cmdProcess IsNot Nothing AndAlso Not cmdProcess.HasExited Then
            Try
                cmdProcess.Kill()
                cmdProcess.WaitForExit()
            Catch
            End Try
        End If

        RichTextBox1.Clear()
        StartShell()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If cmdProcess IsNot Nothing Then
            Try
                If Not cmdProcess.HasExited Then
                    cmdProcess.Kill()
                    cmdProcess.WaitForExit()
                End If
            Catch
            End Try

            cmdProcess.Dispose()
        End If
    End Sub

    Private Sub TextSizeTrackBar_Scroll(sender As Object, e As EventArgs) Handles TextSizeTrackBar.Scroll
        RichTextBox1.Font = New Font("Consolas", TextSizeTrackBar.Value)
    End Sub
End Class
