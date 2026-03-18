using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Taskool.Model;

namespace Taskool
{
    public partial class Form1 : Form
    {

        dbTarefasEntities ctx = new dbTarefasEntities();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void linkTeclado_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(@"C:\Program Files\Common Files\microsoft shared\ink\TabTip.exe");
            txtBoxUsuario.Focus();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new FormsCadastrar().Show();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            var usuarioBuscado = ctx.Usuario.FirstOrDefault(x => x.Usuario1 == txtBoxUsuario.Text || x.Email == txtBoxUsuario.Text);
            
            if (usuarioBuscado == null) {
                MessageBox.Show("Dados invalidos");
                return;
            }

            FormsTelaPrincipal form = new FormsTelaPrincipal(usuarioBuscado);
            form.Show();
            this.Hide();
        }

        private void btnEntrar_Enter(object sender, EventArgs e)
        {
            var usuarioBuscado = ctx.Usuario.FirstOrDefault(x => x.Usuario1 == txtBoxUsuario.Text);

            if(usuarioBuscado == null)
            {
                return;
            }
            if (usuarioBuscado.Foto != null)
            {
                using (MemoryStream ms = new MemoryStream(usuarioBuscado.Foto))
                {
                    ftUsuario.Image = Image.FromStream(ms);
                }
            }
        }

        private void txtBoxUsuario_KeyUp(object sender, KeyEventArgs e)
        {
            lblCapsLock.Visible = Control.IsKeyLocked(Keys.CapsLock);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblCapsLock.Visible= false;
        }

        private void txtBoxUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X))
            {
                e.SuppressKeyPress = true; // bloqueia a ação
            }
        }
    }
}
