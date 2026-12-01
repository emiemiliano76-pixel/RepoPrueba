<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDescuento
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
        Me.BTNcargar = New System.Windows.Forms.Button()
        Me.Txt1 = New System.Windows.Forms.TextBox()
        Me.ListPrecios = New System.Windows.Forms.ListBox()
        Me.BtnFiltrar = New System.Windows.Forms.Button()
        Me.BtnQR = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'BTNcargar
        '
        Me.BTNcargar.Location = New System.Drawing.Point(36, 62)
        Me.BTNcargar.Name = "BTNcargar"
        Me.BTNcargar.Size = New System.Drawing.Size(112, 53)
        Me.BTNcargar.TabIndex = 0
        Me.BTNcargar.Text = "Cargar Precios"
        Me.BTNcargar.UseVisualStyleBackColor = True
        '
        'Txt1
        '
        Me.Txt1.Location = New System.Drawing.Point(12, 12)
        Me.Txt1.Multiline = True
        Me.Txt1.Name = "Txt1"
        Me.Txt1.Size = New System.Drawing.Size(136, 31)
        Me.Txt1.TabIndex = 1
        '
        'ListPrecios
        '
        Me.ListPrecios.FormattingEnabled = True
        Me.ListPrecios.Location = New System.Drawing.Point(154, 12)
        Me.ListPrecios.Name = "ListPrecios"
        Me.ListPrecios.Size = New System.Drawing.Size(423, 303)
        Me.ListPrecios.TabIndex = 2
        '
        'BtnFiltrar
        '
        Me.BtnFiltrar.Location = New System.Drawing.Point(594, 12)
        Me.BtnFiltrar.Name = "BtnFiltrar"
        Me.BtnFiltrar.Size = New System.Drawing.Size(112, 53)
        Me.BtnFiltrar.TabIndex = 3
        Me.BtnFiltrar.Text = "Filtrar Ofertas"
        Me.BtnFiltrar.UseVisualStyleBackColor = True
        '
        'BtnQR
        '
        Me.BtnQR.Location = New System.Drawing.Point(634, 163)
        Me.BtnQR.Name = "BtnQR"
        Me.BtnQR.Size = New System.Drawing.Size(165, 71)
        Me.BtnQR.TabIndex = 4
        Me.BtnQR.Text = "QR"
        Me.BtnQR.UseVisualStyleBackColor = True
        '
        'FrmDescuento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BtnQR)
        Me.Controls.Add(Me.BtnFiltrar)
        Me.Controls.Add(Me.ListPrecios)
        Me.Controls.Add(Me.Txt1)
        Me.Controls.Add(Me.BTNcargar)
        Me.Name = "FrmDescuento"
        Me.Text = "FrmDescuento"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BTNcargar As Button
    Friend WithEvents Txt1 As TextBox
    Friend WithEvents ListPrecios As ListBox
    Friend WithEvents BtnFiltrar As Button
    Friend WithEvents BtnQR As Button
End Class
