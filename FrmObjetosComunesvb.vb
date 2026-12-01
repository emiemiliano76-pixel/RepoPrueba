Public Class FrmObjetosComunesvb


    Public Sub BtnCargarCombo_Click(sender As Object, e As EventArgs) Handles BtnCargarCombo.Click

        'TRIM: Funcion de cadena que elimina espacios de izquierda y derecha

        If TxtDescripcion.Text.Trim <> "" Then
            CmbLista.Items.Add(TxtDescripcion.Text.Trim)
            LstLista.Items.Add(TxtDescripcion.Text.Trim)
            Grid1.Rows.Add(TxtDescripcion.Text.Trim, "COLUMNA 2")
        End If




    End Sub

    Private Sub BtnVerIndice_Click(sender As Object, e As EventArgs) Handles BtnVerIndice.Click

        MsgBox("Se seleccionó el elemento " & CmbLista.Text & " con el índice " & CmbLista.SelectedIndex)

    End Sub

    Private Sub LstLista_SelectedIndexChanged(sender As Object, e As EventArgs) Handles LstLista.SelectedIndexChanged

    End Sub

    Private Sub FrmObjetosComunesvb_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub MonthCalendar1_DateChanged(sender As Object, e As DateRangeEventArgs) Handles MonthCalendar1.DateChanged

    End Sub
End Class