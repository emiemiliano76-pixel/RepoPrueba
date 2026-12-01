<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmObjetosComunesvb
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.CmbLista = New System.Windows.Forms.ComboBox()
        Me.TxtDescripcion = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BtnCargarCombo = New System.Windows.Forms.Button()
        Me.BtnVerIndice = New System.Windows.Forms.Button()
        Me.LstLista = New System.Windows.Forms.ListBox()
        Me.Grid1 = New System.Windows.Forms.DataGridView()
        Me.Nombre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Nombre2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MonthCalendar1 = New System.Windows.Forms.MonthCalendar()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CmbLista
        '
        Me.CmbLista.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.CmbLista.FormattingEnabled = True
        Me.CmbLista.Location = New System.Drawing.Point(77, 47)
        Me.CmbLista.Name = "CmbLista"
        Me.CmbLista.Size = New System.Drawing.Size(193, 21)
        Me.CmbLista.TabIndex = 2
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TxtDescripcion.Location = New System.Drawing.Point(77, 9)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.Size = New System.Drawing.Size(193, 20)
        Me.TxtDescripcion.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Cliente:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(32, 50)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Label2"
        '
        'BtnCargarCombo
        '
        Me.BtnCargarCombo.Location = New System.Drawing.Point(304, 9)
        Me.BtnCargarCombo.Name = "BtnCargarCombo"
        Me.BtnCargarCombo.Size = New System.Drawing.Size(129, 37)
        Me.BtnCargarCombo.TabIndex = 1
        Me.BtnCargarCombo.Text = "Cargar combo"
        Me.BtnCargarCombo.UseVisualStyleBackColor = True
        '
        'BtnVerIndice
        '
        Me.BtnVerIndice.Location = New System.Drawing.Point(77, 80)
        Me.BtnVerIndice.Name = "BtnVerIndice"
        Me.BtnVerIndice.Size = New System.Drawing.Size(129, 46)
        Me.BtnVerIndice.TabIndex = 4
        Me.BtnVerIndice.Text = "Ver Indice"
        Me.BtnVerIndice.UseVisualStyleBackColor = True
        '
        'LstLista
        '
        Me.LstLista.FormattingEnabled = True
        Me.LstLista.Location = New System.Drawing.Point(77, 132)
        Me.LstLista.Name = "LstLista"
        Me.LstLista.Size = New System.Drawing.Size(193, 173)
        Me.LstLista.TabIndex = 5
        '
        'Grid1
        '
        Me.Grid1.AllowUserToAddRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Grid1.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.Grid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Grid1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Nombre, Me.Nombre2})
        Me.Grid1.Location = New System.Drawing.Point(304, 119)
        Me.Grid1.Name = "Grid1"
        Me.Grid1.Size = New System.Drawing.Size(320, 293)
        Me.Grid1.TabIndex = 6
        '
        'Nombre
        '
        Me.Nombre.HeaderText = "Descripción"
        Me.Nombre.Name = "Nombre"
        '
        'Nombre2
        '
        Me.Nombre2.HeaderText = "Columna 2"
        Me.Nombre2.Name = "Nombre2"
        '
        'MonthCalendar1
        '
        Me.MonthCalendar1.Location = New System.Drawing.Point(676, 26)
        Me.MonthCalendar1.Name = "MonthCalendar1"
        Me.MonthCalendar1.TabIndex = 7
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = "00/00/0000"
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(450, 26)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(202, 20)
        Me.DateTimePicker1.TabIndex = 8
        '
        'FrmObjetosComunesvb
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1057, 641)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.MonthCalendar1)
        Me.Controls.Add(Me.Grid1)
        Me.Controls.Add(Me.LstLista)
        Me.Controls.Add(Me.BtnVerIndice)
        Me.Controls.Add(Me.BtnCargarCombo)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtDescripcion)
        Me.Controls.Add(Me.CmbLista)
        Me.Name = "FrmObjetosComunesvb"
        Me.Text = "FrmObjetosComunesvb"
        CType(Me.Grid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CmbLista As ComboBox
    Friend WithEvents TxtDescripcion As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnCargarCombo As Button
    Friend WithEvents BtnVerIndice As Button
    Friend WithEvents LstLista As ListBox
    Friend WithEvents Grid1 As DataGridView
    Friend WithEvents Nombre As DataGridViewTextBoxColumn
    Friend WithEvents Nombre2 As DataGridViewTextBoxColumn
    Friend WithEvents MonthCalendar1 As MonthCalendar
    Friend WithEvents DateTimePicker1 As DateTimePicker
End Class
