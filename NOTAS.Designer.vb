<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NOTAS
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
        Me.BTNnotas = New System.Windows.Forms.Button()
        Me.Listnotas = New System.Windows.Forms.ListBox()
        Me.TxtNro0 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BTNalazar = New System.Windows.Forms.Button()
        Me.BTNcargar = New System.Windows.Forms.Button()
        Me.LblAprobado = New System.Windows.Forms.Label()
        Me.LblNoAprobado = New System.Windows.Forms.Label()
        Me.LblPromedio = New System.Windows.Forms.Label()
        Me.BTNmodificar = New System.Windows.Forms.Button()
        Me.LblNotamasalta = New System.Windows.Forms.Label()
        Me.Lblnotamasbaja = New System.Windows.Forms.Label()
        Me.LblNotamasaltaA = New System.Windows.Forms.Label()
        Me.LblNotamasBajaA = New System.Windows.Forms.Label()
        Me.LblNotamasaltaNO = New System.Windows.Forms.Label()
        Me.LblNotamasbajaN = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.SuspendLayout()
        '
        'BTNnotas
        '
        Me.BTNnotas.Location = New System.Drawing.Point(988, 9)
        Me.BTNnotas.Name = "BTNnotas"
        Me.BTNnotas.Size = New System.Drawing.Size(127, 42)
        Me.BTNnotas.TabIndex = 0
        Me.BTNnotas.Text = "BTNsuma"
        Me.BTNnotas.UseVisualStyleBackColor = True
        '
        'Listnotas
        '
        Me.Listnotas.BackColor = System.Drawing.SystemColors.Control
        Me.Listnotas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Listnotas.Font = New System.Drawing.Font("Modern No. 20", 20.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Listnotas.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Listnotas.FormattingEnabled = True
        Me.Listnotas.ItemHeight = 29
        Me.Listnotas.Location = New System.Drawing.Point(12, 82)
        Me.Listnotas.Name = "Listnotas"
        Me.Listnotas.Size = New System.Drawing.Size(209, 350)
        Me.Listnotas.TabIndex = 1
        '
        'TxtNro0
        '
        Me.TxtNro0.Location = New System.Drawing.Point(94, 21)
        Me.TxtNro0.Name = "TxtNro0"
        Me.TxtNro0.Size = New System.Drawing.Size(127, 20)
        Me.TxtNro0.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 30)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "alumnos" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & ",NOTAS"
        '
        'BTNalazar
        '
        Me.BTNalazar.Location = New System.Drawing.Point(988, 57)
        Me.BTNalazar.Name = "BTNalazar"
        Me.BTNalazar.Size = New System.Drawing.Size(127, 40)
        Me.BTNalazar.TabIndex = 7
        Me.BTNalazar.Text = "VARIOSnumeros"
        Me.BTNalazar.UseVisualStyleBackColor = True
        '
        'BTNcargar
        '
        Me.BTNcargar.Font = New System.Drawing.Font("Bauhaus 93", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BTNcargar.Location = New System.Drawing.Point(228, 96)
        Me.BTNcargar.Name = "BTNcargar"
        Me.BTNcargar.Size = New System.Drawing.Size(141, 54)
        Me.BTNcargar.TabIndex = 8
        Me.BTNcargar.Text = "BTNcargarnota"
        Me.BTNcargar.UseVisualStyleBackColor = True
        '
        'LblAprobado
        '
        Me.LblAprobado.AutoSize = True
        Me.LblAprobado.Font = New System.Drawing.Font("Arial Narrow", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAprobado.Location = New System.Drawing.Point(410, 9)
        Me.LblAprobado.Name = "LblAprobado"
        Me.LblAprobado.Size = New System.Drawing.Size(116, 20)
        Me.LblAprobado.TabIndex = 9
        Me.LblAprobado.Text = "Total Aprobados:"
        '
        'LblNoAprobado
        '
        Me.LblNoAprobado.AutoSize = True
        Me.LblNoAprobado.Font = New System.Drawing.Font("Arial Narrow", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNoAprobado.Location = New System.Drawing.Point(410, 82)
        Me.LblNoAprobado.Name = "LblNoAprobado"
        Me.LblNoAprobado.Size = New System.Drawing.Size(139, 20)
        Me.LblNoAprobado.TabIndex = 10
        Me.LblNoAprobado.Text = "Total NO Aprobados:"
        '
        'LblPromedio
        '
        Me.LblPromedio.AutoSize = True
        Me.LblPromedio.Font = New System.Drawing.Font("Arial Narrow", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPromedio.Location = New System.Drawing.Point(410, 156)
        Me.LblPromedio.Name = "LblPromedio"
        Me.LblPromedio.Size = New System.Drawing.Size(74, 20)
        Me.LblPromedio.TabIndex = 11
        Me.LblPromedio.Text = "Promedio:"
        '
        'BTNmodificar
        '
        Me.BTNmodificar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BTNmodificar.Location = New System.Drawing.Point(227, 156)
        Me.BTNmodificar.Name = "BTNmodificar"
        Me.BTNmodificar.Size = New System.Drawing.Size(141, 58)
        Me.BTNmodificar.TabIndex = 13
        Me.BTNmodificar.Text = "Modificarnumero"
        Me.BTNmodificar.UseVisualStyleBackColor = True
        '
        'LblNotamasalta
        '
        Me.LblNotamasalta.AutoSize = True
        Me.LblNotamasalta.Location = New System.Drawing.Point(411, 201)
        Me.LblNotamasalta.Name = "LblNotamasalta"
        Me.LblNotamasalta.Size = New System.Drawing.Size(72, 13)
        Me.LblNotamasalta.TabIndex = 15
        Me.LblNotamasalta.Text = "Nota mas alta"
        '
        'Lblnotamasbaja
        '
        Me.Lblnotamasbaja.AutoSize = True
        Me.Lblnotamasbaja.Location = New System.Drawing.Point(411, 232)
        Me.Lblnotamasbaja.Name = "Lblnotamasbaja"
        Me.Lblnotamasbaja.Size = New System.Drawing.Size(75, 13)
        Me.Lblnotamasbaja.TabIndex = 16
        Me.Lblnotamasbaja.Text = "Nota mas baja"
        '
        'LblNotamasaltaA
        '
        Me.LblNotamasaltaA.AutoSize = True
        Me.LblNotamasaltaA.Location = New System.Drawing.Point(411, 38)
        Me.LblNotamasaltaA.Name = "LblNotamasaltaA"
        Me.LblNotamasaltaA.Size = New System.Drawing.Size(140, 13)
        Me.LblNotamasaltaA.TabIndex = 17
        Me.LblNotamasaltaA.Text = "Nota mas alta en aprobados"
        '
        'LblNotamasBajaA
        '
        Me.LblNotamasBajaA.AutoSize = True
        Me.LblNotamasBajaA.Location = New System.Drawing.Point(411, 57)
        Me.LblNotamasBajaA.Name = "LblNotamasBajaA"
        Me.LblNotamasBajaA.Size = New System.Drawing.Size(159, 13)
        Me.LblNotamasBajaA.TabIndex = 18
        Me.LblNotamasBajaA.Text = "Nota mas baja de los aprobados"
        '
        'LblNotamasaltaNO
        '
        Me.LblNotamasaltaNO.AutoSize = True
        Me.LblNotamasaltaNO.Location = New System.Drawing.Point(411, 117)
        Me.LblNotamasaltaNO.Name = "LblNotamasaltaNO"
        Me.LblNotamasaltaNO.Size = New System.Drawing.Size(171, 13)
        Me.LblNotamasaltaNO.TabIndex = 19
        Me.LblNotamasaltaNO.Text = "Nota mas alta de los no aprobados"
        '
        'LblNotamasbajaN
        '
        Me.LblNotamasbajaN.AutoSize = True
        Me.LblNotamasbajaN.Location = New System.Drawing.Point(-129, -112)
        Me.LblNotamasbajaN.Name = "LblNotamasbajaN"
        Me.LblNotamasbajaN.Size = New System.Drawing.Size(174, 13)
        Me.LblNotamasbajaN.TabIndex = 20
        Me.LblNotamasbajaN.Text = "Nota mas baja de los no aprobados"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(363, 328)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(153, 76)
        Me.Button1.TabIndex = 21
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"jjj"})
        Me.ComboBox1.Location = New System.Drawing.Point(604, 204)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox1.TabIndex = 22
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Location = New System.Drawing.Point(676, 317)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(239, 20)
        Me.DateTimePicker1.TabIndex = 23
        '
        'NOTAS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange
        Me.BackgroundImage = Global.Win1.My.Resources.Resources.good_fondo
        Me.ClientSize = New System.Drawing.Size(1127, 640)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.LblNotamasbajaN)
        Me.Controls.Add(Me.LblNotamasaltaNO)
        Me.Controls.Add(Me.LblNotamasBajaA)
        Me.Controls.Add(Me.LblNotamasaltaA)
        Me.Controls.Add(Me.Lblnotamasbaja)
        Me.Controls.Add(Me.LblNotamasalta)
        Me.Controls.Add(Me.BTNmodificar)
        Me.Controls.Add(Me.LblPromedio)
        Me.Controls.Add(Me.LblNoAprobado)
        Me.Controls.Add(Me.LblAprobado)
        Me.Controls.Add(Me.BTNcargar)
        Me.Controls.Add(Me.BTNalazar)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtNro0)
        Me.Controls.Add(Me.Listnotas)
        Me.Controls.Add(Me.BTNnotas)
        Me.Name = "NOTAS"
        Me.Text = "NOTAS"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BTNnotas As Button
    Friend WithEvents Listnotas As ListBox
    Friend WithEvents TxtNro0 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BTNalazar As Button
    Friend WithEvents BTNcargar As Button
    Friend WithEvents LblAprobado As Label
    Friend WithEvents LblNoAprobado As Label
    Friend WithEvents LblPromedio As Label
    Friend WithEvents BTNmodificar As Button
    Friend WithEvents LblNotamasalta As Label
    Friend WithEvents Lblnotamasbaja As Label
    Friend WithEvents LblNotamasaltaA As Label
    Friend WithEvents LblNotamasBajaA As Label
    Friend WithEvents LblNotamasaltaNO As Label
    Friend WithEvents LblNotamasbajaN As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
End Class
