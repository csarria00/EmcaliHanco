Imports System.IO
Imports System.Windows.Forms

Public Class RoutesView
    Private Sub RoutesView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCurrentRoutes()
        ConfigureOpenFileDialog()
        ConfigureFolderBrowserDialog()
    End Sub

    Private Sub LoadCurrentRoutes()
        Dim r = Routes.Instance

        ' Cargar rutas de plantillas
        txtSolicitudesGuantes.Text = r.Template.SolicitudesGuantes
        txtGuantes.Text = r.Template.Guantes
        txtMangas.Text = r.Template.Mangas
        txtMantas.Text = r.Template.Mantas
        txtBotas.Text = r.Template.Botas
        txtCobertores.Text = r.Template.Cobertores
        txtClientes.Text = r.Template.Clientes
        txtIncertidumbres.Text = r.Template.Incertidumbres

        ' Cargar rutas de carpetas
        txtInformes.Text = r.Folder.Informes
        txtExportaciones.Text = r.Folder.Exportaciones
        txtLogs.Text = r.Folder.Logs
        txtTemporales.Text = r.Folder.Temporales
    End Sub

    Private Sub ConfigureOpenFileDialog()
        OpenFileDialog1.Filter = "Archivos de plantilla (*.xlsx, *.docx)|*.xlsx;*.docx|Todos los archivos (*.*)|*.*"
        OpenFileDialog1.Title = "Seleccionar archivo de plantilla"
        OpenFileDialog1.Multiselect = False
        OpenFileDialog1.CheckFileExists = True
    End Sub

    Private Sub ConfigureFolderBrowserDialog()
        FolderBrowserDialog1.Description = "Seleccionar carpeta"
        FolderBrowserDialog1.ShowNewFolderButton = True
    End Sub

    ' Métodos para seleccionar archivos de plantilla
    Private Sub btnSeleccionarSolicitudes_Click(sender As Object, e As EventArgs) Handles btnSeleccionarSolicitudes.Click
        SelectFile(txtSolicitudesGuantes)
    End Sub

    Private Sub BtnSeleccionarGuantes_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarGuantes.Click
        SelectFile(txtGuantes)
    End Sub

    Private Sub BtnSeleccionarMangas_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarMangas.Click
        SelectFile(txtMangas)
    End Sub

    Private Sub BtnSeleccionarMantas_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarMantas.Click
        SelectFile(txtMantas)
    End Sub

    Private Sub BtnSeleccionarBotas_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarBotas.Click
        SelectFile(txtBotas)
    End Sub

    Private Sub BtnSeleccionarCobertores_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarCobertores.Click
        SelectFile(txtCobertores)
    End Sub

    Private Sub BtnSeleccionarClientes_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarClientes.Click
        SelectFile(txtClientes)
    End Sub

    Private Sub BtnSeleccionarIncertidumbres_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarIncertidumbres.Click
        SelectFile(txtIncertidumbres)
    End Sub

    ' Métodos para seleccionar carpetas
    Private Sub BtnSeleccionarInformes_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarInformes.Click
        SelectFolder(txtInformes)
    End Sub

    Private Sub BtnSeleccionarExportaciones_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarExportaciones.Click
        SelectFolder(txtExportaciones)
    End Sub

    Private Sub BtnSeleccionarLogs_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarLogs.Click
        SelectFolder(txtLogs)
    End Sub

    Private Sub BtnSeleccionarTemp_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarTemp.Click
        SelectFolder(txtTemporales)
    End Sub

    ' Método genérico para seleccionar archivos
    Private Sub SelectFile(textBox As ComboBox)
        Try
            If Not String.IsNullOrEmpty(textBox.Text) AndAlso File.Exists(textBox.Text) Then
                OpenFileDialog1.InitialDirectory = Path.GetDirectoryName(textBox.Text)
                OpenFileDialog1.FileName = Path.GetFileName(textBox.Text)
            End If

            If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
                textBox.Text = OpenFileDialog1.FileName
                ValidateFileExists(textBox)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al seleccionar archivo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Método genérico para seleccionar carpetas
    Private Sub SelectFolder(textBox As ComboBox)
        Try
            If Not String.IsNullOrEmpty(textBox.Text) AndAlso Directory.Exists(textBox.Text) Then
                FolderBrowserDialog1.SelectedPath = textBox.Text
            End If

            If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
                textBox.Text = FolderBrowserDialog1.SelectedPath
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al seleccionar carpeta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Validar que el archivo existe y mostrar feedback visual
    Private Sub ValidateFileExists(textBox As ComboBox)
        If String.IsNullOrEmpty(textBox.Text) Then
            textBox.BackColor = SystemColors.Window
            Return
        End If

        If File.Exists(textBox.Text) Then
            textBox.BackColor = Color.LightGreen
        Else
            textBox.BackColor = Color.LightPink
        End If
    End Sub

    ' Guardar todas las rutas
    Private Sub btnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Try
            ' Validar plantillas
            If Not ValidateTemplates() Then
                MessageBox.Show("Algunas plantillas no existen. Por favor verifique las rutas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Actualizar rutas de plantillas
            Routes.Instance.Template.SolicitudesGuantes = txtSolicitudesGuantes.Text
            Routes.Instance.Template.Guantes = txtGuantes.Text
            Routes.Instance.Template.Mangas = txtMangas.Text
            Routes.Instance.Template.Mantas = txtMantas.Text
            Routes.Instance.Template.Botas = txtBotas.Text
            Routes.Instance.Template.Cobertores = txtCobertores.Text
            Routes.Instance.Template.Clientes = txtClientes.Text
            Routes.Instance.Template.Incertidumbres = txtIncertidumbres.Text

            ' Actualizar rutas de carpetas
            Routes.Instance.Folder.Informes = txtInformes.Text
            Routes.Instance.Folder.Exportaciones = txtExportaciones.Text
            Routes.Instance.Folder.Logs = txtLogs.Text
            Routes.Instance.Folder.Temporales = txtTemporales.Text

            ' Guardar cambios
            Routes.Instance.Save()
            Routes.Instance.EnsureFoldersExist()

            MessageBox.Show("Configuración guardada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error al guardar la configuración: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Validar que todas las plantillas existen
    Private Function ValidateTemplates() As Boolean
        Dim templates = {
            txtSolicitudesGuantes,
            txtGuantes,
            txtMangas,
            txtMantas,
            txtBotas,
            txtCobertores,
            txtClientes,
            txtIncertidumbres
        }

        Dim allValid = True

        For Each txt In templates
            ValidateFileExists(txt)
            If Not String.IsNullOrEmpty(txt.Text) AndAlso Not File.Exists(txt.Text) Then
                allValid = False
            End If
        Next

        Return allValid
    End Function

    ' Validar campos al perder foco
    Private Sub txtPlantilla_Leave(sender As Object, e As EventArgs) Handles txtSolicitudesGuantes.Leave, txtGuantes.Leave,
                                                                             txtMangas.Leave, txtMantas.Leave, txtBotas.Leave,
                                                                             txtCobertores.Leave, txtClientes.Leave, txtIncertidumbres.Leave
        ValidateFileExists(DirectCast(sender, ComboBox))
    End Sub
End Class