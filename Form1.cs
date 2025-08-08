using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MouseMessage_0394_Eileen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Asociar el evento MouseHover al botón
            button1.MouseHover += new EventHandler(button1_MouseHover);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sobre el botón", "Información confidencial", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            MessageBox.Show("Sobre el botón", "Información confidencial", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    
}
}
