<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmVectoresPrecion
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
        Me.ListPacientes = New System.Windows.Forms.ListBox()
        Me.BtnCargar = New System.Windows.Forms.Button()
        Me.Lebel1 = New System.Windows.Forms.Label()
        Me.TxtNro0 = New System.Windows.Forms.TextBox()
        Me.BtnVerificar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'ListPacientes
        '
        Me.ListPacientes.FormattingEnabled = True
        Me.ListPacientes.Location = New System.Drawing.Point(-1, 3)
        Me.ListPacientes.Name = "ListPacientes"
        Me.ListPacientes.Size = New System.Drawing.Size(149, 394)
        Me.ListPacientes.TabIndex = 0
        '
        'BtnCargar
        '
        Me.BtnCargar.Location = New System.Drawing.Point(154, 177)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Size = New System.Drawing.Size(150, 40)
        Me.BtnCargar.TabIndex = 1
        Me.BtnCargar.Text = "CargarValorDePacientes"
        Me.BtnCargar.UseVisualStyleBackColor = True
        '
        'Lebel1
        '
        Me.Lebel1.AutoSize = True
        Me.Lebel1.Location = New System.Drawing.Point(196, 22)
        Me.Lebel1.Name = "Lebel1"
        Me.Lebel1.Size = New System.Drawing.Size(96, 13)
        Me.Lebel1.TabIndex = 3
        Me.Lebel1.Text = "Valor del Paciente "
        '
        'TxtNro0
        '
        Me.TxtNro0.Location = New System.Drawing.Point(177, 38)
        Me.TxtNro0.Name = "TxtNro0"
        Me.TxtNro0.Size = New System.Drawing.Size(127, 20)
        Me.TxtNro0.TabIndex = 6
        '
        'BtnVerificar
        '
        Me.BtnVerificar.Location = New System.Drawing.Point(154, 249)
        Me.BtnVerificar.Name = "BtnVerificar"
        Me.BtnVerificar.Size = New System.Drawing.Size(150, 40)
        Me.BtnVerificar.TabIndex = 7
        Me.BtnVerificar.Text = "Verificar"
        Me.BtnVerificar.UseVisualStyleBackColor = True
        '
        'FrmVectoresPrecion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BtnVerificar)
        Me.Controls.Add(Me.TxtNro0)
        Me.Controls.Add(Me.Lebel1)
        Me.Controls.Add(Me.BtnCargar)
        Me.Controls.Add(Me.ListPacientes)
        Me.Name = "FrmVectoresPrecion"
        Me.Text = "FrmVectoresPrecion"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ListPacientes As ListBox
    Friend WithEvents BtnCargar As Button
    Friend WithEvents Lebel1 As Label
    Friend WithEvents TxtNro0 As TextBox
    Friend WithEvents BtnVerificar As Button
End Class
