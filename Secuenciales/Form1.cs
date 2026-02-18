using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Secuenciales
{
    public partial class Form1 : Form
    {
        private string currentFilePath;
        private BindingList<Record> records = new BindingList<Record>();
        private BindingSource binding = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            dgvRecords.AutoGenerateColumns = true;
            binding.DataSource = records;
            dgvRecords.DataSource = binding;
            if (dgvRecords.Columns.Count >= 2)
            {
                dgvRecords.Columns[0].HeaderText = "Nombre";
                dgvRecords.Columns[1].HeaderText = "Carrera";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                sfd.Title = "Crear archivo secuencial";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(sfd.FileName, string.Empty);
                        currentFilePath = sfd.FileName;
                        records.Clear();
                        MessageBox.Show("Archivo creado: " + currentFilePath, "Crear archivo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al crear archivo: " + ex.Message);
                    }
                }
            }
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                ofd.Title = "Abrir archivo secuencial";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        LoadRecordsFromFile(ofd.FileName);
                        currentFilePath = ofd.FileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al abrir archivo: " + ex.Message);
                    }
                }
            }
        }

        private void btnCreateFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Selecciona la carpeta donde crear la nueva carpeta";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string parent = fbd.SelectedPath;
                    string newName = ShowInputDialog("Nombre de la nueva carpeta:", "Crear carpeta", "NuevaCarpeta");
                    if (string.IsNullOrWhiteSpace(newName))
                        return;
                    string newPath = Path.Combine(parent, newName);
                    try
                    {
                        if (!Directory.Exists(newPath))
                        {
                            Directory.CreateDirectory(newPath);
                            MessageBox.Show("Carpeta creada: " + newPath);
                        }
                        else
                        {
                            MessageBox.Show("La carpeta ya existe.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al crear carpeta: " + ex.Message);
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) && string.IsNullOrWhiteSpace(txtCarrera.Text))
            {
                MessageBox.Show("Ingrese Nombre o Carrera para agregar.");
                return;
            }

            records.Add(new Record { Nombre = txtNombre.Text.Trim(), Carrera = txtCarrera.Text.Trim() });
            binding.ResetBindings(false);
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay archivo abierto para renombrar.");
                return;
            }
            string newName = ShowInputDialog("Nuevo nombre de archivo (incluya extensión .txt):", "Renombrar archivo", Path.GetFileName(currentFilePath));
            if (string.IsNullOrWhiteSpace(newName)) return;
            string newPath = Path.Combine(Path.GetDirectoryName(currentFilePath), newName);
            try
            {
                if (File.Exists(newPath))
                {
                    MessageBox.Show("Ya existe un archivo con ese nombre.");
                    return;
                }
                File.Move(currentFilePath, newPath);
                currentFilePath = newPath;
                MessageBox.Show("Archivo renombrado a: " + newPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al renombrar: " + ex.Message);
            }
        }

        private void btnDeleteRecords_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione registros para eliminar.");
                return;
            }
            var toRemove = new List<Record>();
            foreach (DataGridViewRow row in dgvRecords.SelectedRows)
            {
                if (row.DataBoundItem is Record r) toRemove.Add(r);
            }
            foreach (var r in toRemove) records.Remove(r);
            binding.ResetBindings(false);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilter(txtBuscar.Text.Trim());
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter(txtBuscar.Text.Trim());
        }

        private void btnProperties_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay archivo abierto.");
                return;
            }
            try
            {
                FileInfo fi = new FileInfo(currentFilePath);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Nombre: " + fi.Name);
                sb.AppendLine("Ruta: " + fi.FullName);
                sb.AppendLine("Tamaño (bytes): " + fi.Length);
                sb.AppendLine("Creado: " + fi.CreationTime);
                sb.AppendLine("Última modificación: " + fi.LastWriteTime);
                MessageBox.Show(sb.ToString(), "Propiedades del archivo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener propiedades: " + ex.Message);
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para modificar.");
                return;
            }
            var row = dgvRecords.SelectedRows[0];
            if (row.DataBoundItem is Record r)
            {
                r.Nombre = txtNombre.Text.Trim();
                r.Carrera = txtCarrera.Text.Trim();
                binding.ResetBindings(false);
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        currentFilePath = sfd.FileName;
                    }
                    else return;
                }
            }

            try
            {
                SaveRecordsToFile(currentFilePath);
                MessageBox.Show("Cambios guardados en: " + currentFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnCopyFile_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || !File.Exists(currentFilePath))
            {
                MessageBox.Show("No hay archivo abierto para copiar.");
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                sfd.FileName = Path.GetFileNameWithoutExtension(currentFilePath) + "_copy" + Path.GetExtension(currentFilePath);
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Copy(currentFilePath, sfd.FileName);
                        MessageBox.Show("Archivo copiado a: " + sfd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al copiar archivo: " + ex.Message);
                    }
                }
            }
        }

        private void dgvRecords_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRecords.SelectedRows.Count == 0)
                return;
            var row = dgvRecords.SelectedRows[0];
            if (row.DataBoundItem is Record r)
            {
                txtNombre.Text = r.Nombre;
                txtCarrera.Text = r.Carrera;
            }
        }

        private void LoadRecordsFromFile(string path)
        {
            records.Clear();
            foreach (var line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                string nombre = parts.Length > 0 ? parts[0] : string.Empty;
                string carrera = parts.Length > 1 ? parts[1] : string.Empty;
                records.Add(new Record { Nombre = nombre, Carrera = carrera });
            }
            binding.ResetBindings(false);
        }

        private void SaveRecordsToFile(string path)
        {
            var lines = records.Select(r => r.Nombre + "|" + r.Carrera).ToArray();
            File.WriteAllLines(path, lines);
        }

        private void ApplyFilter(string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                binding.DataSource = records;
                dgvRecords.DataSource = binding;
                binding.ResetBindings(false);
                return;
            }
            var filtered = records.Where(r => (!string.IsNullOrEmpty(r.Nombre) && r.Nombre.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                                            || (!string.IsNullOrEmpty(r.Carrera) && r.Carrera.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            binding.DataSource = new BindingList<Record>(filtered);
            dgvRecords.DataSource = binding;
            binding.ResetBindings(false);
        }

        private string ShowInputDialog(string prompt, string title, string defaultValue)
        {
            using (Form promptForm = new Form())
            {
                promptForm.Width = 400;
                promptForm.Height = 150;
                promptForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                promptForm.Text = title;
                promptForm.StartPosition = FormStartPosition.CenterParent;

                Label textLabel = new Label() { Left = 10, Top = 10, Text = prompt, AutoSize = true };
                TextBox inputBox = new TextBox() { Left = 10, Top = 35, Width = 360 };
                inputBox.Text = defaultValue ?? string.Empty;

                Button confirmation = new Button() { Text = "OK", Left = 210, Width = 75, Top = 70, DialogResult = DialogResult.OK };
                Button cancel = new Button() { Text = "Cancelar", Left = 295, Width = 75, Top = 70, DialogResult = DialogResult.Cancel };
                confirmation.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                cancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

                promptForm.Controls.Add(textLabel);
                promptForm.Controls.Add(inputBox);
                promptForm.Controls.Add(confirmation);
                promptForm.Controls.Add(cancel);
                promptForm.AcceptButton = confirmation;
                promptForm.CancelButton = cancel;

                var result = promptForm.ShowDialog(this);
                if (result == DialogResult.OK)
                    return inputBox.Text;
                return null;
            }
        }

        private class Record
        {
            public string Nombre { get; set; }
            public string Carrera { get; set; }

            public override string ToString()
            {
                return Nombre + " | " + Carrera;
            }
        }
    }
}
