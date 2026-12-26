Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "CMD Wrapper"
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim process As New Process()
        process.StartInfo.FileName = "cmd.exe"
        process.StartInfo.Arguments = "/c " & TextBox1.Text
        process.StartInfo.RedirectStandardOutput = True
        process.StartInfo.UseShellExecute = False
        process.StartInfo.CreateNoWindow = True
        process.Start()
        'Dim output As String = process.StandardOutput.ReadToEnd()
        'only exit when the process has finished executing
        While Not process.HasExited
            Label1.Text = process.StandardOutput.ReadToEnd()
        End While
        process.WaitForExit()

    End Sub
End Class
