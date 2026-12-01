Imports System.Linq.Expressions
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.ComTypes
Imports System.Timers

Public Class NOTAS
    Dim V(25) As Integer
    Dim contador As Integer = 0



    Private Sub NOTAS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("4")
        ComboBox1.Items.Add("7")
        ComboBox1.Items.Add("1")
    End Sub

    Private Sub BTNnotas_Click(sender As Object, e As EventArgs) Handles BTNnotas.Click
        Dim A As Integer = 0
        Dim Finford As Integer = 13
        Dim contador As Integer = 0

        For A = 1 To Finford

            contador = contador + 2

            MsgBox(A)

        Next

    End Sub


    Private Sub Listnotas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Listnotas.SelectedIndexChanged

    End Sub

    Private Sub TxtNro0_TextChanged(sender As Object, e As EventArgs) Handles TxtNro0.TextChanged
        'If Trim(TxtNro0.Text) = "" Then
        '    TxtNro0.Text = 0

        'End If

        'If contador > 24 Then

        '    MsgBox("Supero el numero de almunos cargados")
        '    Exit Sub

        'End If
    End Sub

    Private Sub BTNcargar_Click(sender As Object, e As EventArgs) Handles BTNcargar.Click
        Dim valor As Integer  'Esto es una declaración de variable
        Dim maximo As Integer = 10





        If Trim(TxtNro0.Text) = "" Then

            TxtNro0.Text = 0

        End If


        If contador > 24 Then

            MsgBox("Supero el numero de notas de alumnos cargados")
            Exit Sub

        End If

        valor = CInt(TxtNro0.Text) 'arriba el valor

        If valor > 10 Then
            MsgBox("El valor ingresado no debe ser mayor a 10")
            Exit Sub
        End If

        If valor <= 0 Then
            MsgBox("El valor ingresado no debe ser menor a 0")

            Exit Sub

        End If


        V(contador) = valor

        contador = contador + 1

        TxtNro0.Clear()
        TxtNro0.Focus()


        CargarListnotas()
        ControlarNotas()

        'TxtNro0.Focus()
    End Sub
    Private Sub CargarListnotas()

        'Declaramos una variable NOTA para diferenciar y que sea de facil comprension

        Dim Nota As Integer = 0
        'Con esta linea de codigo, limpiamos el ListBox
        Listnotas.Items.Clear()


        Dim P As Integer
        'Recorremos el contador para tomar los índices del vector
        For P = 0 To contador
            'Ahora asignamos a la variable nota el valor del vector en el índice P (en este caso)
            Nota = V(P)
            'Si nota es mayor a cero, agregamos al listBox
            If Nota > 0 Then
                'Esta línea agrega un items al listbox
                Listnotas.Items.Add(Nota)
            End If

        Next

    End Sub


    Private Sub ControlarNotas()

        Dim Aprobados As Integer
        Dim NoAprobados As Integer
        Dim Promedio As Double
        Dim A As Integer
        Dim Suma As Integer
        Dim Cantidad As Integer
        Dim NotaMasAlta As Double
        Dim NotaMasBaja As Double
        Dim ValorNota As Integer
        Dim NotaMasAltaDeAprobados As Integer
        Dim NotaMasBajaDeAprobados As Integer
        Dim NotaMasAltaDeNoAprobados As Integer
        Dim NotaMasBajaDeNoAprobados As Integer

        For A = 0 To 24  'aca se inicia el conteo de notas de los alumnos

            If V(A) = 0 Then
                GoTo Saltar
            End If

            'If V(A) >= 400 And V(A) <= 2000 Then

            'End If
            If A = 0 Then 'Aca se que es el PRIMER valor leido
                NotaMasBaja = V(A)
                NotaMasAlta = V(A)
            End If

            Cantidad = Cantidad + 1

            Dim Z As Integer

            Aprobados = 0
            NoAprobados = 0
            Dim VN As Integer


            For Z = 0 To 24

                VN = V(Z)

                If VN >= 6 And VN <> 0 Then



                    If Aprobados = 0 Then
                        NotaMasBajaDeAprobados = V(Z)
                        NotaMasAltaDeAprobados = V(Z)
                    End If

                    If VN > NotaMasAltaDeAprobados Then
                        NotaMasAltaDeAprobados = VN
                    End If


                    If VN < NotaMasBajaDeAprobados Then
                        NotaMasBajaDeAprobados = VN
                    End If
                    Aprobados = Aprobados + 1

                End If

                If VN < 6 And VN <> 0 Then

                    If NoAprobados = 0 Then
                        NotaMasAltaDeNoAprobados = VN
                        NotaMasBajaDeNoAprobados = VN
                    End If

                    If VN > NotaMasAltaDeNoAprobados And VN <> 0 Then
                        NotaMasAltaDeNoAprobados = VN
                    End If

                    If VN < NotaMasBajaDeNoAprobados And VN <> 0 Then
                        NotaMasBajaDeNoAprobados = VN
                    End If

                    If VN > 0 Then
                        NoAprobados = NoAprobados + 1
                    End If

                End If
            Next
            Suma = Suma + V(A)


            If V(A) < NotaMasBaja Then
                NotaMasBaja = V(A)
            End If

            If V(A) > NotaMasAlta Then
                NotaMasAlta = V(A)
            End If


Saltar:
        Next

        Promedio = Math.Round(Suma / Cantidad, 2) 'Esto es para redondear

        LblAprobado.Text = "Cantidad De alumnos aprobados: " & Aprobados

        LblNoAprobado.Text = "Cantidad de alumnos NO aprobados: " & NoAprobados

        LblPromedio.Text = "Promedio en total en alumnos: " & Promedio

        LblNotamasalta.Text = "La nota mas alta es de: " & NotaMasAlta

        Lblnotamasbaja.Text = "La nota mas baja es de: " & NotaMasBaja

        LblNotamasaltaA.Text = "La nota mas alta de los aprobados es de : " & NotaMasAltaDeAprobados

        LblNotamasBajaA.Text = "La nota mas baja de los aprobado es de : " & NotaMasBajaDeAprobados

        LblNotamasaltaNO.Text = "La nota mas alta de los no aprobados es de : " & NotaMasAltaDeNoAprobados

        LblNotamasbajaN.Text = "La nota mas baja de los no aprobados es de : " & NotaMasBajaDeNoAprobados



        'Los aprobados son los que tienen nota mayor o igual a 6
        'No aprobados, menor a 6
        'Calcular promedio

    End Sub

    Private Sub BTNmodificar_Click(sender As Object, e As EventArgs) Handles BTNmodificar.Click

        Dim Indice As Integer

        Dim NuevoNumero As Integer

        Indice = Val(InputBox("Indique el valor del INDICIE", "DEL CERO AL DIEZ", 0))
        NuevoNumero = Val(InputBox("Ingrese un valor entero", "cualquiera", 0))

        V(Indice) = NuevoNumero

        Call CargarListnotas()


    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs)

        Dim X As Integer
        Dim Y As Integer

        For X = 0 To 4
            For Y = 0 To 7

            Next
        Next

    End Sub

    Private Sub Label2_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles LblNotamasalta.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim V(19) As String

        V(0) = "VELOSO"
        V(1) = "MOLY"
        V(2) = "COLITA"
        V(4) = "MIKI"

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged

    End Sub
End Class