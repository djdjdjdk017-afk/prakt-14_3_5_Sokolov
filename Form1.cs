using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Praktika_14_345
{
    public partial class Form1 : Form
    {
        private Queue<int> queue = new Queue<int>();

        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateDisplay()
        {
            listBox1.Items.Clear();
            foreach (int item in queue)
            {
                listBox1.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите число n!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            if (!int.TryParse(textBox1.Text, out int n))
            {
                MessageBox.Show("Введите корректное целое число!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            if (n <= 0)
            {
                MessageBox.Show("Число n должно быть больше 0!", "Ошибка",
                    MessageBoxButtons.OK);
                return;
            }

            queue.Clear();

            for (int i = 1; i <= n; i++)
            {
                queue.Enqueue(i);
            }

            UpdateDisplay();
            MessageBox.Show($"Очередь заполнена числами от 1 до {n}!\nВсего элементов: {queue.Count}",
                "Задание 3 - Выполнено", MessageBoxButtons.OK);
        }
    }
}