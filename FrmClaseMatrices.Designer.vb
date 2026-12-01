<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmClaseMatrices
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
        Me.ColAlumno = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ColNota = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TxtAlumno = New System.Windows.Forms.TextBox()
        Me.TxtNota = New System.Windows.Forms.TextBox()
        Me.BtnCargar = New System.Windows.Forms.Button()
        Me.Grid2 = New System.Windows.Forms.DataGridView()
        Me.Col1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Col3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TxtCliente = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtFila = New System.Windows.Forms.TextBox()
        Me.TxtColumna = New System.Windows.Forms.TextBox()
        Me.BtnVender = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.CmbFila = New System.Windows.Forms.ComboBox()
        Me.CmbColumna = New System.Windows.Forms.ComboBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Grid2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Grid1
        '
        Me.Grid1.AllowUserToAddRows = False
        Me.Grid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grid1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ColAlumno, Me.ColNota})
        Me.Grid1.Location = New System.Drawing.Point(29, 68)
        Me.Grid1.Name = "Grid1"
        Me.Grid1.Size = New System.Drawing.Size(276, 136)
        Me.Grid1.TabIndex = 0
        '
        'ColAlumno
        '
        Me.ColAlumno.HeaderText = "Alumno"
        Me.ColAlumno.Name = "ColAlumno"
        '
        'ColNota
        '
        Me.ColNota.HeaderText = "Nota"
        Me.ColNota.Name = "ColNota"
        '
        'TxtAlumno
        '
        Me.TxtAlumno.Location = New System.Drawing.Point(29, 42)
        Me.TxtAlumno.Name = "TxtAlumno"
        Me.TxtAlumno.Size = New System.Drawing.Size(249, 20)
        Me.TxtAlumno.TabIndex = 0
        '
        'TxtNota
        '
        Me.TxtNota.Location = New System.Drawing.Point(273, 42)
        Me.TxtNota.Name = "TxtNota"
        Me.TxtNota.Size = New System.Drawing.Size(100, 20)
        Me.TxtNota.TabIndex = 2
        '
        'BtnCargar
        '
        Me.BtnCargar.Location = New System.Drawing.Point(389, 42)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Size = New System.Drawing.Size(75, 23)
        Me.BtnCargar.TabIndex = 3
        Me.BtnCargar.Text = "Cargar"
        Me.BtnCargar.UseVisualStyleBackColor = True
        '
        'Grid2
        '
        Me.Grid2.AllowUserToAddRows = False
        Me.Grid2.AllowUserToDeleteRows = False
        Me.Grid2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grid2.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Col1, Me.Col2, Me.Col3})
        Me.Grid2.Location = New System.Drawing.Point(352, 115)
        Me.Grid2.Name = "Grid2"
        Me.Grid2.ReadOnly = True
        Me.Grid2.Size = New System.Drawing.Size(355, 275)
        Me.Grid2.TabIndex = 4
        '
        'Col1
        '
        Me.Col1.HeaderText = "Columna 0"
        Me.Col1.Name = "Col1"
        Me.Col1.ReadOnly = True
        '
        'Col2
        '
        Me.Col2.HeaderText = "Columna 1"
        Me.Col2.Name = "Col2"
        Me.Col2.ReadOnly = True
        '
        'Col3
        '
        Me.Col3.HeaderText = "Columna 2"
        Me.Col3.Name = "Col3"
        Me.Col3.ReadOnly = True
        '
        'TxtCliente
        '
        Me.TxtCliente.Location = New System.Drawing.Point(489, 89)
        Me.TxtCliente.Name = "TxtCliente"
        Me.TxtCliente.Size = New System.Drawing.Size(181, 20)
        Me.TxtCliente.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(486, 73)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Cliente"
        '
        'TxtFila
        '
        Me.TxtFila.Location = New System.Drawing.Point(676, 89)
        Me.TxtFila.Name = "TxtFila"
        Me.TxtFila.Size = New System.Drawing.Size(100, 20)
        Me.TxtFila.TabIndex = 7
        '
        'TxtColumna
        '
        Me.TxtColumna.Location = New System.Drawing.Point(782, 89)
        Me.TxtColumna.Name = "TxtColumna"
        Me.TxtColumna.Size = New System.Drawing.Size(100, 20)
        Me.TxtColumna.TabIndex = 8
        '
        'BtnVender
        '
        Me.BtnVender.Location = New System.Drawing.Point(866, 134)
        Me.BtnVender.Name = "BtnVender"
        Me.BtnVender.Size = New System.Drawing.Size(128, 23)
        Me.BtnVender.TabIndex = 9
        Me.BtnVender.Text = "Vender"
        Me.BtnVender.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(684, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(23, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Fila"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(779, 68)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(48, 13)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "Columna"
        '
        'CmbFila
        '
        Me.CmbFila.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbFila.FormattingEnabled = True
        Me.CmbFila.Location = New System.Drawing.Point(201, 309)
        Me.CmbFila.Name = "CmbFila"
        Me.CmbFila.Size = New System.Drawing.Size(121, 21)
        Me.CmbFila.TabIndex = 12
        '
        'CmbColumna
        '
        Me.CmbColumna.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbColumna.FormattingEnabled = True
        Me.CmbColumna.Location = New System.Drawing.Point(201, 369)
        Me.CmbColumna.Name = "CmbColumna"
        Me.CmbColumna.Size = New System.Drawing.Size(121, 21)
        Me.CmbColumna.TabIndex = 13
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(88, 432)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(240, 150)
        Me.DataGridView1.TabIndex = 14
        '
        'FrmClaseMatrices
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1006, 608)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.CmbColumna)
        Me.Controls.Add(Me.CmbFila)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.BtnVender)
        Me.Controls.Add(Me.TxtColumna)
        Me.Controls.Add(Me.TxtFila)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtCliente)
        Me.Controls.Add(Me.Grid2)
        Me.Controls.Add(Me.BtnCargar)
        Me.Controls.Add(Me.TxtNota)
        Me.Controls.Add(Me.TxtAlumno)
        Me.Controls.Add(Me.Grid1)
        Me.Name = "FrmClaseMatrices"
        Me.Text = "FrmClaseMatrices"
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Grid2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Grid1 As DataGridView
    Friend WithEvents ColAlumno As DataGridViewTextBoxColumn
    Friend WithEvents ColNota As DataGridViewTextBoxColumn
    Friend WithEvents TxtAlumno As TextBox
    Friend WithEvents TxtNota As TextBox
    Friend WithEvents BtnCargar As Button
    Friend WithEvents Grid2 As DataGridView
    Friend WithEvents TxtCliente As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtFila As TextBox
    Friend WithEvents TxtColumna As TextBox
    Friend WithEvents BtnVender As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Col1 As DataGridViewTextBoxColumn
    Friend WithEvents Col2 As DataGridViewTextBoxColumn
    Friend WithEvents Col3 As DataGridViewTextBoxColumn
    Friend WithEvents CmbFila As ComboBox
    Friend WithEvents CmbColumna As ComboBox
    Friend WithEvents DataGridView1 As DataGridView
End Class
