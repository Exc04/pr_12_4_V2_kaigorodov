using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prakt_12_4_Kaigorodov
{
    public partial class Form1 : Form
    {
        Flower[] flowers = new Flower[10];
        public Form1()
        {
            InitializeComponent();

            textBox1.Text = "1";

            label1.BorderStyle = BorderStyle.FixedSingle;

            button1.Click += button1_Click;
            button2.Click += button2_Click;

            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(label1);

            flowers[0] = new Flower("Роза", "Кустовая", "Красный", "Нидерланды", 250, 60);
            flowers[1] = new Flower("Тюльпан", "Луковичный", "Желтый", "Россия", 80, 35);
            flowers[2] = new Flower("Хризантема", "Кустовая", "Белый", "Колумбия", 120, 50);
            flowers[3] = new Flower("Пион", "Многолетний", "Розовый", "Франция", 350, 45);
            flowers[4] = new Flower("Орхидея", "Экзотический", "Фиолетовый", "Таиланд", 800, 40);
            flowers[5] = new Flower("Лилия", "Луковичный", "Оранжевый", "Нидерланды", 180, 70);
            flowers[6] = new Flower("Гербера", "Сложноцветный", "Красный", "Кения", 90, 30);
            flowers[7] = new Flower("Ирис", "Корневищный", "Синий", "Россия", 110, 55);
            flowers[8] = new Flower("Гвоздика", "Травянистый", "Розовый", "Италия", 70, 25);
            flowers[9] = new Flower("Астра", "Однолетний", "Фиолетовый", "Польша", 95, 40);

            foreach (Flower f in flowers) listBox1.Items.Add(f);
        }

        void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) { MessageBox.Show("выбери цветок"); return; }
            Flower f = (Flower)listBox1.SelectedItem;
            label1.Text = f.GetFlowerInfo() + "\n\n" + f.GetStemLengthCategory() + "\n" + f.GetPriceCategory();
        }

        void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) { MessageBox.Show("выбери цветок"); return; }
            Flower f = (Flower)listBox1.SelectedItem;
            int n = int.Parse(textBox1.Text);
            f.CalculateBouquetCost(n, out double total);
            label1.Text = total.ToString("F2") + " руб";
        }
    }
}
