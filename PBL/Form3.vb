Imports System.Drawing.Drawing2D

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetRoundedRegion(GroupBox1, 14)
        SetRoundedRegion(GroupBox2, 14)
        SetRoundedRegion(GroupBox3, 14)
        SetRoundedRegion(GroupBox4, 14)
        SetRoundedRegion(Button1, 21)
    End Sub

    Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Private Sub SetRoundedRegion(ctrl As Control, radius As Integer)
        Dim rect As New Rectangle(0, 0, ctrl.Width, ctrl.Height)
        ctrl.Region = New Region(GetRoundedPath(rect, radius))
    End Sub

    Private Sub Cards_Paint(sender As Object, e As PaintEventArgs) Handles GroupBox1.Paint, GroupBox2.Paint, GroupBox3.Paint, GroupBox4.Paint
        Dim pnl As Panel = DirectCast(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Using pen As New Pen(Color.FromArgb(226, 232, 240), 1.5F)
            e.Graphics.DrawPath(pen, GetRoundedPath(rect, 14))
        End Using
    End Sub

    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter
        Button1.BackColor = Color.FromArgb(29, 78, 216)
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave
        Button1.BackColor = Color.FromArgb(37, 99, 235)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim totalIndustri As Double = NumericUpDown1.Value + NumericUpDown2.Value + NumericUpDown3.Value +
                                      NumericUpDown4.Value + NumericUpDown5.Value + NumericUpDown6.Value +
                                      NumericUpDown7.Value + NumericUpDown8.Value + NumericUpDown9.Value

        Dim nilaiIndustri As Double = Math.Round((totalIndustri / 90.0) * 100.0, 2)

        MessageBox.Show($"Nilai Industri ({nilaiIndustri}) tersimpan! Lanjut ke Form Dospem.",
                        "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
