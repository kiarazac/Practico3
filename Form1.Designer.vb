<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        LNya = New Label()
        LModificar = New Label()
        LDni = New Label()
        LApellido = New Label()
        TDni = New TextBox()
        TApellido = New TextBox()
        TGuardar = New Button()
        TEliminar = New Button()
        GroupBox1 = New GroupBox()
        CheckVisa = New CheckBox()
        CheckMastercard = New CheckBox()
        CheckNaranja = New CheckBox()
        LTargetaCred = New Label()
        TTelefono = New TextBox()
        Label1 = New Label()
        TNombre = New TextBox()
        LNombre = New Label()
        PictureBox1 = New PictureBox()
        BVaron = New RadioButton()
        BMujer = New RadioButton()
        Button1 = New Button()
        GroupBox1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' LNya
        ' 
        LNya.AutoSize = True
        LNya.Location = New Point(32, 32)
        LNya.Name = "LNya"
        LNya.Size = New Size(110, 15)
        LNya.TabIndex = 0
        LNya.Text = "Nombre y Apellido:"
        ' 
        ' LModificar
        ' 
        LModificar.AutoSize = True
        LModificar.ForeColor = Color.Red
        LModificar.Location = New Point(159, 32)
        LModificar.Name = "LModificar"
        LModificar.Size = New Size(58, 15)
        LModificar.TabIndex = 1
        LModificar.Text = "Modificar"
        ' 
        ' LDni
        ' 
        LDni.AutoSize = True
        LDni.Location = New Point(21, 80)
        LDni.Name = "LDni"
        LDni.Size = New Size(30, 15)
        LDni.TabIndex = 3
        LDni.Text = "DNI:"
        ' 
        ' LApellido
        ' 
        LApellido.AutoSize = True
        LApellido.Location = New Point(21, 126)
        LApellido.Name = "LApellido"
        LApellido.Size = New Size(54, 15)
        LApellido.TabIndex = 4
        LApellido.Text = "Apellido:"
        ' 
        ' TDni
        ' 
        TDni.Location = New Point(141, 77)
        TDni.Name = "TDni"
        TDni.Size = New Size(100, 23)
        TDni.TabIndex = 5
        ' 
        ' TApellido
        ' 
        TApellido.Location = New Point(141, 118)
        TApellido.Name = "TApellido"
        TApellido.Size = New Size(100, 23)
        TApellido.TabIndex = 6
        ' 
        ' TGuardar
        ' 
        TGuardar.Image = My.Resources.Resources.guardar1
        TGuardar.ImageAlign = ContentAlignment.MiddleLeft
        TGuardar.Location = New Point(12, 371)
        TGuardar.Name = "TGuardar"
        TGuardar.Size = New Size(140, 65)
        TGuardar.TabIndex = 8
        TGuardar.Text = "Guardar"
        TGuardar.TextAlign = ContentAlignment.MiddleRight
        TGuardar.UseVisualStyleBackColor = True
        ' 
        ' TEliminar
        ' 
        TEliminar.Image = My.Resources.Resources.Eliminar
        TEliminar.ImageAlign = ContentAlignment.MiddleLeft
        TEliminar.Location = New Point(171, 371)
        TEliminar.Name = "TEliminar"
        TEliminar.Size = New Size(140, 65)
        TEliminar.TabIndex = 9
        TEliminar.Text = "Eliminar"
        TEliminar.TextAlign = ContentAlignment.MiddleRight
        TEliminar.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = SystemColors.InactiveCaption
        GroupBox1.Controls.Add(CheckVisa)
        GroupBox1.Controls.Add(CheckMastercard)
        GroupBox1.Controls.Add(CheckNaranja)
        GroupBox1.Controls.Add(LTargetaCred)
        GroupBox1.Controls.Add(TTelefono)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(TNombre)
        GroupBox1.Controls.Add(TApellido)
        GroupBox1.Controls.Add(TDni)
        GroupBox1.Controls.Add(LApellido)
        GroupBox1.Controls.Add(LDni)
        GroupBox1.Controls.Add(LNombre)
        GroupBox1.Controls.Add(LModificar)
        GroupBox1.Controls.Add(LNya)
        GroupBox1.Location = New Point(12, 22)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(270, 323)
        GroupBox1.TabIndex = 10
        GroupBox1.TabStop = False
        ' 
        ' CheckVisa
        ' 
        CheckVisa.AutoSize = True
        CheckVisa.Location = New Point(141, 296)
        CheckVisa.Name = "CheckVisa"
        CheckVisa.Size = New Size(47, 19)
        CheckVisa.TabIndex = 13
        CheckVisa.Text = "Visa"
        CheckVisa.UseVisualStyleBackColor = True
        ' 
        ' CheckMastercard
        ' 
        CheckMastercard.AutoSize = True
        CheckMastercard.Location = New Point(141, 271)
        CheckMastercard.Name = "CheckMastercard"
        CheckMastercard.Size = New Size(85, 19)
        CheckMastercard.TabIndex = 12
        CheckMastercard.Text = "Mastercard"
        CheckMastercard.UseVisualStyleBackColor = True
        ' 
        ' CheckNaranja
        ' 
        CheckNaranja.AutoSize = True
        CheckNaranja.Location = New Point(141, 246)
        CheckNaranja.Name = "CheckNaranja"
        CheckNaranja.Size = New Size(67, 19)
        CheckNaranja.TabIndex = 11
        CheckNaranja.Text = "Naranja"
        CheckNaranja.UseVisualStyleBackColor = True
        ' 
        ' LTargetaCred
        ' 
        LTargetaCred.AutoSize = True
        LTargetaCred.Location = New Point(22, 246)
        LTargetaCred.Name = "LTargetaCred"
        LTargetaCred.Size = New Size(107, 15)
        LTargetaCred.TabIndex = 10
        LTargetaCred.Text = "Tarjeta de Créditos:"
        ' 
        ' TTelefono
        ' 
        TTelefono.Location = New Point(141, 199)
        TTelefono.Name = "TTelefono"
        TTelefono.Size = New Size(100, 23)
        TTelefono.TabIndex = 9
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(21, 207)
        Label1.Name = "Label1"
        Label1.Size = New Size(55, 15)
        Label1.TabIndex = 8
        Label1.Text = "Teléfono:"
        ' 
        ' TNombre
        ' 
        TNombre.Location = New Point(141, 160)
        TNombre.Name = "TNombre"
        TNombre.Size = New Size(100, 23)
        TNombre.TabIndex = 7
        ' 
        ' LNombre
        ' 
        LNombre.AutoSize = True
        LNombre.Location = New Point(21, 168)
        LNombre.Name = "LNombre"
        LNombre.Size = New Size(54, 15)
        LNombre.TabIndex = 2
        LNombre.Text = "Nombre:"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Location = New Point(300, 22)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(200, 203)
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' BVaron
        ' 
        BVaron.AutoSize = True
        BVaron.Checked = True
        BVaron.ForeColor = SystemColors.ActiveCaptionText
        BVaron.Location = New Point(421, 245)
        BVaron.Name = "BVaron"
        BVaron.Size = New Size(55, 19)
        BVaron.TabIndex = 12
        BVaron.TabStop = True
        BVaron.Text = "Varon"
        BVaron.UseVisualStyleBackColor = True
        ' 
        ' BMujer
        ' 
        BMujer.AutoSize = True
        BMujer.Location = New Point(327, 245)
        BMujer.Name = "BMujer"
        BMujer.Size = New Size(56, 19)
        BMujer.TabIndex = 13
        BMujer.Text = "Mujer"
        BMujer.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Image = My.Resources.Resources.Salir
        Button1.ImageAlign = ContentAlignment.MiddleLeft
        Button1.Location = New Point(360, 371)
        Button1.Name = "Button1"
        Button1.Size = New Size(140, 65)
        Button1.TabIndex = 14
        Button1.Text = "SALIR"
        Button1.TextAlign = ContentAlignment.MiddleRight
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(530, 553)
        Controls.Add(Button1)
        Controls.Add(BMujer)
        Controls.Add(BVaron)
        Controls.Add(PictureBox1)
        Controls.Add(TEliminar)
        Controls.Add(GroupBox1)
        Controls.Add(TGuardar)
        Name = "Form1"
        RightToLeftLayout = True
        Text = "Pequeño Formulario"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LNya As Label
    Friend WithEvents LModificar As Label
    Friend WithEvents LDni As Label
    Friend WithEvents LApellido As Label
    Friend WithEvents TDni As TextBox
    Friend WithEvents TApellido As TextBox
    Friend WithEvents TGuardar As Button
    Friend WithEvents TEliminar As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TTelefono As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TNombre As TextBox
    Friend WithEvents LNombre As Label
    Friend WithEvents CheckNaranja As CheckBox
    Friend WithEvents LTargetaCred As Label
    Friend WithEvents CheckVisa As CheckBox
    Friend WithEvents CheckMastercard As CheckBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents BVaron As RadioButton
    Friend WithEvents BMujer As RadioButton
    Friend WithEvents Button1 As Button

End Class
