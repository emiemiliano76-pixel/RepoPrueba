<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmVectores2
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
        Me.BtnCargar = New System.Windows.Forms.Button()
        Me.BtnAlertas = New System.Windows.Forms.Button()
        Me.CmbProductos = New System.Windows.Forms.ComboBox()
        Me.LblProducto = New System.Windows.Forms.Label()
        Me.ListHistorial = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'BtnCargar
        '
        Me.BtnCargar.Location = New System.Drawing.Point(563, 12)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Size = New System.Drawing.Size(225, 94)
        Me.BtnCargar.TabIndex = 0
        Me.BtnCargar.Text = "Cargar Productos"
        Me.BtnCargar.UseVisualStyleBackColor = True
        '
        'BtnAlertas
        '
        Me.BtnAlertas.Location = New System.Drawing.Point(563, 124)
        Me.BtnAlertas.Name = "BtnAlertas"
        Me.BtnAlertas.Size = New System.Drawing.Size(225, 94)
        Me.BtnAlertas.TabIndex = 1
        Me.BtnAlertas.Text = "Generar Alertas"
        Me.BtnAlertas.UseVisualStyleBackColor = True
        '
        'CmbProductos
        '
        Me.CmbProductos.FormattingEnabled = True
        Me.CmbProductos.Location = New System.Drawing.Point(583, 337)
        Me.CmbProductos.Name = "CmbProductos"
        Me.CmbProductos.Size = New System.Drawing.Size(163, 21)
        Me.CmbProductos.TabIndex = 2
        '
        'LblProducto
        '
        Me.LblProducto.AutoSize = True
        Me.LblProducto.Location = New System.Drawing.Point(592, 321)
        Me.LblProducto.Name = "LblProducto"
        Me.LblProducto.Size = New System.Drawing.Size(50, 13)
        Me.LblProducto.TabIndex = 3
        Me.LblProducto.Text = "Producto"
        '
        'ListHistorial
        '
        Me.ListHistorial.FormattingEnabled = True
        Me.ListHistorial.Location = New System.Drawing.Point(26, 47)
        Me.ListHistorial.Name = "ListHistorial"
        Me.ListHistorial.Size = New System.Drawing.Size(209, 342)
        Me.ListHistorial.TabIndex = 4
        '
        'FrmVectores2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ListHistorial)
        Me.Controls.Add(Me.LblProducto)
        Me.Controls.Add(Me.CmbProductos)
        Me.Controls.Add(Me.BtnAlertas)
        Me.Controls.Add(Me.BtnCargar)
        Me.Name = "FrmVectores2"
        Me.Text = "FrmVectores2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnCargar As Button
    Friend WithEvents BtnAlertas As Button
    Friend WithEvents CmbProductos As ComboBox
    Friend WithEvents LblProducto As Label
    Friend WithEvents ListHistorial As ListBox
End Class
