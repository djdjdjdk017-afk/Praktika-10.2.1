using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr10_2_1
{
    public partial class Form1 : Form
    {
        private int[,] array;

        public Form1()
        {
            InitializeComponent();
            InitializeArray();
            DisplayArray();
        }

        private void InitializeArray()
        {
            array = new int[,]
            {
                { 5, 12, 0, 8, 3 },
                { 1, 9, 0, 15, 4 },
                { 7, 20, 2, 11, 0 },
                { 0, 6, 14, 0, 9 }
            };
        }

        private void DisplayArray()
        {
            string displayText = "Исходный массив:\r\n\r\n";

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    displayText += array[i, j].ToString().PadLeft(4) + " ";
                }
                displayText += "\r\n";
            }

            textBox1.Text = displayText;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sumSecondColumn = 0;
            for (int i = 0; i < array.GetLength(0); i++)
            {
                if (array[i, 1] > 10)
                {
                    sumSecondColumn += array[i, 1];
                }
            }

            int nonZeroCountFirstRow = 0;
            for (int j = 0; j < array.GetLength(1); j++)
            {
                if (array[0, j] != 0)
                {
                    nonZeroCountFirstRow++;
                }
            }

            label1.Text = $"Сумма элементов 2-го столбца > 10: {sumSecondColumn}";
            label2.Text = $"Ненулевых элементов в 1-й строке: {nonZeroCountFirstRow}";
        }
    }
}