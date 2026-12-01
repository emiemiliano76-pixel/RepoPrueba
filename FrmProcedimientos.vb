Public Class FrmProcedimientos
    Dim T(5) As Integer
    Dim Resultado As Integer

    Private Sub FrmProcedimientos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("OCUPADO")
        ComboBox1.Items.Add("LIBRE")


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim P As Double
        'P = CalcularPromedio(10, 7, 6, 8, 4)
        'MsgBox("El promedio de las notas es: " & P)

        Dim Importe As Double
        Dim ImpConIva As Double

        'Importe = InputBox("Imgrese importe sin IVA", "Agregar Iva", 0)

        Importe = ModFunciones.InputB

        ImpConIva = AgregarIva(Importe)


        MsgBox("El importe final es: " & FormatNumber(ImpConIva, 2))

    End Sub


    Private Function CalcularPromedio(A As Integer, B As Integer, C As Integer, D As Integer, E As Integer) As Double

        Dim Promedio As Double

        Promedio = (A + B + C + D + E) / 5

        Return Promedio

    End Function

    Private Function AgregarIva(Importe As Double) As Double

        Const Iva As Double = 0.21
        Dim ImporteConIva As Double

        ImporteConIva = Math.Round(Importe + (Importe * Iva), 2)

        Return ImporteConIva

    End Function


End Class