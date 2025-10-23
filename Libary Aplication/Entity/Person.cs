using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libary_Aplication.Entity
{
    public class Person
    {
        public int id { get; set; }
        public string name { get; set; }
        public string surname { get; set; }
        public DateTime oluşturmatarihi  { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string yetki { get; set; }

        public Person() 
        { 

        }
        public Person(int id,string name,string surname,DateTime oluşturmatarihi,string username,string password,string yetki)
        {
            this.id=id;
            this.name=name;
            this.surname=surname;
            this.oluşturmatarihi=oluşturmatarihi;
            this.username=username; 
            this.password=password;
            this.yetki=yetki;

        }

        public void setid(int id)
        {
            this.id = id;
        }
        public int getid()
        {
            return this.id;
        }

        public void setname(string name)
        {
            this.name = name;
        }

        public string getname()
        {
            return this.name;
        }

        public void setsurname(string surname)
        {
            this.surname = surname;
        }

        public string getsurname()
        {
            return this.surname;
        }

        public void setoluşturmatarihi(DateTime olu)
        {
            this.oluşturmatarihi = olu;
        }

        public DateTime getoluşturmatarihi()
        {
            return this.oluşturmatarihi;
        }

        public void setusername(string username)
        {
            this.username = username;
        }

        public string getusername()
        {
            return this.username;
        }

        public void setpassword(string password)
        {
            this.password=password;
        }

        public string getpassword()
        {
            return this.password;
        }

        public void setyetki(string yetki)
        {
            this.yetki = yetki;
        }

        public string getyetki()
        {
            return this.yetki;
        }


        public override string ToString()
        {
            return "Name - Surname :" + this.name + " " + this.surname;
        }


    }
}
