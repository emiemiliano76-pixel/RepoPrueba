Public Class FrmFiltroEdad
    Dim VectorEdades(9) As Integer
    Dim PosicionVector As Integer

    Dim ValentinoVariable As Integer
    Public Emiliano As Integer 'Asi se declara una variable publica


    Private Sub BtnCargar_Click(sender As Object, e As EventArgs) Handles BtnCargar.Click

        'Dim cantidad As Integer

        If PosicionVector > 9 Then

            MsgBox("Ya se cargo la cantidad de edades conrrespondientes")

            Exit Sub

        End If

        Try

            VectorEdades(PosicionVector) = Val(Txt1.Text) 'Guardar la edad en el vec

            PosicionVector = PosicionVector + 1 'Aumentar Posicio
            'cantidad = cantidad + 1

            ListReporteCompleto.Items.Add(Txt1.Text)

            Txt1.Clear() ' limpiar el txt
            Txt1.Focus() ' darle el focus de nuevo al txt  

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try



    End Sub

    Private Sub BtnFiltrar_Click(sender As Object, e As EventArgs) Handles BtnFiltrar.Click
        Dim Recorrer As Integer
        Dim Descripcion As String
        Dim Edad As Integer


        CmbClasifiacion.Items.Clear()
        ListReporteCompleto.Items.Clear()

        Try

            For Recorrer = 0 To 9

                Descripcion = " Persona " & Recorrer & " - Edad: " & VectorEdades(Recorrer)
                Edad = VectorEdades(Recorrer)

                If (Edad >= 18) And (Edad <= 30) Then

                    CmbClasifiacion.Items.Add(Descripcion)

                Else
                    ListReporteCompleto.Items.Add(Descripcion & " - Fuera de rango")

                End If
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try


    End Sub

    Private Sub FrmFiltroEdad_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class