Imports System.Drawing.Imaging
Imports System.Windows.Forms

Public Class MDIPrincipal

    Private Sub ShowNewForm(ByVal sender As Object, ByVal e As EventArgs)
        ' Cree una nueva instancia del formulario secundario.
        Dim ChildForm As New System.Windows.Forms.Form
        ' Conviértalo en un elemento secundario de este formulario MDI antes de mostrarlo.
        ChildForm.MdiParent = Me

        m_ChildFormNumber += 1
        ChildForm.Text = "Ventana " & m_ChildFormNumber

        ChildForm.Show()
    End Sub

    Private Sub OpenFile(ByVal sender As Object, ByVal e As EventArgs)
        Dim OpenFileDialog As New OpenFileDialog
        OpenFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        OpenFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*"
        If (OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            Dim FileName As String = OpenFileDialog.FileName
            ' TODO: agregue código aquí para abrir el archivo.
        End If
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim SaveFileDialog As New SaveFileDialog
        SaveFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        SaveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*"

        If (SaveFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            Dim FileName As String = SaveFileDialog.FileName
            ' TODO: agregue código aquí para guardar el contenido actual del formulario en un archivo.
        End If
    End Sub


    Private Sub ExitToolsStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.Close()
    End Sub

    Private Sub CutToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Utilice My.Computer.Clipboard para insertar el texto o las imágenes seleccionadas en el Portapapeles
    End Sub

    Private Sub CopyToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Utilice My.Computer.Clipboard para insertar el texto o las imágenes seleccionadas en el Portapapeles
    End Sub

    Private Sub PasteToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        'Utilice My.Computer.Clipboard.GetText() o My.Computer.Clipboard.GetData para recuperar la información del Portapapeles.
    End Sub





    Private Sub CascadeToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.Cascade)
    End Sub

    Private Sub TileVerticalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.TileVertical)
    End Sub

    Private Sub TileHorizontalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.TileHorizontal)
    End Sub

    Private Sub ArrangeIconsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Me.LayoutMdi(MdiLayout.ArrangeIcons)
    End Sub

    Private Sub CloseAllToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Cierre todos los formularios secundarios del principal.
        For Each ChildForm As Form In Me.MdiChildren
            ChildForm.Close()
        Next
    End Sub

    Private m_ChildFormNumber As Integer

    Private Sub Form1ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Form1ToolStripMenuItem.Click

        Dim F As New Form1

        F.Show()

    End Sub

    Private Sub ObjetosComunesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ObjetosComunesToolStripMenuItem.Click
        Dim F As New FrmObjetosComunesvb

        F.ShowDialog()

    End Sub

    Private Sub CalculadoraToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CalculadoraToolStripMenuItem.Click
        Dim F As New FRMcalculadora
        F.ShowDialog()

    End Sub

    Private Sub VectoresYFORToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VectoresYFORToolStripMenuItem.Click

        Dim F As New FrmVectoresYFor

        F.ShowDialog()




    End Sub

    Private Sub NotasEjercicioToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NotasEjercicioToolStripMenuItem.Click

        Dim EM As New NOTAS
        EM.ShowDialog()

    End Sub

    Private Sub VectorEnCadenaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VectorEnCadenaToolStripMenuItem.Click

        Dim EM As New FrmVectorEnString
        EM.ShowDialog()

    End Sub

    Private Sub VectorEnEspejoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VectorEnEspejoToolStripMenuItem.Click

        Dim EM As New FrmVectorEspejo
        EM.ShowDialog()

    End Sub

    Private Sub SalirToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalirToolStripMenuItem.Click
        End
    End Sub

    Private Sub MatricesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MatricesToolStripMenuItem.Click

    End Sub

    Private Sub Clase1ToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Clase1ToolStripMenuItem.Click
        Dim EM As New FrmClaseMatrices
        EM.ShowDialog()
    End Sub


    Private Sub VectorArterialToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VectorArterialToolStripMenuItem.Click
        Dim Art As New FrmVectoresPrecion
        Art.ShowDialog()
    End Sub

    Private Sub VectorAreopuertoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VectorAreopuertoToolStripMenuItem.Click
        Dim Vec As New FrmVectorAreopuerto
        Vec.ShowDialog()
    End Sub

    Private Sub EjercicioSumaDeDiagonalToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EjercicioSumaDeDiagonalToolStripMenuItem.Click
        Dim Suma As New FrmMatrizSumaDiag
        Suma.ShowDialog()
    End Sub

    Private Sub ClaseOperadoresLogicosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClaseOperadoresLogicosToolStripMenuItem.Click
        Dim F As New FrmOperadoresLogicos

        F.ShowDialog()


    End Sub

    Private Sub ProcedimientosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProcedimientosToolStripMenuItem.Click
        Dim E1 As New FrmProcedimientos
        E1.ShowDialog()



    End Sub

    Private Sub MDIPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub VelocimetroToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VelocimetroToolStripMenuItem.Click
        Dim Velocimetro As New FrmVelocimetro
        Velocimetro.ShowDialog()

    End Sub

    Private Sub DescuentoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DescuentoToolStripMenuItem.Click
        Dim Descuento As New FrmDescuento
        Descuento.ShowDialog()

    End Sub

    Private Sub StockToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StockToolStripMenuItem.Click
        Dim Stock As New FrmVectores2
        Stock.ShowDialog()
    End Sub

    Private Sub ClasificadorDeEdadesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClasificadorDeEdadesToolStripMenuItem.Click
        Dim Edad As New FrmFiltroEdad
        Edad.ShowDialog()

    End Sub
End Class
