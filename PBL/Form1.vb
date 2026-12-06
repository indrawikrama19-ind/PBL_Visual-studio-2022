Imports System.Drawing.Drawing2D

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True

        ' Terapkan sudut melengkung (rounded corners) seperti desain Figma
        SetRoundedRegion(pnlCard, 22)
        SetRoundedRegion(pnlEmail, 20)
        SetRoundedRegion(pnlPassword, 20)
        SetRoundedRegion(btnLogin, 22)
        SetRoundedRegion(picLogo, 20)

        ' Load logo PNJ
        Dim fileLogo As String = "Logo_Politeknik_Negeri_Jakarta.jpg"
        Dim pathBin As String = IO.Path.Combine(Application.StartupPath, fileLogo)
        Dim pathProject As String = IO.Path.GetFullPath(IO.Path.Combine(Application.StartupPath, "D:\TI\Visual studio\TampilanLoginPBL\TampilanLoginPBL", fileLogo))

        If IO.File.Exists(pathBin) Then
            picLogo.Image = Image.FromFile(pathBin)
        ElseIf IO.File.Exists(pathProject) Then
            picLogo.Image = Image.FromFile(pathProject)
        End If
    End Sub

    ' Fungsi pembentuk sudut bulat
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

    ' Border halus anti-aliased pada kartu putih
    Private Sub pnlCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlCard.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1)
        Using pen As New Pen(Color.FromArgb(226, 232, 240), 1.5F)
            e.Graphics.DrawPath(pen, GetRoundedPath(rect, 22))
        End Using
    End Sub

    ' Toggle lihat/sembunyikan password
    Private Sub btnTogglePass_Click(sender As Object, e As EventArgs) Handles btnTogglePass.Click
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar
        btnTogglePass.ForeColor = If(txtPassword.UseSystemPasswordChar, Color.FromArgb(100, 116, 139), Color.FromArgb(37, 99, 235))
    End Sub

    ' Efek hover pada tombol Login
    Private Sub btnLogin_MouseEnter(sender As Object, e As EventArgs) Handles btnLogin.MouseEnter
        btnLogin.BackColor = Color.FromArgb(59, 130, 246)
    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave
        btnLogin.BackColor = Color.FromArgb(108, 155, 210)
    End Sub

End Class
