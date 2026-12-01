Public Class FrmVectorEspejo
    Dim V(9) As Integer
    Dim B As Integer
    Dim contador As Integer


    Private Sub BtnCargarVector_Click(sender As Object, e As EventArgs) Handles BtnCargarVector.Click


        CargarLst1()

    End Sub


    Private Sub CargarLst1()

        'If B > 9 Then
        '    MsgBox("Ya cargo la cantidad maxima de numeors")
        '    Exit Sub
        'End If

        'Dim Emi As String

        'If Emi = "4" Or Emi = "7" Then


        'End If

        'Validar que no ingrese un CERO o MENOR A CER0

        V(B) = Val(TextBox1.Text)

        Lst1.Items.Add(V(B))

        B = B + 1

    End Sub



    Private Sub BtnEspejar_Click(sender As Object, e As EventArgs) Handles BtnEspejar.Click

        Dim I As Integer
        Dim K As Integer
        K = 9

        LstEspejo.Items.Clear()

        For I = 0 To 9



            LstEspejo.Items.Add(V(K))



        Next


    End Sub

    Private Sub FrmVectorEspejo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged

    End Sub
End Class