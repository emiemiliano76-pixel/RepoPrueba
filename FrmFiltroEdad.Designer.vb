<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFiltroEdad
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
        Me.CmbClasifiacion = New System.Windows.Forms.ComboBox()
        Me.ListReporteCompleto = New System.Windows.Forms.ListBox()
        Me.BtnFiltrar = New System.Windows.Forms.Button()
        Me.Txt1 = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'BtnCargar
        '
        Me.BtnCargar.Location = New System.Drawing.Point(180, 12)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Size = New System.Drawing.Size(85, 46)
        Me.BtnCargar.TabIndex = 0
        Me.BtnCargar.Text = "Cargar"
        Me.BtnCargar.UseVisualStyleBackColor = True
        '
        'CmbClasifiacion
        '
        Me.CmbClasifiacion.FormattingEnabled = True
        Me.CmbClasifiacion.Location = New System.Drawing.Point(271, 224)
        Me.CmbClasifiacion.Name = "CmbClasifiacion"
        Me.CmbClasifiacion.Size = New System.Drawing.Size(159, 21)
        Me.CmbClasifiacion.TabIndex = 1
        '
        'ListReporteCompleto
        '
        Me.ListReporteCompleto.FormattingEnabled = True
        Me.ListReporteCompleto.Location = New System.Drawing.Point(271, 12)
        Me.ListReporteCompleto.Name = "ListReporteCompleto"
        Me.ListReporteCompleto.Size = New System.Drawing.Size(400, 160)
        Me.ListReporteCompleto.TabIndex = 2
        '
        'BtnFiltrar
        '
        Me.BtnFiltrar.Location = New System.Drawing.Point(448, 223)
        Me.BtnFiltrar.Name = "BtnFiltrar"
        Me.BtnFiltrar.Size = New System.Drawing.Size(161, 21)
        Me.BtnFiltrar.TabIndex = 3
        Me.BtnFiltrar.Text = "Clasificar"
        Me.BtnFiltrar.UseVisualStyleBackColor = True
        '
        'Txt1
        '
        Me.Txt1.Location = New System.Drawing.Point(2, 26)
        Me.Txt1.Name = "Txt1"
        Me.Txt1.Size = New System.Drawing.Size(170, 20)
        Me.Txt1.TabIndex = 4
        '
        'FrmFiltroEdad
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Txt1)
        Me.Controls.Add(Me.BtnFiltrar)
        Me.Controls.Add(Me.ListReporteCompleto)
        Me.Controls.Add(Me.CmbClasifiacion)
        Me.Controls.Add(Me.BtnCargar)
        Me.Name = "FrmFiltroEdad"
        Me.Text = "FrmFiltroEdad"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnCargar As Button
    Friend WithEvents CmbClasifiacion As ComboBox
    Friend WithEvents ListReporteCompleto As ListBox
    Friend WithEvents BtnFiltrar As Button
    Friend WithEvents Txt1 As TextBox
End Class
