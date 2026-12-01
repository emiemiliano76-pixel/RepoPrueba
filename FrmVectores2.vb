Imports System.Net.Configuration

Public Class FrmVectores2
    Dim VectorProducto(9) As String
    Dim VectorStock(9) As Integer
    Dim Posicion As Integer
    Private Sub FrmVectores2_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        VectorProducto(0) = "Arroz"
        VectorProducto(1) = "Azucar"
        VectorProducto(2) = "Fideos"
        VectorProducto(3) = "Manteca"
        VectorProducto(4) = "Leche"
        VectorProducto(5) = "Yerba"
        VectorProducto(6) = " Atun"
        VectorProducto(7) = "Carnes"
        VectorProducto(8) = "Aceites"
        VectorProducto(9) = "Legumbres"

        For Indice = 0 To 9
            ListHistorial.Items.Add(VectorProducto(Indice))
        Next

        LblProducto.Text = "Ingrese stock para: " & VectorProducto(Posicion)



    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbProductos.SelectedIndexChanged

    End Sub

    Private Sub BtnCargar_Click(sender As Object, e As EventArgs) Handles BtnCargar.Click


        'If Posicion > 9 Then
        '    MsgBox("Ya cargo la cantidad de productos", MsgBoxStyle.Critical)
        '    Exit Sub
        'End If


        'VectorStock(Posicion) = Val(CmbProductos.Text)
        'Posicion = Posicion + 1


        'If Posicion < 9 Then
        '    LblProducto.Text = "Ingrese Stock para: " & VectorProducto(Posicion)
        'Else
        '    LblProducto.Text = "Todo los productos fueron cargados correctamente" & VectorProducto(Posicion)

        'End If


        'CmbProductos.Items.Clear()

        Dim i As Integer
        Dim Producto As String

        For i = 0 To 9

            Producto = VectorProducto(i)
            VectorStock(i) = InputBox(Producto, "Ingrese el stock de...")

        Next

    End Sub

    Private Sub BtnAlertas_Click(sender As Object, e As EventArgs) Handles BtnAlertas.Click
        Dim Indice As Integer
        Dim Descripcion As String
        CmbProductos.Items.Clear()

        For Indice = 0 To 9
            Descripcion = VectorProducto(Indice) & " - Stock: " & VectorStock(Indice)

            If VectorStock(Indice) >= 1 And VectorStock(Indice) <= 5 Then

                CmbProductos.Items.Add(Descripcion)
            End If
            'ListHistorial.Items.Add(Descripcion)
        Next

    End Sub
End Class