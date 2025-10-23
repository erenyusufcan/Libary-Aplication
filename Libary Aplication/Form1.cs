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

namespace Libary_Aplication
{
    public partial class Form1 : Form
    {


        List<Person> Persons = new List<Person>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txt_username.Text=string.Empty;
            txt_password.Text=string.Empty;
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btn_login;
            Persons.Add(new Person(1, "Eren Yusuf", "Can", DateTime.Now, "canyusuferen", "3251", "admin"));
            Persons.Add(new Person(2, "Yavuz Selim", "Can", DateTime.Now, "panda5845", "3251.Can", "üye"));
            Persons.Add(new Person(3, "Şule", "Şahin", DateTime.Now, "susuko55", "131826", "üye"));
            Persons.Add(new Person(4, "Efe Berke", "Aydın", DateTime.Now, "efeberke55", "4731efe4731", "üye"));
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            txt_username.Text = string.Empty;
            txt_password.Text = string.Empty;   
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text.ToLower();
            string password = txt_password.Text.ToLower();
            bool found = false;

            foreach (Person person in Persons)
            {
                if (username == person.getusername().ToLower() && password == person.getpassword().ToLower())
                {
                    found = true;

                    if (person.getyetki() == "admin")
                    {
                        AdminPage adminpage = new AdminPage(Persons);
                        adminpage.Show();
                        this.Hide();
                    }
                    else if (person.getyetki() == "üye")
                    {
                        ÜyePage üyepage = new ÜyePage();
                        üyepage.Show();
                        this.Hide();
                    }

                    break; 
                }
            }

            
            if (!found)
            {
                MessageBox.Show("Kullanıcı adı veya şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
