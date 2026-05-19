using ContactsManagerBLL;
using System;
using System.Configuration;
using System.Windows.Forms;
using System.Drawing;

namespace ContactsManager
{
    public partial class Add_Edit_From : Form
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        private static ContactService cs = new ContactService(connectionString);
        private static string imagePath = "";

        public Add_Edit_From()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ContactViewModel vm = new ContactViewModel
            {
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                BirthDate = dateBirth.Value,
                ImagePath = imagePath,
                CountryID = Convert.ToInt16(txtCountryID.Text)
            };

            int newId = cs.Add(vm);

            MessageBox.Show($"The Contact successfully added with id: {newId} :-)", "Added Successfully", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            this.Close();
        }

        private void lnkSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Title = "Select an image";
            openFileDialog1.Filter = "Image File|*.jpeg;*.jpg;*.png;*.bmp;*.gif";
            openFileDialog1.Multiselect = false;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFileDialog1.FileName;
                picImage.Image = Image.FromFile(imagePath);  
            }
        }

        private void lnkDelImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            imagePath = string.Empty;
            picImage.Image = null;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ContactViewModel vm = new ContactViewModel
            {
                Id = Convert.ToInt32(this.Tag),
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                BirthDate = dateBirth.Value,
                ImagePath = imagePath,
                CountryID = Convert.ToInt16(txtCountryID.Text)
            };

            bool success = cs.Update(vm);

            if (success)
            {
                MessageBox.Show($"The Contact successfully updated :-)", "Updated Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.Close();
        }
    }
}
