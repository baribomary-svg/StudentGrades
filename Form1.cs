using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGrades
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }


            private void button1_Click(object sender, EventArgs e)
            { 

            double eng, m, sci, fil, his;

            if (double.TryParse(english.Text, out eng) &&
                double.TryParse(math.Text, out m) &&
                double.TryParse(science.Text, out sci) &&
                double.TryParse(filipino.Text, out fil) &&
                double.TryParse(history.Text, out his))
            {
                double average = (eng + m + sci + fil + his) / 5;
                string status;

                if (average >= 75)
                {
                    status = "Passed";
                }
                else
                {
                    status = "Failed";
                }
                label8.Text = "The total average of " + name.Text + "" + average.ToString("F2") + " - " + status;
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for all subjects.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
        }
    }

    

