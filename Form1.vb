Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    ' Aquí solo TDni.KeyPress
    Private Sub TDni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TDni.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TTelefono_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TTelefono.KeyPress
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ' Aquí se mantienen TApellido.KeyPress y TNombre.KeyPress
    Private Sub TApellido_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TApellido.KeyPress, TNombre.KeyPress
        If Not Char.IsLetter(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not Char.IsSeparator(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TGuardar_Click(sender As Object, e As EventArgs) Handles TGuardar.Click
        ' Paso 6: Al presionar se modifica el label
        LModificar.Text = TApellido.Text & ", " & TNombre.Text

        ' Paso 7: Se verifica que los campos no estén incompletos usando OR
        If TDni.Text = "" Or TApellido.Text = "" Or TNombre.Text = "" Or TTelefono.Text = "" Then
            ' Muestra mensaje crítico
            MsgBox("Debe Completar todos los campos", MsgBoxStyle.Critical, "Error")
            Return ' Detiene la ejecución si falta un dato
        End If

        ' NUEVA VALIDACIÓN: Se verifica que al menos un CheckBox esté tildado
        ' (Asegúrate de que estos nombres coincidan con los de tus CheckBox)
        If CheckNaranja.Checked = False And CheckMastercard.Checked = False And CheckVisa.Checked = False Then
            ' Muestra mensaje crítico específico para las tarjetas
            MsgBox("Debe seleccionar al menos una Tarjeta de Crédito", MsgBoxStyle.Critical, "Error")
            Return ' Detiene la ejecución si ninguna tarjeta está seleccionada
        End If

        ' Paso 8 y 9: Variable ask tipo MsgBoxResult y mensaje de consulta con focus en "SI" (por defecto)
        Dim ask As MsgBoxResult
        ask = MsgBox("Seguro que desea insertar un nuevo Cliente?", MsgBoxStyle.Question Or MsgBoxStyle.YesNo, "Confirmar Insercion")

        ' Paso 9 y 10: Sentencia if para verificar la opción seleccionada
        If ask = MsgBoxResult.Yes Then
            ' Mensaje de información con el nombre registrado
            MsgBox("El Cliente: " & TNombre.Text & " " & TApellido.Text & " se insertó correctamente", MsgBoxStyle.Information, "Guardar")
        End If
    End Sub

    Private Sub TEliminar_Click(sender As Object, e As EventArgs) Handles TEliminar.Click
        ' Paso 11: Mensaje de advertencia, con el focus en "NO" usando MsgBoxStyle.DefaultButton2
        Dim ask As MsgBoxResult
        ask = MsgBox("Está apunto de eliminar el Cliente: " & TNombre.Text & " " & TApellido.Text, MsgBoxStyle.Exclamation Or MsgBoxStyle.YesNo Or MsgBoxStyle.DefaultButton2, "Confirmar Eliminación")

        ' Paso 12: Si se presionó la opción "Si"
        If ask = MsgBoxResult.Yes Then
            MsgBox("El Cliente: " & TNombre.Text & " " & TApellido.Text & " se eliminó correctamente", MsgBoxStyle.Information, "Eliminar")

            ' Se limpian los textBox y el label utilizando la sentencia clear()
            TDni.Clear()
            TApellido.Clear()
            TNombre.Clear()
            TTelefono.Clear()
            CheckMastercard.Checked = False
            CheckVisa.Checked = False
            CheckNaranja.Checked = False
            LModificar.Text = ""
        End If
        ' Si se presionó la opción "No", el flujo termina y no sucede nada.
    End Sub

    Private Sub BSalir_Click(sender As Object, e As EventArgs) Handles BSalir.Click
        Me.Close()
    End Sub
    Private Sub BVaron_CheckedChanged(sender As Object, e As EventArgs) Handles BVaron.CheckedChanged

        ' Verificamos si el RadioButton del Varon está seleccionado
        If BVaron.Checked = True Then
            ' Si es varón, mostramos el icono del varón
            PictureBox1.BackgroundImage = My.Resources.varon
        ElseIf BMujer.Checked = True Then
            ' Si no está seleccionado (es decir, se marcó "Mujer"), mostramos el icono de la mujer
            PictureBox1.BackgroundImage = My.Resources.mujer
        End If

    End Sub

End Class
