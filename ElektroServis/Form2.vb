Imports System.IO

Public Class Form2

    Public Shared klientet As New List(Of String)

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ComboBox1.Items.Add("Lavatrice")
        ComboBox1.Items.Add("Frigorifer")
        ComboBox1.Items.Add("Televizor")
        ComboBox1.Items.Add("Furre")

        klientet.Clear()
        Problematika.Items.Clear()

        If File.Exists("klientet.txt") Then

            Dim rreshtat() As String = File.ReadAllLines("klientet.txt")

            For Each r As String In rreshtat
                klientet.Add(r)
                Problematika.Items.Add(r)
            Next

        End If

    End Sub

    Private Sub btnRuaj_Click(sender As Object, e As EventArgs) Handles btnRuaj.Click

        ' VALIDIM
        If txtEmri.Text = "" Or txtMbiemri.Text = "" Or txtNumri.Text = "" Or
           txtProblematika.Text = "" Or txtVendbanimi.Text = "" Or ComboBox1.Text = "" Then

            MessageBox.Show("Plotesoni te gjitha fushat!")
            Exit Sub

        End If

        ' GJINIA
        Dim gjinia As String

        If RadioButton1.Checked Then
            gjinia = "Mashkull"
        ElseIf RadioButton2.Checked Then
            gjinia = "Femer"
        Else
            gjinia = "Pa specifikuar"
        End If

        ' STATUSI KLIENTIT
        Dim statusi As String

        If chkRregullt.Checked Then
            statusi = "Klient i rregullt"
        Else
            statusi = "Klient normal"
        End If

        ' MESAZH SIPAS PAJISJES
        Select Case ComboBox1.Text
            Case "Lavatrice"
                MessageBox.Show("Riparim lavatrice")
            Case "Frigorifer"
                MessageBox.Show("Riparim frigorifer")
            Case "Televizor"
                MessageBox.Show("Riparim televizor")
            Case "Furre"
                MessageBox.Show("Riparim furre")
            Case Else
                MessageBox.Show("Pajisje tjeter")
        End Select

        ' TE DHENAT
        Dim teDhena As String =
            txtEmri.Text & "," &
            txtMbiemri.Text & "," &
            txtNumri.Text & "," &
            ComboBox1.Text & "," &
            gjinia & "," &
            txtProblematika.Text & "," &
            txtVendbanimi.Text & "," &
            statusi

        ' SHTO NE LISTE
        klientet.Add(teDhena)
        Problematika.Items.Add(teDhena)

        ' RUAN NE FILE
        File.AppendAllText("klientet.txt", teDhena & Environment.NewLine)

        MessageBox.Show("Klienti u ruajt me sukses!")

        ' PASTRIM
        txtEmri.Clear()
        txtMbiemri.Clear()
        txtNumri.Clear()
        txtProblematika.Clear()
        txtVendbanimi.Clear()

        ComboBox1.SelectedIndex = -1

        RadioButton1.Checked = False
        RadioButton2.Checked = False
        chkRregullt.Checked = False

    End Sub

    Private Sub btnFshi_Click(sender As Object, e As EventArgs) Handles btnFshi.Click

        If Problematika.SelectedIndex >= 0 Then

            klientet.RemoveAt(Problematika.SelectedIndex)
            Problematika.Items.RemoveAt(Problematika.SelectedIndex)

            File.WriteAllLines("klientet.txt", klientet)

            MessageBox.Show("Klienti u fshi!")

        Else
            MessageBox.Show("Zgjidh nje klient nga lista!")
        End If

    End Sub

End Class