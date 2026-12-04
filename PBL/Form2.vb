Imports CliWrap
Imports CliWrap.Buffered
Imports Newtonsoft.Json.Linq

Public Class Form2

    Private Async Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If GlobalVar.NilaiIndustri = 0 Then
                MessageBox.Show("Isi dulu nilai Pembimbing Industri di Form3 ya!")
                Return
            End If

            ' 1. Hitung total 9 kotak dari Form2 (Dospem PNJ)
            Dim totalPnj As Double = NumericUpDown1.Value + NumericUpDown2.Value + NumericUpDown3.Value +
                                     NumericUpDown4.Value + NumericUpDown5.Value + NumericUpDown6.Value +
                                     NumericUpDown7.Value + NumericUpDown8.Value + NumericUpDown9.Value
            Dim nilaiPnj As Double = totalPnj

            ' 2. Format angka pakai titik desimal
            Dim argInd As String = GlobalVar.NilaiIndustri.ToString(Globalization.CultureInfo.InvariantCulture)
            Dim argPnj As String = nilaiPnj.ToString(Globalization.CultureInfo.InvariantCulture)

            ' 3. Path Python sesuai lokasi .venv di laptop kamu
            Dim pythonPath As String = "C:\Users\USER\Documents\python\.venv\Scripts\python.exe"

            Dim result = Await Cli.Wrap(pythonPath) _
                .WithArguments($"fuzzy_mamdani.py {argInd} {argPnj}") _
                .ExecuteBufferedAsync()

            ' 4. Baca hasil JSON dari Python
            Dim json As JObject = JObject.Parse(result.StandardOutput)
            Dim skorAkhir As Double = json("skor_akhir").ToObject(Of Double)()
            Dim grade As String = json("grade").ToString()

            ' 5. Tampilkan hasil
            MessageBox.Show($"Nilai Industri: {GlobalVar.NilaiIndustri}" & vbCrLf &
                            $"Nilai Dospem PNJ: {nilaiPnj}" & vbCrLf &
                            $"-------------------------" & vbCrLf &
                            $"Nilai Akhir (Fuzzy): {skorAkhir} (Grade {grade})")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub

End Class