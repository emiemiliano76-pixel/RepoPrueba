Public Class FrmVectorEnString
    Dim V(9) As Integer
    Dim B As Integer
    Dim contador As Integer

    Private Sub BtnCargarVector_Click(sender As Object, e As EventArgs) Handles BtnCargarVector.Click
        Dim I As Integer

        For I = 0 To 9
            If V(I) = TextBox1.Text Then
                MsgBox("Ese número ya existe.")
                Exit Sub

            End If
        Next


        If contador > 9 Then

        End If

        V(B) = TextBox1.Text

        Lst1.Items.Add(V(B))

        TextBox1.Clear()

        B = B + 1



        CargarListNumero()
    End Sub

    Private Sub CargarListNumero()
        Dim I As Integer

        For I = 0 To 9


            If V(I) = Val(TextBox1.Text) Then

                MsgBox("La posición del vector es: " & I)
                Exit Sub

            End If

        Next

        MsgBox("No se encontro la posiscion del vector")



        TextBox1.Clear()
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click

        'Dim I As Integer

        'For I = 0 To 9


        '    If V(I) = Val(TextBox1.Text) Then

        '        MsgBox("La posición del vector es: " & I)
        '        Exit Sub

        '    End If

        'Next

        'MsgBox("No se encontro la posiscion del vector")



        'TextBox1.Clear()
    End Sub

    Private Sub FrmVectorEnString_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Lst1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Lst1.SelectedIndexChanged

    End Sub
End Class
