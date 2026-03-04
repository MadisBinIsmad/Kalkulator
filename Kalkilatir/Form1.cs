using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kalkilatir
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double angka1, angka2, hasil;
        string operasi;

        private void btn1_Click(object sender, EventArgs e)
        {
            tbinput.Text = tbinput.Text + "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            tbinput.Text = tbinput.Text + "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            tbinput.Text = tbinput.Text + "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            tbinput.Text = tbinput.Text + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            tbinput.Text = tbinput.Text + "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            tbinput.Text = tbinput.Text + "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            tbinput .Text = tbinput.Text + "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            tbinput .Text = tbinput.Text + "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            tbinput .Text = tbinput.Text + "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            tbinput .Text = tbinput.Text + "0";
        }

        private void tbinput_TextChanged(object sender, EventArgs e)
        {

        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            operasi = "+";
            angka1 = double.Parse(tbinput.Text);
            tbinput.Text = "";
        }

        private void btnkali_Click(object sender, EventArgs e)
        {
            operasi = "*";
            angka1 = double.Parse(tbinput.Text);
            tbinput.Text = "";
        }
        
        
        //btnsama dengan ini lupa beri variable
        private void button1_Click(object sender, EventArgs e)
        {
            angka2 = double.Parse(tbinput.Text);
            switch (operasi)
            {
                case "+":
                    hasil = angka1 + angka2;
                    tbinput.Text = hasil.ToString();
                    break;
                case "-":
                    hasil = angka1 - angka2;
                    tbinput.Text = hasil.ToString();
                    break;
                case "*":
                    hasil = angka1 * angka2;
                    tbinput.Text = hasil.ToString();
                    break;
                case "/":
                    hasil = angka1 / angka2;
                    tbinput.Text = hasil.ToString();
                    break;
            }
        }

        private void btnkurang_Click(object sender, EventArgs e)
        {
            operasi = "-";
            angka1 = double.Parse(tbinput.Text);
            tbinput.Text = "";
        }

        private void btnbagi_Click(object sender, EventArgs e)
        {
            operasi = "/";
            angka1 = double.Parse(tbinput.Text);
            tbinput.Text = "";
        }
    }
}
