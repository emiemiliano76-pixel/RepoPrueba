Imports System.Drawing.Text

Public Class FRMcalculadora

    Private lista As Object
    Private txtPantalla As Object
    Public Property CmbLista As Object
    Public Property TxtDescripcion As Object

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles SUMA.Click
        Dim Nro1 As Double
        Dim Nro2 As Double
        Dim Resultado As Double

        Nro1 = CDbl(TxtNro1.Text)
        Nro2 = CDbl(TxtNro2.Text)

        Resultado = Nro1 + Nro2


        MsgBox(Resultado)

        Dim proteina As String = Nro1 & " + " & Nro2 & " = " & Resultado

        ListBox1.Items.Add(proteina)

    End Sub

    Private Sub RESTA_Click(sender As Object, e As EventArgs) Handles RESTA.Click
        Dim Nro1 As Double
        Dim Nro2 As Double
        Dim Resultado As Double

        Nro1 = CDbl(TxtNro1.Text)
        Nro2 = CDbl(TxtNro2.Text)

        Resultado = Nro1 - Nro2

        MsgBox(Resultado)
        Dim proteina As String = Nro1 & " - " & Nro2 & " = " & Resultado

        ListBox1.Items.Add(proteina)




    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles DIVISION.Click
        Dim Nro1 As Double
        Dim Nro2 As Double
        Dim Resultado As Double

        Nro1 = CDbl(TxtNro1.Text)
        Nro2 = CDbl(TxtNro2.Text)

        Resultado = Nro1 / Nro2

        MsgBox(Resultado)
        Dim proteina As String = Nro1 & " / " & Nro2 & " = " & Resultado

        ListBox1.Items.Add(proteina)




    End Sub

    Private Sub MULTIPLICACION_Click(sender As Object, e As EventArgs) Handles MULTIPLICACION.Click
        Dim Nro1 As Double
        Dim Nro2 As Double
        Dim Resultado As Double
        Nro1 = CDbl(TxtNro1.Text)
        Nro2 = CDbl(TxtNro2.Text)

        Resultado = Nro1 * Nro2

        MsgBox(Resultado)
        Dim proteina As String = Nro1 & " * " & Nro2 & " = " & Resultado

        ListBox1.Items.Add(proteina)


    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Cadena1 As String
        Dim Cadena2 As String
        Dim Cadenas As String

        Cadena1 = "Emi"
        Cadena2 = "Veloso"

        Cadenas = Cadena1 & " - " & Cadena2

        MsgBox(Cadenas)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim apellido As String = "    Veloso    "
        Dim apellidolimpio As String = Trim(apellido)



        MsgBox(apellidolimpio)

    End Sub

    Private Sub Button2_GotFocus(sender As Object, e As EventArgs) Handles Button2.GotFocus

    End Sub

    Private Sub Button2_MouseDoubleClick(sender As Object, e As MouseEventArgs) Handles Button2.MouseDoubleClick
        Dim apellido As String = "    Veloso    "
        Dim apellidolimpio As String = Trim(apellido)

        MsgBox(apellidolimpio)

    End Sub

    Private Sub Button2_Move(sender As Object, e As EventArgs) Handles Button2.Move
        Dim apellido As String = "    Veloso    "
        Dim apellidolimpio As String = Trim(apellido)

        MsgBox(apellidolimpio)

    End Sub



    Private Sub Algo()


        Dim edad As Integer = 0
        Dim Cadena As String = ""

        If Trim(TxtNro3.Text) = "" Then
            TxtNro3.Text = 0
        Else
            edad = CInt(TxtNro3.Text)
        End If


        If 1 = 1 Then

        End If



        MsgBox("La edad ingresada es: " & edad)


    End Sub

    Private Sub BtnAlgo_Click(sender As Object, e As EventArgs) Handles BtnAlgo.Click

        Call Algo()


    End Sub

    Private Sub FRMcalculadora_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

' Nro2 As Double
'Dim Resultado As Double

'Nro2 = CDbl(TxtNro2.Text)

'Resultado = Nro1 + Nro2

'If (Condicion) = True Then
'Algun codigo
'Else
'Codigo en caso de resultado negativo
' End If





