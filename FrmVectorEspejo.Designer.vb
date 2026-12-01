<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmVectorEspejo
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.BtnEspejar = New System.Windows.Forms.Button()
        Me.LstEspejo = New System.Windows.Forms.ListBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BtnCargarVector = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Lst1 = New System.Windows.Forms.ListBox()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.BtnEspejar)
        Me.GroupBox2.Controls.Add(Me.LstEspejo)
        Me.GroupBox2.Location = New System.Drawing.Point(371, 14)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(379, 288)
        Me.GroupBox2.TabIndex = 3
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Vector Espejo"
        '
        'BtnEspejar
        '
        Me.BtnEspejar.Location = New System.Drawing.Point(6, 12)
        Me.BtnEspejar.Name = "BtnEspejar"
        Me.BtnEspejar.Size = New System.Drawing.Size(104, 37)
        Me.BtnEspejar.TabIndex = 3
        Me.BtnEspejar.Text = "Espejar Vector"
        Me.BtnEspejar.UseVisualStyleBackColor = True
        '
        'LstEspejo
        '
        Me.LstEspejo.FormattingEnabled = True
        Me.LstEspejo.Location = New System.Drawing.Point(0, 58)
        Me.LstEspejo.Name = "LstEspejo"
        Me.LstEspejo.Size = New System.Drawing.Size(290, 212)
        Me.LstEspejo.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.BtnCargarVector)
        Me.GroupBox1.Controls.Add(Me.TextBox1)
        Me.GroupBox1.Controls.Add(Me.Lst1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(313, 291)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Cargar Vector:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(20, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Código:"
        '
        'BtnCargarVector
        '
        Me.BtnCargarVector.Location = New System.Drawing.Point(192, 19)
        Me.BtnCargarVector.Name = "BtnCargarVector"
        Me.BtnCargarVector.Size = New System.Drawing.Size(104, 37)
        Me.BtnCargarVector.TabIndex = 2
        Me.BtnCargarVector.Text = "Cargar Vector"
        Me.BtnCargarVector.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(69, 23)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(95, 20)
        Me.TextBox1.TabIndex = 1
        '
        'Lst1
        '
        Me.Lst1.FormattingEnabled = True
        Me.Lst1.Location = New System.Drawing.Point(6, 60)
        Me.Lst1.Name = "Lst1"
        Me.Lst1.Size = New System.Drawing.Size(290, 212)
        Me.Lst1.TabIndex = 0
        '
        'ListBox1
        '
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.Location = New System.Drawing.Point(225, 345)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(120, 95)
        Me.ListBox1.TabIndex = 4
        '
        'FrmVectorEspejo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.MaximizeBox = False
        Me.Name = "FrmVectorEspejo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmVectorEspejo"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnCargarVector As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Lst1 As ListBox
    Friend WithEvents LstEspejo As ListBox
    Friend WithEvents BtnEspejar As Button
    Friend WithEvents ListBox1 As ListBox
End Class
