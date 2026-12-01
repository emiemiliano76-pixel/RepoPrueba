Public Class FrmClaseMatrices
    Private Sub BtnCargar_Click(sender As Object, e As EventArgs) Handles BtnCargar.Click

        Grid1.Rows.Add(TxtAlumno.Text, TxtNota.Text)

        TxtAlumno.Text = ""
        TxtNota.Text = ""

        TxtAlumno.Focus()

    End Sub

    Private Sub FrmClaseMatrices_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Siempre siempre siempre, se declara primero la FILA y despues la COLUMNA
        'Nunca dimensionar una matriz pensando que primero va la columna y despues la fila
        Dim Matriz(3, 3) As String
        Dim Vector(3) As String


        Call AgregoFilasGrid2()

        Call CargarCombro()

    End Sub

    Private Sub CargarCombro()

        Dim I As Integer

        For I = 0 To 2
            CmbFila.Items.Add(I)
        Next

    End Sub

    Private Sub AgregoFilasGrid2()

        Dim i As Integer

        For i = 0 To 2

            Grid2.Rows.Add("", "", "")

        Next

    End Sub

    Private Sub BtnVender_Click(sender As Object, e As EventArgs) Handles BtnVender.Click
        Dim F As Integer
        Dim C As Integer

        F = CInt(TxtFila.Text)
        C = CInt(TxtColumna.Text)

        If Grid2.Rows(F).Cells(C).Value <> "" Then
            MsgBox("El asiento ingresado ya esta ocupado, por favor seleccione otro", MsgBoxStyle.Critical, "")
            Exit Sub
        End If

        Grid2.Rows(F).Cells(C).Value = TxtCliente.Text

        'Como se entiende esto?
        'Row para fila, Cells para la columna

        'Grid2.rows(F).Cells(C).Value = TxtCliente.Text En este caso, el txt carga a la grilla
        'TxtCliente.Text = Grid2.Rows(F).Cells(C).Value En este caso, la grilla carga al txt

    End Sub

    Private Sub Grid1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grid1.CellContentClick

    End Sub

    Private Sub Grid2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles Grid2.CellContentClick

    End Sub

    Private Sub TxtFila_TextChanged(sender As Object, e As EventArgs) Handles TxtFila.TextChanged

    End Sub

    Private Sub TxtCliente_TextChanged(sender As Object, e As EventArgs) Handles TxtCliente.TextChanged

    End Sub
End Class