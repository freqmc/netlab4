using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace netlab4
{
    public partial class Form1 : Form
    {
        private string[][] SavedData;
        private Helicopter helicopter;
        private Factory factory;
        private Teacher teacher;

        public Form1()
        {
            InitializeComponent();
            SavedData = new string[3][];
        }
        
        public class Helicopter
        {
            public string Model {  get; set; }
            public int Weight { get; set; }
            public double MaxSpeed { get; set; }

            public Helicopter(string model, int weight, double maxSpeed)
            {
                Model = model;
                Weight = weight;
                MaxSpeed = maxSpeed;
            }
        }

        public class Factory
        {
            public string Name;
            public int NumOfEmployee;
            public int YearOfCreate;
            public Factory(string name, int numOfEmployee, int yearOfCreate)
            {
                Name = name;
                NumOfEmployee = numOfEmployee;
                YearOfCreate = yearOfCreate;
            }
        }

        public class Teacher
        {
            public string Fio;
            public string School;
            public int YearOfStudy;

            public Teacher(string fio, string school, int yearOfStudy)
            {
                Fio = fio;
                School = school;
                YearOfStudy = yearOfStudy;
            }
        }
        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            label1.Text = "Модель";
            label2.Text = "Переносимый вес";
            label3.Text = "Скорость";
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox3.Checked = false;
            label1.Text = "Название завода";
            label2.Text = "Кол-во работников";
            label3.Text = "Год основания";
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            label1.Text = "ФИО";
            label2.Text = "Школа";
            label3.Text = "Стаж работы";
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                try
                {
                    helicopter = new Helicopter(textBox1.Text, int.Parse(textBox2.Text), double.Parse(textBox3.Text));
                    SavedData[0] = new string[] { helicopter.Model, helicopter.Weight.ToString(), helicopter.MaxSpeed.ToString() };
                }
                catch {
                    MessageBox.Show("Неправильный ввод данных");
                }
                
            }
            else 
            if (checkBox2.Checked)
            {
                try
                {
                    factory = new Factory(textBox1.Text, int.Parse(textBox2.Text), int.Parse(textBox3.Text));
                    SavedData[1] = new string[] { factory.Name, factory.NumOfEmployee.ToString(), factory.YearOfCreate.ToString() };
                }
                catch
                {
                    MessageBox.Show("Неправильный ввод данных");
                }
            }
            else 
            if (checkBox3.Checked)
            {
                try
                {
                    teacher = new Teacher(textBox1.Text, textBox2.Text, int.Parse(textBox3.Text));
                    SavedData[2] = new string[] { teacher.Fio, teacher.School, teacher.YearOfStudy.ToString() };
                }
                catch
                {
                    MessageBox.Show("Неправльный ввод данных");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked && SavedData[0] != null)
            {
                label4.Text = SavedData[0][0];
                label5.Text = SavedData[0][1];
                label6.Text = SavedData[0][2];
            } else if (checkBox2.Checked && SavedData[1] != null)
            {
                label4.Text = SavedData[1][0];
                label5.Text = SavedData[1][1];
                label6.Text = SavedData[1][2];
            } else if (checkBox3.Checked && SavedData[2] != null)
            {
                label4.Text = SavedData[2][0];
                label5.Text = SavedData[2][1];
                label6.Text = SavedData[2][2];
            }
        }
    }
}
