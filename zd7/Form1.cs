using System;
using System.Windows.Forms;

namespace zd7
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double GetFinalSum(double amount)
        {
            double discount = 0;

            if (amount >= 1000 && amount <= 5000)
            {
                discount = 0.05;
            }
            else if (amount > 5000)
            {
                discount = 0.10;
            }

            return amount * (1 - discount);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtAmount.Text, out double inputAmount))
            {
                if (inputAmount < 0)
                {
                    MessageBox.Show("Сумма не может быть отрицательной!");
                    return;
                }

                double finalSum = GetFinalSum(inputAmount);


                lblResultText.Text = $"Итоговая сумма: {finalSum:F2} руб.";
            }
            else
            {
                // если ввели буквы вместо цифр
                MessageBox.Show("Пожалуйста, введите корректное число.");
            }
        }
    }
}
