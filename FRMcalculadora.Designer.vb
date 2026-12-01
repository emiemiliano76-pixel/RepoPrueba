<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FRMcalculadora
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
        Me.components = New System.ComponentModel.Container()
        Me.SUMA = New System.Windows.Forms.Button()
        Me.RESTA = New System.Windows.Forms.Button()
        Me.MULTIPLICACION = New System.Windows.Forms.Button()
        Me.DIVISION = New System.Windows.Forms.Button()
        Me.TxtNro1 = New System.Windows.Forms.TextBox()
        Me.TxtNro2 = New System.Windows.Forms.TextBox()
        Me.NotifyIcon1 = New System.Windows.Forms.NotifyIcon(Me.components)
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.TxtNro3 = New System.Windows.Forms.TextBox()
        Me.BtnAlgo = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'SUMA
        '
        Me.SUMA.Location = New System.Drawing.Point(292, 42)
        Me.SUMA.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.SUMA.Name = "SUMA"
        Me.SUMA.Size = New System.Drawing.Size(152, 53)
        Me.SUMA.TabIndex = 0
        Me.SUMA.Text = "SUMA"
        Me.SUMA.UseVisualStyleBackColor = True
        '
        'RESTA
        '
        Me.RESTA.Location = New System.Drawing.Point(292, 101)
        Me.RESTA.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.RESTA.Name = "RESTA"
        Me.RESTA.Size = New System.Drawing.Size(152, 53)
        Me.RESTA.TabIndex = 1
        Me.RESTA.Text = "RESTA"
        Me.RESTA.UseVisualStyleBackColor = True
        '
        'MULTIPLICACION
        '
        Me.MULTIPLICACION.Location = New System.Drawing.Point(450, 101)
        Me.MULTIPLICACION.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.MULTIPLICACION.Name = "MULTIPLICACION"
        Me.MULTIPLICACION.Size = New System.Drawing.Size(152, 53)
        Me.MULTIPLICACION.TabIndex = 2
        Me.MULTIPLICACION.Text = "MULTIPLICACION"
        Me.MULTIPLICACION.UseVisualStyleBackColor = True
        '
        'DIVISION
        '
        Me.DIVISION.Location = New System.Drawing.Point(450, 42)
        Me.DIVISION.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.DIVISION.Name = "DIVISION"
        Me.DIVISION.Size = New System.Drawing.Size(152, 53)
        Me.DIVISION.TabIndex = 3
        Me.DIVISION.Text = "DIVISION"
        Me.DIVISION.UseVisualStyleBackColor = True
        '
        'TxtNro1
        '
        Me.TxtNro1.BackColor = System.Drawing.Color.Linen
        Me.TxtNro1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtNro1.Location = New System.Drawing.Point(56, 60)
        Me.TxtNro1.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TxtNro1.Name = "TxtNro1"
        Me.TxtNro1.Size = New System.Drawing.Size(160, 20)
        Me.TxtNro1.TabIndex = 4
        '
        'TxtNro2
        '
        Me.TxtNro2.BackColor = System.Drawing.Color.Cornsilk
        Me.TxtNro2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtNro2.Cursor = System.Windows.Forms.Cursors.WaitCursor
        Me.TxtNro2.Location = New System.Drawing.Point(56, 119)
        Me.TxtNro2.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TxtNro2.Name = "TxtNro2"
        Me.TxtNro2.Size = New System.Drawing.Size(158, 20)
        Me.TxtNro2.TabIndex = 5
        '
        'NotifyIcon1
        '
        Me.NotifyIcon1.Text = "NotifyIcon1"
        Me.NotifyIcon1.Visible = True
        '
        'ListBox1
        '
        Me.ListBox1.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.ListBox1.Font = New System.Drawing.Font("Microsoft YaHei UI", 8.25!, CType(((System.Drawing.FontStyle.Italic Or System.Drawing.FontStyle.Underline) _
                Or System.Drawing.FontStyle.Strikeout), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 16
        Me.ListBox1.Location = New System.Drawing.Point(12, 140)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(225, 212)
        Me.ListBox1.TabIndex = 9
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(301, 206)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(109, 23)
        Me.Button1.TabIndex = 10
        Me.Button1.Text = "Nombre-apellido"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(497, 206)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(167, 23)
        Me.Button2.TabIndex = 11
        Me.Button2.Text = "Nombre limpio"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'TxtNro3
        '
        Me.TxtNro3.BackColor = System.Drawing.Color.Cornsilk
        Me.TxtNro3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtNro3.Cursor = System.Windows.Forms.Cursors.WaitCursor
        Me.TxtNro3.Location = New System.Drawing.Point(286, 255)
        Me.TxtNro3.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TxtNro3.Name = "TxtNro3"
        Me.TxtNro3.Size = New System.Drawing.Size(158, 20)
        Me.TxtNro3.TabIndex = 12
        '
        'BtnAlgo
        '
        Me.BtnAlgo.Location = New System.Drawing.Point(500, 315)
        Me.BtnAlgo.Name = "BtnAlgo"
        Me.BtnAlgo.Size = New System.Drawing.Size(79, 36)
        Me.BtnAlgo.TabIndex = 13
        Me.BtnAlgo.Text = "Algo"
        Me.BtnAlgo.UseVisualStyleBackColor = True
        '
        'FRMcalculadora
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gray
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(676, 377)
        Me.Controls.Add(Me.BtnAlgo)
        Me.Controls.Add(Me.TxtNro3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.TxtNro2)
        Me.Controls.Add(Me.TxtNro1)
        Me.Controls.Add(Me.DIVISION)
        Me.Controls.Add(Me.MULTIPLICACION)
        Me.Controls.Add(Me.RESTA)
        Me.Controls.Add(Me.SUMA)
        Me.Cursor = System.Windows.Forms.Cursors.No
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Strikeout), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlDark
        Me.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.Name = "FRMcalculadora"
        Me.Text = "FRMcalculadora"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SUMA As Button
    Friend WithEvents RESTA As Button
    Friend WithEvents MULTIPLICACION As Button
    Friend WithEvents DIVISION As Button
    Friend WithEvents TxtNro1 As TextBox
    Friend WithEvents TxtNro2 As TextBox
    Friend WithEvents NotifyIcon1 As NotifyIcon
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents TxtNro3 As TextBox
    Friend WithEvents BtnAlgo As Button
End Class
