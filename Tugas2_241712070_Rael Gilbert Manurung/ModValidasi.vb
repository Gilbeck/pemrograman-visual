Public Module ModValidasi

    Public Function KodeBukuValid(kode As String) As Boolean

        kode = kode.Trim()

        If kode.Length <> 6 Then
            Return False
        End If

        If Not kode.StartsWith("BK",
            StringComparison.OrdinalIgnoreCase) Then
            Return False
        End If

        For i As Integer = 2 To 5
            If kode(i) < "0"c OrElse kode(i) > "9"c Then
                Return False
            End If
        Next

        Return True

    End Function

End Module
