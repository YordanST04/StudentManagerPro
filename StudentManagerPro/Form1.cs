using System;
using System.Windows.Forms;

// Проект: StudentManagerPro
// Автор: Йордан Стефанов
// Факултетен номер: Ф113288
// Описание: Малка Windows Forms система за добавяне на студенти

namespace StudentManagerPro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();   // Създава всички елементи от формата
        }


        // Бутон "Добави"
        // Събира данните от текстовите полета, валидира ги и добавя студент
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Това взима текста от полетата и премахваме празните интервали
            string name = txtName.Text.Trim();
            string fn = txtFN.Text.Trim();
            string gradeText = txtGrade.Text.Trim();

            // Проверява дали всички полета са попълнени
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(fn) ||
                string.IsNullOrWhiteSpace(gradeText))
            {
                MessageBox.Show(
                    "Моля, попълни всички полета.",
                    "Грешка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return; // Спира метода, ако липсват данни
            }

            // Създаваме нов студент (обект от класа Student)
            Student student = new Student(name, fn, gradeText);

            // Добавяме студента към ListBox
            lstStudents.Items.Add(student);

            // Изчистваме полетата и връщаме фокуса върху първото
            txtName.Clear();
            txtFN.Clear();
            txtGrade.Clear();
            txtName.Focus();
        }

        // Неизползвани автоматично генерирани методи
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }


        // Бутон "Изчисти"
        // Изчиства всички полета и списъка със студенти
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtFN.Clear();
            txtGrade.Clear();
            lstStudents.Items.Clear();
            txtName.Focus();
        }
    }
}
