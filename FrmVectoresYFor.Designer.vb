<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmVectoresYFor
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
        Me.Button1 = New System.Windows.Forms.Button()
        Me.BtnVector = New System.Windows.Forms.Button()
        Me.BtnCargarVector = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtNro = New System.Windows.Forms.TextBox()
        Me.LstVector = New System.Windows.Forms.ListBox()
        Me.BtnModificarValor = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(610, 27)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(178, 45)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "FOR Ejemplo"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'BtnVector
        '
        Me.BtnVector.Location = New System.Drawing.Point(610, 78)
        Me.BtnVector.Name = "BtnVector"
        Me.BtnVector.Size = New System.Drawing.Size(178, 49)
        Me.BtnVector.TabIndex = 1
        Me.BtnVector.Text = "Vector Ejempl"
        Me.BtnVector.UseVisualStyleBackColor = True
        '
        'BtnCargarVector
        '
        Me.BtnCargarVector.Location = New System.Drawing.Point(210, 8)
        Me.BtnCargarVector.Name = "BtnCargarVector"
        Me.BtnCargarVector.Size = New System.Drawing.Size(124, 56)
        Me.BtnCargarVector.TabIndex = 2
        Me.BtnCargarVector.Text = "Cargar Vector"
        Me.BtnCargarVector.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Numero:"
        '
        'TxtNro
        '
        Me.TxtNro.Location = New System.Drawing.Point(65, 27)
        Me.TxtNro.Name = "TxtNro"
        Me.TxtNro.Size = New System.Drawing.Size(100, 20)
        Me.TxtNro.TabIndex = 4
        '
        'LstVector
        '
        Me.LstVector.FormattingEnabled = True
        Me.LstVector.Location = New System.Drawing.Point(15, 78)
        Me.LstVector.Name = "LstVector"
        Me.LstVector.Size = New System.Drawing.Size(177, 238)
        Me.LstVector.TabIndex = 5
        '
        'BtnModificarValor
        '
        Me.BtnModificarValor.Location = New System.Drawing.Point(210, 78)
        Me.BtnModificarValor.Name = "BtnModificarValor"
        Me.BtnModificarValor.Size = New System.Drawing.Size(139, 68)
        Me.BtnModificarValor.TabIndex = 6
        Me.BtnModificarValor.Text = "Modificar Valor"
        Me.BtnModificarValor.UseVisualStyleBackColor = True
        '
        'FrmVectoresYFor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.BtnModificarValor)
        Me.Controls.Add(Me.LstVector)
        Me.Controls.Add(Me.TxtNro)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnCargarVector)
        Me.Controls.Add(Me.BtnVector)
        Me.Controls.Add(Me.Button1)
        Me.Name = "FrmVectoresYFor"
        Me.Text = "FrmVectoresYFor"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents BtnVector As Button
    Friend WithEvents BtnCargarVector As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtNro As TextBox
    Friend WithEvents LstVector As ListBox
    Friend WithEvents BtnModificarValor As Button
End Class
