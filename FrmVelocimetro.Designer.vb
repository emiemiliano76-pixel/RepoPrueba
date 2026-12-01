<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmVelocimetro
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.BtnCargarValores = New System.Windows.Forms.Button()
        Me.CMBVelocidad = New System.Windows.Forms.ComboBox()
        Me.BtnProcesar = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ListVehiculos = New System.Windows.Forms.ListBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'BtnCargarValores
        '
        Me.BtnCargarValores.Location = New System.Drawing.Point(145, 12)
        Me.BtnCargarValores.Name = "BtnCargarValores"
        Me.BtnCargarValores.Size = New System.Drawing.Size(91, 38)
        Me.BtnCargarValores.TabIndex = 1
        Me.BtnCargarValores.Text = "CargarNumeros"
        Me.BtnCargarValores.UseVisualStyleBackColor = True
        '
        'CMBVelocidad
        '
        Me.CMBVelocidad.BackColor = System.Drawing.SystemColors.WindowFrame
        Me.CMBVelocidad.FormattingEnabled = True
        Me.CMBVelocidad.Location = New System.Drawing.Point(1, 12)
        Me.CMBVelocidad.Name = "CMBVelocidad"
        Me.CMBVelocidad.Size = New System.Drawing.Size(138, 21)
        Me.CMBVelocidad.TabIndex = 0
        '
        'BtnProcesar
        '
        Me.BtnProcesar.Location = New System.Drawing.Point(681, 12)
        Me.BtnProcesar.Name = "BtnProcesar"
        Me.BtnProcesar.Size = New System.Drawing.Size(91, 38)
        Me.BtnProcesar.TabIndex = 2
        Me.BtnProcesar.Text = "Procesar"
        Me.BtnProcesar.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(337, 149)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(226, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Cantidad de Vehiculos en exeso de velocidad:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'ListVehiculos
        '
        Me.ListVehiculos.FormattingEnabled = True
        Me.ListVehiculos.Location = New System.Drawing.Point(242, 12)
        Me.ListVehiculos.Name = "ListVehiculos"
        Me.ListVehiculos.Size = New System.Drawing.Size(433, 134)
        Me.ListVehiculos.TabIndex = 4
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(681, 202)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(138, 46)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Armar Fecha"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(690, 328)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(138, 46)
        Me.Button2.TabIndex = 6
        Me.Button2.Text = "Desarmar Fecha"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(306, 265)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(138, 46)
        Me.Button3.TabIndex = 7
        Me.Button3.Text = "Registro/estructura"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'FrmVelocimetro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(946, 450)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.ListVehiculos)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnProcesar)
        Me.Controls.Add(Me.CMBVelocidad)
        Me.Controls.Add(Me.BtnCargarValores)
        Me.Name = "FrmVelocimetro"
        Me.Text = "FrmVelocimetro"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnCargarValores As Button
    Friend WithEvents CMBVelocidad As ComboBox
    Friend WithEvents BtnProcesar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents ListVehiculos As ListBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class
