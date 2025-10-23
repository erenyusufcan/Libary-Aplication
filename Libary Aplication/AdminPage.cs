using Libary_Aplication.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Libary_Aplication
{
    public partial class AdminPage : Form
    {
        List<Person> Persons;
        public AdminPage(List<Person> Persons)
        {
            InitializeComponent();
        this.Persons=Persons;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void AdminPage_Load(object sender, EventArgs e)
        {
            foreach(Person person in Persons)
            {
                dataGridView1.Rows.Add(person.getid(),person.getname(),person.getsurname(),person.getoluşturmatarihi(),person.getusername(),person.getpassword(),person.getyetki());
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(txt_id.Text,txt_name.Text,txt_surname.Text,txt_oluşturmatarihi.Text,txt_username.Text,txt_password.Text,txt_yetki.Text);
        }

        private void btn_remove_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
        }

        public void celldoldurma()
        {
            txt_id.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txt_name.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txt_surname.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txt_oluşturmatarihi.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txt_username.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txt_password.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txt_yetki.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            celldoldurma();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            
            dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
            dataGridView1.Rows.Add(txt_id.Text,txt_name.Text,txt_surname.Text,txt_oluşturmatarihi.Text,txt_username.Text,txt_password.Text,txt_yetki.Text);
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            foreach (Control control in groupBox_useroperations.Controls)
            {
                if (control is TextBox)
                {
                    ((TextBox)control).Clear();
                }
                else if (control is MaskedTextBox)
                {
                    ((MaskedTextBox)control).Clear();
                }
            }
        }
    }
}
