<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmVectorAreopuerto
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
        Me.Lst1 = New System.Windows.Forms.ListBox()
        Me.TxtnombrePasajero = New System.Windows.Forms.TextBox()
        Me.BtnCargar = New System.Windows.Forms.Button()
        Me.BtnModificar = New System.Windows.Forms.Button()
        Me.TxtAsiento1 = New System.Windows.Forms.TextBox()
        Me.NombreDelPasajero = New System.Windows.Forms.Label()
        Me.LblAsientoModificado = New System.Windows.Forms.Label()
        Me.TxtAsiento2 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Lst1
        '
        Me.Lst1.FormattingEnabled = True
        Me.Lst1.Location = New System.Drawing.Point(12, 30)
        Me.Lst1.Name = "Lst1"
        Me.Lst1.Size = New System.Drawing.Size(120, 238)
        Me.Lst1.TabIndex = 0
        '
        'TxtnombrePasajero
        '
        Me.TxtnombrePasajero.Location = New System.Drawing.Point(149, 67)
        Me.TxtnombrePasajero.Name = "TxtnombrePasajero"
        Me.TxtnombrePasajero.Size = New System.Drawing.Size(115, 20)
        Me.TxtnombrePasajero.TabIndex = 1
        '
        'BtnCargar
        '
        Me.BtnCargar.Location = New System.Drawing.Point(138, 112)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Size = New System.Drawing.Size(115, 23)
        Me.BtnCargar.TabIndex = 2
        Me.BtnCargar.Text = "Cargar Pasajero"
        Me.BtnCargar.UseVisualStyleBackColor = True
        '
        'BtnModificar
        '
        Me.BtnModificar.Location = New System.Drawing.Point(153, 155)
        Me.BtnModificar.Name = "BtnModificar"
        Me.BtnModificar.Size = New System.Drawing.Size(100, 37)
        Me.BtnModificar.TabIndex = 3
        Me.BtnModificar.Text = "BtnModificar "
        Me.BtnModificar.UseVisualStyleBackColor = True
        '
        'TxtAsiento1
        '
        Me.TxtAsiento1.Location = New System.Drawing.Point(298, 67)
        Me.TxtAsiento1.Name = "TxtAsiento1"
        Me.TxtAsiento1.Size = New System.Drawing.Size(100, 20)
        Me.TxtAsiento1.TabIndex = 4
        '
        'NombreDelPasajero
        '
        Me.NombreDelPasajero.AutoSize = True
        Me.NombreDelPasajero.Location = New System.Drawing.Point(149, 46)
        Me.NombreDelPasajero.Name = "NombreDelPasajero"
        Me.NombreDelPasajero.Size = New System.Drawing.Size(107, 13)
        Me.NombreDelPasajero.TabIndex = 5
        Me.NombreDelPasajero.Text = "Nombre Del Pasajero"
        '
        'LblAsientoModificado
        '
        Me.LblAsientoModificado.AutoSize = True
        Me.LblAsientoModificado.Location = New System.Drawing.Point(272, 46)
        Me.LblAsientoModificado.Name = "LblAsientoModificado"
        Me.LblAsientoModificado.Size = New System.Drawing.Size(159, 13)
        Me.LblAsientoModificado.TabIndex = 6
        Me.LblAsientoModificado.Text = "Numero para modificar asiento 1"
        '
        'TxtAsiento2
        '
        Me.TxtAsiento2.Location = New System.Drawing.Point(471, 67)
        Me.TxtAsiento2.Name = "TxtAsiento2"
        Me.TxtAsiento2.Size = New System.Drawing.Size(115, 20)
        Me.TxtAsiento2.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(457, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(159, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Numero para modificar asiento 2"
        '
        'FrmVectorAreopuerto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtAsiento2)
        Me.Controls.Add(Me.LblAsientoModificado)
        Me.Controls.Add(Me.NombreDelPasajero)
        Me.Controls.Add(Me.TxtAsiento1)
        Me.Controls.Add(Me.BtnModificar)
        Me.Controls.Add(Me.BtnCargar)
        Me.Controls.Add(Me.TxtnombrePasajero)
        Me.Controls.Add(Me.Lst1)
        Me.Name = "FrmVectorAreopuerto"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Lst1 As ListBox
    Friend WithEvents TxtnombrePasajero As TextBox
    Friend WithEvents BtnCargar As Button
    Friend WithEvents BtnModificar As Button
    Friend WithEvents TxtAsiento1 As TextBox
    Friend WithEvents NombreDelPasajero As Label
    Friend WithEvents LblAsientoModificado As Label
    Friend WithEvents TxtAsiento2 As TextBox
    Friend WithEvents Label1 As Label
End Class
