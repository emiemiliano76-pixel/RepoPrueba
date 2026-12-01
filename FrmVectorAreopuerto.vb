Public Class FrmVectorAreopuerto
    Dim V(19) As String
    Dim A As Integer



    Private Sub BtnCargar_Click(sender As Object, e As EventArgs) Handles BtnCargar.Click
        If A > 19 Then
            MsgBox("Ya cargo la cantidad maxima de pasajeros")
        Else
            V(A) = TxtnombrePasajero.Text
            'Lst1.Items.Add(V(A))
            Cargarlst1()
            A = A + 1
        End If

        TxtnombrePasajero.Clear()
        TxtnombrePasajero.Focus()



    End Sub


    Private Sub Cargarlst1()
        Dim Numero As Integer

        Lst1.Items.Clear()

        For Numero = 0 To 19


            If V(Numero) <> "" Then 'aca agrego a la listbox


                Lst1.Items.Add(V(Numero))



            End If



        Next
    End Sub

    Private Sub BtnModificar_Click(sender As Object, e As EventArgs) Handles BtnModificar.Click

        Dim temporal As String
        Dim asiento1 As String
        Dim asiento2 As String

        asiento1 = Val(TxtAsiento1.Text) 'esto guarda los numeros de asiento que escribio el unsuario en las cajas de texto
        asiento2 = Val(TxtAsiento2.Text)


        temporal = V(asiento1) 'esto guarda el nombre del pasajero que esta en el asiento 1
        V(asiento1) = V(asiento2) 'aca se gurda el numero del primer asiento
        V(asiento2) = temporal





        Cargarlst1()
        TxtAsiento1.Clear()
        TxtAsiento1.Focus()
        TxtAsiento2.Clear()
        TxtAsiento2.Focus()


    End Sub

    Private Sub FrmVectorAreopuerto_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub NombreDelPasajero_Click(sender As Object, e As EventArgs) Handles NombreDelPasajero.Click

    End Sub









End Class