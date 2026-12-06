Imports System.Drawing.Drawing2D

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetRoundedRegion(Button1, 16)
        SetRoundedRegion(Button2, 16)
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

    ' Border kartu halus + garis aksen warna di bagian atas kartu
    Private Sub Cards_Paint(sender As Object, e As PaintEventArgs) Handles Button1.Paint, Button2.Paint
        Dim btn As Button = DirectCast(sender, Button)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim accentColor As Color = If(btn Is Button1, Color.FromArgb(37, 99, 235), Color.FromArgb(14, 116, 144))
        Using accentBrush As New SolidBrush(accentColor)
            e.Graphics.FillRectangle(accentBrush, 0, 0, btn.Width, 6)
        End Using

        Dim rect As New Rectangle(0, 0, btn.Width - 1, btn.Height - 1)
        Using pen As New Pen(Color.FromArgb(203, 213, 225), 1.5F)
            e.Graphics.DrawPath(pen, GetRoundedPath(rect, 16))
        End Using
    End Sub

    ' Efek hover kartu
    Private Sub Card_MouseEnter(sender As Object, e As EventArgs) Handles Button1.MouseEnter, Button2.MouseEnter
        DirectCast(sender, Button).BackColor = Color.FromArgb(239, 246, 255)
    End Sub

    Private Sub Card_MouseLeave(sender As Object, e As EventArgs) Handles Button1.MouseLeave, Button2.MouseLeave
        DirectCast(sender, Button).BackColor = Color.White
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Saat digabung ke project utama PBL, ganti MessageBox di bawah dengan: Form2.Show()
        MessageBox.Show("Membuka Form 2 (Penilaian Dosen Pembimbing - F6)", "Navigasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Saat digabung ke project utama PBL, ganti MessageBox di bawah dengan: Form3.Show()
        MessageBox.Show("Membuka Form 3 (Penilaian Pembimbing Industri - F5)", "Navigasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class
