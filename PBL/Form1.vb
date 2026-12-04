
Imports MySql.Data.MySqlClient

Public Class Form1

    Dim db As New koneksi()

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        Using brush As New SolidBrush(Color.FromArgb(110, 255, 255, 255))
            e.Graphics.FillRectangle(brush, Panel1.ClientRectangle)
        End Using
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
    End Sub


    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        Dim email As String = txtEmail.Text.Trim()
        Dim password As String = txtPassword.Text

        If email = "" OrElse password = "" Then
            MessageBox.Show("Email dan password wajib diisi!")
            Return
        End If

        Using conn As MySqlConnection = db.GetConn()

            Try
                conn.Open()

                Dim query As String =
                    "SELECT COUNT(*) FROM `user` WHERE email = @email AND password = @password"

                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@email", email)
                    cmd.Parameters.AddWithValue("@password", password)

                    Dim hasil As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If hasil > 0 Then

                        MessageBox.Show("Login berhasil!",
                                        "Informasi",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information)

                        ' Buka Form2
                        Dim formUtama As New Form4()
                        formUtama.Show()

                        ' Sembunyikan Form1
                        Me.Hide()

                    Else

                        MessageBox.Show("Email atau password salah!",
                                        "Peringatan",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning)

                    End If

                End Using

            Catch ex As Exception

                MessageBox.Show("Terjadi kesalahan: " & ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

            End Try

        End Using

    End Sub


End Class
