<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMatrizSumaDiag
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Grid1 = New System.Windows.Forms.DataGridView()
        Me.Columna1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Columna2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Columna3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BtnSuma = New System.Windows.Forms.Button()
        Me.TxtNumeroDeFila = New System.Windows.Forms.TextBox()
        Me.BtnCargarNm = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtNumeroDeColumna = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtNumero = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Grid1
        '
        Me.Grid1.AllowUserToAddRows = False
        Me.Grid1.AllowUserToDeleteRows = False
        Me.Grid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grid1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Columna1, Me.Columna2, Me.Columna3})
        Me.Grid1.Location = New System.Drawing.Point(12, 12)
        Me.Grid1.Name = "Grid1"
        Me.Grid1.ReadOnly = True
        Me.Grid1.Size = New System.Drawing.Size(345, 150)
        Me.Grid1.TabIndex = 0
        Me.Grid1.TabStop = False
        '
        'Columna1
        '
        Me.Columna1.Frozen = True
        Me.Columna1.HeaderText = "Columna0"
        Me.Columna1.Name = "Columna1"
        Me.Columna1.ReadOnly = True
        '
        'Columna2
        '
        Me.Columna2.Frozen = True
        Me.Columna2.HeaderText = "Columna1"
        Me.Columna2.Name = "Columna2"
        Me.Columna2.ReadOnly = True
        '
        'Columna3
        '
        Me.Columna3.HeaderText = "Columna2"
        Me.Columna3.Name = "Columna3"
        Me.Columna3.ReadOnly = True
        '
        'BtnSuma
        '
        Me.BtnSuma.Location = New System.Drawing.Point(363, 79)
        Me.BtnSuma.Name = "BtnSuma"
        Me.BtnSuma.Size = New System.Drawing.Size(177, 49)
        Me.BtnSuma.TabIndex = 1
        Me.BtnSuma.Text = "BtnSumar"
        Me.BtnSuma.UseVisualStyleBackColor = True
        '
        'TxtNumeroDeFila
        '
        Me.TxtNumeroDeFila.Location = New System.Drawing.Point(462, 53)
        Me.TxtNumeroDeFila.Name = "TxtNumeroDeFila"
        Me.TxtNumeroDeFila.Size = New System.Drawing.Size(122, 20)
        Me.TxtNumeroDeFila.TabIndex = 2
        '
        'BtnCargarNm
        '
        Me.BtnCargarNm.Location = New System.Drawing.Point(546, 79)
        Me.BtnCargarNm.Name = "BtnCargarNm"
        Me.BtnCargarNm.Size = New System.Drawing.Size(177, 49)
        Me.BtnCargarNm.TabIndex = 4
        Me.BtnCargarNm.Text = "BtnCargarNumero"
        Me.BtnCargarNm.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(459, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(23, 13)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Fila"
        '
        'TxtNumeroDeColumna
        '
        Me.TxtNumeroDeColumna.Location = New System.Drawing.Point(600, 53)
        Me.TxtNumeroDeColumna.Name = "TxtNumeroDeColumna"
        Me.TxtNumeroDeColumna.Size = New System.Drawing.Size(115, 20)
        Me.TxtNumeroDeColumna.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(597, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(48, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Columna"
        '
        'TxtNumero
        '
        Me.TxtNumero.Location = New System.Drawing.Point(374, 53)
        Me.TxtNumero.Name = "TxtNumero"
        Me.TxtNumero.Size = New System.Drawing.Size(82, 20)
        Me.TxtNumero.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(374, 27)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 13)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Numero"
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.DataGridViewTextBoxColumn2, Me.DataGridViewTextBoxColumn3})
        Me.DataGridView1.Location = New System.Drawing.Point(321, 240)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.Size = New System.Drawing.Size(345, 150)
        Me.DataGridView1.TabIndex = 9
        Me.DataGridView1.TabStop = False
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.Frozen = True
        Me.DataGridViewTextBoxColumn1.HeaderText = "Columna0"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.Frozen = True
        Me.DataGridViewTextBoxColumn2.HeaderText = "Columna1"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.HeaderText = "Columna2"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'FrmMatrizSumaDiag
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TxtNumero)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TxtNumeroDeColumna)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnCargarNm)
        Me.Controls.Add(Me.TxtNumeroDeFila)
        Me.Controls.Add(Me.BtnSuma)
        Me.Controls.Add(Me.Grid1)
        Me.Name = "FrmMatrizSumaDiag"
        Me.Text = "FrmMatrizSumaDiag"
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Grid1 As DataGridView
    Friend WithEvents BtnSuma As Button
    Friend WithEvents TxtNumeroDeFila As TextBox
    Friend WithEvents BtnCargarNm As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtNumeroDeColumna As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Columna1 As DataGridViewTextBoxColumn
    Friend WithEvents Columna2 As DataGridViewTextBoxColumn
    Friend WithEvents Columna3 As DataGridViewTextBoxColumn
    Friend WithEvents TxtNumero As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
End Class
