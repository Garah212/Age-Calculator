using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ageCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            DateTime birthDate = dateTimePickerBirth.Value;
            DateTime today = DateTime.Today;

            int age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age))
                age--;

            // حساب الأيام المتبقية لعيد الميلاد القادم
            DateTime nextBirthday = birthDate.AddYears(age + 1);
            int daysLeft = (nextBirthday - today).Days;

            // فرق الأيام الكلي منذ الولادة (اختياري للعرض)
            TimeSpan diff = today - birthDate;

            lblResult.Text =
                $"عمرك: {age} سنة\n" +
                $"عمرك بالأيام: {diff.Days} يوم\n" +
                $"الأيام المتبقية لعيد ميلادك: {daysLeft} يوم";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
