Public Class Form1

    'Aca es un {area de declaracion de variables publicas a {este formulario pero privada para el sistema
    Private Mouse As String = ""


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim Mouse As String



        MsgBox("Hola Mundo")

    End Sub

    Private Sub BtnSumar_Click(sender As Object, e As EventArgs) Handles BtnSumar.Click


        ' Esto es un procedimiento de suma
        '  Call Sumar()

    End Sub




    Private Sub BtnSumar_LostFocus(sender As Object, e As EventArgs) Handles BtnSumar.LostFocus
        Mouse = "jasjasd"
        Call Sumar()

        TxtNro1.Focus()
    End Sub

    Private Sub Sumar()


        Dim A As Integer
        Dim B As Integer
        Dim Resultado As Integer

        A = TxtNro1.Text
        B = TxtNro2.Text

        Resultado = A + B

        MsgBox(Resultado)

    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Nro1 As Integer
        Dim Nro2 As Integer
        Dim Resultado As Integer

        Nro1 = CDbl(TxtNro1.Text)
        Nro2 = CDbl(TxtNro2.Text)

        Resultado = Nro1 - Nro2

        MsgBox(Resultado)
        Dim proteina As String = Nro1 & " - " & Nro2 & " = " & Resultado

        ListBox1.Items.Add(proteina)

    End Sub

    Private Sub BtnDivision_Click(sender As Object, e As EventArgs) Handles BtnDivision.Click
        Dim Nro1 As Integer
        Dim Nro2 As Integer
        Dim Resultado As Integer

        Nro1 = CDbl(TxtNro1.Text)
        Nro2 = CDbl(TxtNro2.Text)

        Resultado = Nro1 / Nro2

        MsgBox(Resultado)
        Dim proteina As String = Nro1 & " - " & Nro2 & " = " & Resultado


        'Visualbasic.net
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim A As Integer
        Dim B As Integer
        Dim Resultado As Integer

        A = TxtNro1.Text
        B = TxtNro2.Text

        Resultado = A * B

        MsgBox(Resultado)


    End Sub






    Private Function CalcularNeto(Importe As Double, PorcIva As Double) As Double

    End Function

    Private Sub Guardar()

        'Aca haremos un procedimiento de persistencia


    End Sub



    Private Sub BtnDivision_LostFocus(sender As Object, e As EventArgs) Handles BtnDivision.LostFocus
        Dim A As Integer
        Dim B As Integer
        Dim Resultado As Integer

        A = TxtNro1.Text
        B = TxtNro2.Text

        Resultado = A / B

        MsgBox(Resultado)
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load



    End Sub



    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Function Emiliano(a As Integer, b As Integer) As Integer

        Return (a + b)

    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim resultado As Integer

        resultado = Emiliano(10, 15)

        MsgBox("El resultado de la suma en la funcion es: " & resultado)

    End Sub

    Private Function SumarNumeros(numero1 As Double, numero2 As Double) As Double
        Dim resultado As Double = numero1 + numero2
        ' La diferencia entre procedimiento que en este caso me devuelve la respuesta con el mismo nombre
        Return resultado
    End Function


    Public Function SumaPublica(a As Integer, b As Integer) As Integer

        Return (a + b)

    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Dim Numero As Integer

        Numero = Val(369855)

        MsgBox("El numero ingresado es :" & Numero)

    End Sub
End Class

' Sacar la duda si podemos aplicar una variable, y constante
' int: almacenan numeros enteros, no decimales 
'float: almacenan  numeros decimales
'bool: almacenan un valor logico entre verdadero o falso
'String: almacenan cadenas de texto
'array:  listas donde cada elemento es una variable del mismo tipo a  las demas.





