using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taskool.Model
{
    public partial class FormsTelaPrincipal : Form
    {
        private Usuario _usuarioLogado;
        string idiomaSelecionado = "PT";
        bool visivel = false;
        public FormsTelaPrincipal(Usuario usuario)
        {
            InitializeComponent();
            _usuarioLogado = usuario;
        }
        string saudacao;
        private void verifacarHorario()
        {
            DateTime horas = DateTime.Now;
            if (horas.Hour < 4)
            {
                if(idiomaSelecionado == "PT")
                {
                    saudacao = "Boa madrugada";
                }
                else
                {
                    saudacao = "Good sun-up";
                }
                
            }
            else if(horas.Hour < 12)
            {
                if (idiomaSelecionado == "PT")
                {
                    saudacao = "Bom dia";
                }
                else
                {
                    saudacao = $"Good morning";
                }
            }
            else if(horas.Hour < 18)
            {
                if (idiomaSelecionado == "PT")
                {
                    saudacao = "Boa tarde";
                }
                else
                {
                    saudacao = "Good afternoon";
                }
            } else
            {
                if (idiomaSelecionado == "PT")
                {
                    saudacao = "Boa noite";
                }
                else
                {
                    saudacao = "Good evening";
                }
            }
            lblSaudacao.Text = $"{saudacao}, {_usuarioLogado.Nome}!";
        }
        private void FormsTelaPrincipal_Load(object sender, EventArgs e)
        {
            labelHoras.Text = DateTime.Now.ToString("HH:mm");
            verifacarHorario();
            using (MemoryStream ms = new MemoryStream(_usuarioLogado.Foto))
            {
                imgPerfil.Image = Image.FromStream(ms);
            }
            linkEditarDados.Visible = false;
            linkSair.Visible = false;
        }

        private void btnPt_Click(object sender, EventArgs e)
        {
            btnEn.BackColor = Color.White;
            btnPt.BackColor = Color.Green;
            idiomaSelecionado = "PT";
            verifacarHorario();
        }

        private void btnEn_Click(object sender, EventArgs e)
        {
            btnPt.BackColor = Color.White;
            btnEn.BackColor = Color.Green;
            idiomaSelecionado = "EN";
            verifacarHorario();
        }

        private void imgPerfil_Click(object sender, EventArgs e)
        {
            if (visivel == false)
            {
                linkEditarDados.Visible = true;
                linkSair.Visible = true;
                visivel = true;
            } else if(visivel == true)
            {
                linkEditarDados.Visible = false;
                linkSair.Visible = false;
                visivel=false;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void linkSair_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Form1().Show();
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
