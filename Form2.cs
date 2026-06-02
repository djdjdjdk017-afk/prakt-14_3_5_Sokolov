using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Praktika_14_345
{
    public partial class Form2 : Form
    {
        private List<Person> allPeople = new List<Person>();

        public Form2()
        {
            InitializeComponent();
            label_Status.Text = "Статус: Нажмите 'Загрузить данные'";
        }

        private void button_Load_Click(object sender, EventArgs e)
        {
            string filePath = "people.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Файл {filePath} не найден!", "Ошибка",
                    MessageBoxButtons.OK);
                label_Status.Text = "Статус: Файл не найден!";
                return;
            }

            try
            {
                allPeople.Clear();
                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(' ');

                    if (parts.Length >= 5)
                    {
                        Person person = new Person();
                        person.LastName = parts[0];
                        person.FirstName = parts[1];
                        person.Patronymic = parts[2];

                        if (int.TryParse(parts[3], out int age) && int.TryParse(parts[4], out int weight))
                        {
                            person.Age = age;
                            person.Weight = weight;
                            allPeople.Add(person);
                        }
                    }
                }

                label_Status.Text = $"Статус: Загружено {allPeople.Count} человек";

                listBox_Result.Items.Clear();
                foreach (Person p in allPeople)
                {
                    listBox_Result.Items.Add(p.ToString());
                }

                MessageBox.Show($"Загружено {allPeople.Count} записей!", "Успешно",
                    MessageBoxButtons.OK);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK);
                label_Status.Text = "Статус: Ошибка при загрузке!";
            }
        }

        private void button_Young_Click(object sender, EventArgs e)
        {
            if (allPeople.Count == 0)
            {
                MessageBox.Show("Сначала загрузите данные из файла!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listBox_Result.Items.Clear();

            int count = 0;
            foreach (Person p in allPeople)
            {
                if (p.Age < 40)
                {
                    listBox_Result.Items.Add(p.ToString());
                    count++;
                }
            }

            label_Status.Text = $"Статус: Люди младше 40 лет - {count} человек";

            if (count == 0)
            {
                listBox_Result.Items.Add("Нет людей младше 40 лет");
            }
        }

        private void button_Other_Click(object sender, EventArgs e)
        {
            if (allPeople.Count == 0)
            {
                MessageBox.Show("Сначала загрузите данные из файла!", "Предупреждение",
                    MessageBoxButtons.OK);
                return;
            }

            listBox_Result.Items.Clear();

            int count = 0;
            foreach (Person p in allPeople)
            {
                if (p.Age >= 40)
                {
                    listBox_Result.Items.Add(p.ToString());
                    count++;
                }
            }

            label_Status.Text = $"Статус: Люди 40 лет и старше - {count} человек";

            if (count == 0)
            {
                listBox_Result.Items.Add("Нет людей 40 лет и старше");
            }
        }
    }
}