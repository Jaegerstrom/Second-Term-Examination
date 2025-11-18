Imports Microsoft.VisualBasic.Devices

Public Class Form1

    Public Class Artwork
        Public Property Title As String
        Public Property Artist As String
        Public Property Price As String
        Public Property Category As String
    End Class

    Dim artworks As New List(Of Artwork)

    Private Sub btnAddArtwork_Click(sender As Object, e As EventArgs) Handles btnAddArtwork.Click
        Try
            If txtTitle.Text.Trim = "" Or txtArtist.Text.Trim = "" Or txtPrice.Text.Trim = "" Then
                MessageBox.Show("Please fill out all fields.")
                Exit Sub
            End If

            Dim a As New Artwork
            a.Title = txtTitle.Text.Trim
            a.Artist = txtArtist.Text.Trim
            a.Price = Decimal.Parse(txtPrice.Text.Trim)
            a.Category = cmbCategory.SelectedItem.ToString()

            artworks.Add(a)
            UpdateDisplay()

            txtTitle.Clear()
            txtArtist.Clear()
            txtPrice.Clear()
            cmbCategory.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Invalid input.")
        End Try
    End Sub

    Private Sub UpdateDisplay()
        dgvArtworks.Rows.Clear()

        For Each a In artworks
            dgvArtworks.Rows.Add(a.Title, a.Artist, a.Category, a.Price.ToString("N2"))
        Next
    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click
        If artworks.Count = 0 Then
            MessageBox.Show("No artworks recorded.")
            Exit Sub
        End If

        Dim total As Integer = artworks.Count
        Dim averagePrice As Decimal = artworks.Average(Function(a) a.Price)

        Dim highest = artworks.OrderByDescending(Function(a) a.Price).First()
        Dim lowest = artworks.OrderBy(Function(a) a.Price).First()

        Dim categoryGroups = artworks.GroupBy(Function(a) a.Category)

        Dim result As String = ""
        result &= "Total Artworks: " & total & Environment.NewLine
        result &= "Average Price: " & averagePrice.ToString("N2") & Environment.NewLine
        result &= "Highest Price: " & highest.Title & " by " & highest.Artist & " (" & highest.Price.ToString("N2") & ")" & Environment.NewLine
        result &= "Lowest Price: " & lowest.Title & " by " & lowest.Artist & " (" & lowest.Price.ToString("N2") & ")" & Environment.NewLine
        result &= Environment.NewLine & "Artworks per Category:" & Environment.NewLine

        For Each grp In categoryGroups
            result &= grp.Key & ": " & grp.Count() & Environment.NewLine
        Next

        MessageBox.Show(result)
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        artworks.Clear()
        dgvArtworks.Rows.Clear()
    End Sub

End Class
