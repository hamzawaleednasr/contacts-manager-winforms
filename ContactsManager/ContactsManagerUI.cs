using System;
using System.Windows.Forms;
using ContactsManagerBLL;
using System.Configuration;
using System.Drawing;
using System.IO;

namespace ContactsManager
{
    public partial class CM : Form
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        private static ContactService cs = new ContactService(connectionString);

        public CM()
        {
            InitializeComponent();
        }

        private void CM_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = cs.GetAll();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Add_Edit_From addForm = new Add_Edit_From();
            addForm.btnUpdate.Visible = false;
            addForm.ShowDialog();
            CM_Load(sender, e);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Add_Edit_From editForm = new Add_Edit_From();
            editForm.label1.Text = "Edit Contact";

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            string path = row.Cells["ImagePath"].Value?.ToString();

            editForm.Tag = row.Cells["ContactID"].Value;
            editForm.txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
            editForm.txtLastName.Text = row.Cells["LastName"].Value.ToString();
            editForm.txtEmail.Text = row.Cells["Email"].Value.ToString();
            editForm.txtPhone.Text = row.Cells["Phone"].Value.ToString();
            editForm.txtAddress.Text = row.Cells["Address"].Value.ToString();
            editForm.txtCountryID.Text = row.Cells["CountryID"].Value.ToString();
            editForm.dateBirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);


            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                editForm.picImage.Image = Image.FromFile(path);
            }
            else
            {
                editForm.picImage.Image = null;
            }

            editForm.btnSave.Visible = false;
            editForm.ShowDialog();
            CM_Load(sender, e);
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete this client?", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ContactID"].Value);
                cs.Delete(id);
                CM_Load(sender, e);
            }
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dataGridView1.ClearSelection();

                dataGridView1.Rows[e.RowIndex].Selected = true; 

                dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[0];
            }
        }
    }
}
