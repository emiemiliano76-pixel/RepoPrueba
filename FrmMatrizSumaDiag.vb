Public Class FrmMatrizSumaDiag

    Private Sub FrmMatrizSumaDiag_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim Matriz(3, 3) As Integer
        CargarGrid1()
    End Sub

    Private Sub BtnCargarNm_Click(sender As Object, e As EventArgs) Handles BtnCargarNm.Click
        Dim F As Integer
        Dim C As Integer

        Try

            F = Val(TxtNumeroDeFila.Text)
            C = Val(TxtNumeroDeColumna.Text)

            If TxtNumero.Text = "" Then TxtNumero.Text = 0

            If Val(TxtNumero.Text) = 0 Then
                MsgBox("Debe ingresar n{umeros válidos mayores a cero")
            End If

            Grid1.Rows(F).Cells(C).Value = CInt(TxtNumero.Text)


            TxtNumeroDeColumna.Text = ""
            TxtNumeroDeFila.Text = ""
            TxtNumero.Focus()

        Catch ex As Exception
            MsgBox(ex.Message & " -  " & ex.HelpLink)
        End Try




    End Sub
    Private Sub CargarGrid1()
        Dim I As Integer
        For I = 0 To 2
            Grid1.Rows.Add("", "", "")
        Next
    End Sub

    Private Sub BtnSuma_Click(sender As Object, e As EventArgs) Handles BtnSuma.Click
        Dim Suma As Integer
        Dim Filas As Integer
        Dim Columna As Integer

        Try
            Suma = 0
            If TxtNumeroDeFila.Text = "" Then TxtNumeroDeFila.Text = 0
            If TxtNumeroDeColumna.Text = "" Then TxtNumeroDeColumna.Text = 0

            Columna = CInt(TxtNumeroDeColumna.Text)
            Filas = CInt(TxtNumeroDeFila.Text)


            For Filas = 0 To 2 'aca hago que recorra toda la fila

                For Columna = 0 To 2 'aca hafo que recorra toda la columna 

                    If Columna = Filas Then 'aca digo, Si columna es igual a fila entonces suma.

                        Suma = Suma + Val(Grid1.Rows(Filas).Cells(Columna).Value)


                    End If

                Next
            Next
            MsgBox("la suma de la diagonal es: " & Suma)

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub TxtNumeroDeFila_TextChanged(sender As Object, e As EventArgs) Handles TxtNumeroDeFila.TextChanged

    End Sub
End Class