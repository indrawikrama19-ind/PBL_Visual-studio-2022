Public Class Form3
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Jumlahin 9 kotak nilai industri (skala 5-10)
        Dim totalIndustri As Double = NumericUpDown1.Value + NumericUpDown2.Value + NumericUpDown3.Value +
                                      NumericUpDown4.Value + NumericUpDown5.Value + NumericUpDown6.Value +
                                      NumericUpDown7.Value + NumericUpDown8.Value + NumericUpDown9.Value

        ' Konversi ke skala 0 - 100 dan simpan ke GlobalVar
        GlobalVar.NilaiIndustri = Math.Round((totalIndustri / 90.0) * 100.0, 2)

        MessageBox.Show($"Nilai Industri ({GlobalVar.NilaiIndustri}) tersimpan! Lanjut ke Form Dospem.")

        ' Langsung buka Form2 (Dospem)
        Form2.Show()
        Me.Hide()
    End Sub
End Class