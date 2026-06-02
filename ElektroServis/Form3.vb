Public Class Form3

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DataGridView1.Columns.Clear()
        DataGridView1.Columns.Add("Klientet", "Klientet")

        For Each k As String In Form2.klientet
            DataGridView1.Rows.Add(k)
        Next

    End Sub

    Private Sub btnStatistika_Click(sender As Object, e As EventArgs) Handles btnStatistika.Click

        Dim total As Integer = Form2.klientet.Count

        Dim lavatrice As Integer = 0
        Dim frigorifer As Integer = 0
        Dim televizor As Integer = 0
        Dim furra As Integer = 0

        For Each k As String In Form2.klientet

            If k.Contains("Lavatrice") Then
                lavatrice += 1
            End If

            If k.Contains("Frigorifer") Then
                frigorifer += 1
            End If

            If k.Contains("Televizor") Then
                televizor += 1


            End If
            If k.Contains("Televizor") Then
                televizor += 1
            End If

            If k.Contains("Furre") Then
                furra += 1
            End If

        Next

        lblTotali.Text = "Totali i klienteve: " & total
        lblLavatrice.Text = "Lavatrice: " & lavatrice
        lblFrigorifer.Text = "Frigorifer: " & frigorifer
        lblFurra.Text = "Furra:" & furra

        lblTelevizor.Text = "Televizor: " & televizor

    End Sub

    Private Sub lblLavatrice_Click(sender As Object, e As EventArgs) Handles lblLavatrice.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class