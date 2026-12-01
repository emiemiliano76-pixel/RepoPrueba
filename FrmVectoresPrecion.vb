Public Class FrmVectoresPrecion
    Dim V(11) As Integer
    Dim A As Integer 'A carga pacientes 
    Dim Paciente As Integer
    Private Sub FrmVectoresPrecion_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BtnCargar_Click(sender As Object, e As EventArgs) Handles BtnCargar.Click

        If A >= 11 Then

            MsgBox("cargo la cantidad total")

            Exit Sub

        End If


        If Trim(TxtNro0.Text) = "" Then

            TxtNro0.Text = 0

        End If



        V(A) = Val(TxtNro0.Text)
        cargarListPacientes()
        TxtNro0.Clear()
        TxtNro0.Focus()

    End Sub

    Private Sub cargarListPacientes()


        ListPacientes.Items.Add(V(A))

        V(A) = Val(TxtNro0.Text)

        A = A + 1

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles BtnVerificar.Click
        'No debe poder verificar si el vector NO esta lleno - 20/07/202
        Dim I As Integer 'el I recorre el vector para que se verifique

        If A >= 11 Then


            ListPacientes.Items.Clear()

            For I = 0 To 11

                If V(I) >= 90 And V(I) <= 120 Then

                    ListPacientes.Items.Add(V(I) & " - NORMAL")

                End If

                If V(I) < 90 Then

                    ListPacientes.Items.Add(V(I) & "- BAJO ")
                End If



                If V(I) > 120 Then

                    ListPacientes.Items.Add(V(I) & "- ALTO")


                End If

            Next
        Else

            MsgBox("falta pacientes por cargar,carge todos y luego verifique")
        End If

    End Sub




    'Ejemplo de como debe quedar en el list

    '130 - Alto
    '90 - bajo

End Class