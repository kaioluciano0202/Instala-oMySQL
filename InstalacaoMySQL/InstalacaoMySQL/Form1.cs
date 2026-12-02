using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InstalacaoMySQL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void Btn_Mensagem_Click(object sender, EventArgs e)
        {
            notifyIcon1.ShowBalloonTip(10, "Notificação", Txt_Notificacao.Text, ToolTipIcon.Warning);
            Txt_Notificacao.Clear();
        }
    }
}
