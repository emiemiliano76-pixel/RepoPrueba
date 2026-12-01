Imports System.Collections.Concurrent
Imports System.Linq.Expressions
Imports System.Runtime.CompilerServices
Imports System.Windows

Public Class FrmDescuento
    Dim Vector(14) As Double ' guarda los precios reales

    Dim Precios As Integer 'guarda la posicion donde se ubica esos precios 
    Private Sub FrmDescuento_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub BTNcargar_Click(sender As Object, e As EventArgs) Handles BTNcargar.Click

        If Precios > 14 Then
            MsgBox("La lista de precios esta completa,", MsgBoxStyle.Critical)
            Exit Sub
        End If

        Vector(Precios) = Val(Txt1.Text)

        ListPrecios.Items.Add(Vector(Precios))

        Precios = Precios + 1
        Txt1.Focus()
        Txt1.Clear()



    End Sub

    Private Sub BtnFiltrar_Click(sender As Object, e As EventArgs) Handles BtnFiltrar.Click
        Dim Indice As Integer
        Dim PrecioConDescuento As Double
        Dim Porcentaje As Double
        Dim ImpSinDesc As Double
        Dim Descripcion As String

        Porcentaje = 10
        ListPrecios.Items.Clear()

        For Indice = 0 To 14

            ImpSinDesc = Vector(Indice)

            If ImpSinDesc <= 5000 Or ImpSinDesc >= 30000 Then
                PrecioConDescuento = ImpSinDesc - (ImpSinDesc * Porcentaje / 100)

                Descripcion = "Producto " & Indice & " Precio: " & ImpSinDesc & " - Precio Con Descuento: " & PrecioConDescuento

                If ImpSinDesc > 0 Then
                    ListPrecios.Items.Add(Descripcion)
                End If


            End If
        Next


    End Sub

    Private Sub BtnQR_Click(sender As Object, e As EventArgs) Handles BtnQR.Click
        Dim Q As New Qr
        Dim Rta As Boolean
        Dim Ruta As String
        Ruta = "C:\Users\fanti\Desktop\Qr.jpg"

        Rta = Q.GenerarQR("Holaaaa papu, hoy jugas gta?", Ruta, 1, 4, 2)


    End Sub
End Class