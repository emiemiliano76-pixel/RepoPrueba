Public Class FrmOperadoresLogicos
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim Edad As Integer
        Dim Carnet As String
        Dim TieneSeguro As String

        Edad = InputBox("Ingrese EDAD", "", 0)
        Carnet = InputBox("Tiene Carnet?", "Ingrese S o N", "S")
        TieneSeguro = InputBox("Tiene Carnet?", "Ingrese S o N", "S")



        If Edad >= 18 And Carnet = "S" And TieneSeguro = "S" Then
            MsgBox("El conductor est{a habilitado para conducir", MsgBoxStyle.Exclamation)
        Else
            MsgBox("El conductor NO Está habilitado para conducir", MsgBoxStyle.Critical)
        End If



    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim P As Boolean

        P = True

        MsgBox(Not P)

    End Sub

    Private Sub FrmOperadoresLogicos_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class