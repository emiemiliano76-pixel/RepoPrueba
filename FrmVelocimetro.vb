Public Class FrmVelocimetro
    Dim Vector(19) As Integer
    Dim PocicionVector As Integer

    Private Structure clientes

        Dim IdCliente As Integer
        Dim descripcion As String
        Dim fechaNac As Date

        ''hola


    End Structure






    Private Sub FrmVelocimetro_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call CargarComboVelocidad()
        'CargaListVehiculos()
    End Sub

    Private Sub CargarComboVelocidad()
        For Suma = 40 To 100 Step 5 ' se agrega el for aca pq cuando se inicia el programa lo ejecuta al inciar el programa.
            CMBVelocidad.Items.Add(Suma)
        Next
    End Sub

    Private Sub BtnCargarValores_Click(sender As Object, e As EventArgs) Handles BtnCargarValores.Click


        If PocicionVector > 19 Then

            MsgBox("Cargo la maxima cantidad de vehiculos,")

            Exit Sub

        End If


        Vector(PocicionVector) = CInt(CMBVelocidad.Text)

        CargaListVehiculos()

        PocicionVector = PocicionVector + 1

    End Sub

    Private Sub BtnProcesar_Click(sender As Object, e As EventArgs) Handles BtnProcesar.Click
        Dim Indice As Integer
        Dim Contador As Integer
        Dim Velocidad As Integer

        ListVehiculos.Items.Clear()

        For Indice = 0 To 19

            Velocidad = Vector(Indice)

            If Velocidad > 60 And Velocidad <= 80 Then

                Contador = Contador + 1
                ListVehiculos.Items.Add("Vehículo " & Indice & ": " & Vector(Indice) & " km/h -> Infracción Moderada")
                'Contador = Contador + 1
                If Velocidad > 80 Then
                    ListVehiculos.Items.Add("Vehiculo " & Indice & ": " & Vector(Indice) & " Km/h -> Infraccion alta")
                End If
            End If

        Next
        Label1.Text = "Total de vehiculos en infracciones: " & Contador



    End Sub

    Private Sub CargaListVehiculos()

        ListVehiculos.Items.Add(Vector(PocicionVector))

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim xFecha As String

        xFecha = ArmoFecha(10, 11, 2026)

        MessageBox.Show("La fecha es: " & xFecha)

    End Sub


    Private Function ArmoFecha(ByVal Dia As Integer, ByVal Mes As Integer, ByVal Anio As Integer) As Date

        Dim Fecha As New DateTime(Anio, Mes, Dia)

        Return Fecha


    End Function

    Private Sub DesarmoFecha(ByVal Fecha As String, ByRef Dia As String, ByRef Mes As String, ByRef Anio As String)

        Dim xFecha As DateTime = CDate(Fecha)

        Dim mDia As Integer = xFecha.Day
        Dim mMes As Integer = xFecha.Month
        Dim xAnio As Integer = xFecha.Year


        Dia = mDia
        Mes = mMes
        Anio = xAnio

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim nDia As Integer, nMes As Integer, nAnio As Integer

        DesarmoFecha(Date.Now, nDia, nMes, nAnio)


        Dim M As String

        M = "El día es: " & nDia
        M += Chr(13)
        M += Chr(13)
        M += "El mes es: " & nMes
        M += Chr(13)
        M += Chr(13)
        M += "El año es: " & nAnio

        MsgBox(M)



    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Emi As clientes

        Emi.IdCliente = 1
        Emi.descripcion = "falta"
        Emi.fechaNac = "26/12/1900"

        MsgBox("el Id cliente es " & Emi.IdCliente)

        MsgBox("La descripcion es" & Emi.descripcion)

        MsgBox("FechadeNacimiento" & Emi.fechaNac)



    End Sub
End Class