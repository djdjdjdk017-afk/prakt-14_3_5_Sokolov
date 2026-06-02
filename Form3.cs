using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Praktika_14_345
{
    public partial class Form3 : Form
    {
        private List<Person> allPeople = new List<Person>();

        public Form3()
        {
            InitializeComponent();
            label_Status.Text = "Статус: Нажмите 'Загрузить данные'";
        }
        private void button_Load_Click(object sender, EventArgs e)
        {
            string namesFile = "people5.1.txt";
            string dataFile = "people5.2.txt";

            if (!File.Exists(namesFile))
            {
                MessageBox.Show($"Файл {namesFile} не найден!", "Ошибка");
                return;
            }

            if (!File.Exists(dataFile))
            {
                MessageBox.Show($"Файл {dataFile} не найден!", "Ошибка");
                return;
            }

            try
            {
                allPeople.Clear();

                string[] names = File.ReadAllLines(namesFile, Encoding.UTF8);
                string[] data = File.ReadAllLines(dataFile, Encoding.UTF8);

                for (int i = 0; i < names.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(names[i])) continue;

                    string[] nameParts = names[i].Split(' ');
                    string[] dataParts = data[i].Split(' ');

                    if (nameParts.Length >= 3 && dataParts.Length >= 2)
                    {
                        Person person = new Person();
                        person.LastName = nameParts[0];
                        person.FirstName = nameParts[1];
                        person.Patronymic = nameParts[2];
                        person.Age = int.Parse(dataParts[0]);
                        person.Weight = int.Parse(dataParts[1]);
                        allPeople.Add(person);
                    }
                }

                label_Status.Text = $"Загружено: {allPeople.Count}";
                MessageBox.Show($"Загружено {allPeople.Count} человек");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void button_SortGr_Click(object sender, EventArgs e)
        {
            if (allPeople.Count == 0)
            {
                MessageBox.Show("Сначала загрузите данные!");
                return;
            }

            listBox_Result.Items.Clear();

            var sorted = allPeople.OrderBy(p => p.Age).ToList();

            var grouped = sorted.GroupBy(p => p.FirstLetter).OrderBy(g => g.Key);

            foreach (var group in grouped)
            {
                listBox_Result.Items.Add(group.Key);
                foreach (var person in group)
                {
                    listBox_Result.Items.Add(person.ToString());
                }
            }

            label_Status.Text = "Готово";
        }
    }
}