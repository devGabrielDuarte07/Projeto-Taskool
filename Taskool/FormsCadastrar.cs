using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Taskool.Model;

namespace Taskool
{
    public partial class FormsCadastrar : Form
    {
        dbTarefasEntities ctx = new dbTarefasEntities();
 

        public FormsCadastrar()
        {
            InitializeComponent();
        }

        private bool ValidarEmail()
        {
            string email = TxtEmail.Text;
            string padrao = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, padrao);
        }
        bool dataSelecionada = false;
        private void btnSalvar_Click(object sender, EventArgs e)
        {

            if (TxtNome.Text == "" || TxtEmail.Text == "" || TxtTelefone.Text == "" || TxtUsuario.Text == "")
            {
                MessageBox.Show("Preencha todos os campos");
                return;
            }

            if (!ValidarEmail())
            {
                MessageBox.Show("Email inválido");
                TxtEmail.Focus();
                return;
            }

            Usuario user = new Usuario();

            user.Nome = TxtNome.Text;
            user.Email = TxtEmail.Text;
            user.Telefone = TxtTelefone.Text;
            user.Usuario1 = TxtUsuario.Text;
            if (ftCredencial.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    ftCredencial.Image.Save(ms, ImageFormat.Png);
                    user.Foto = ms.ToArray();
                }
            }

            ctx.Usuario.Add(user);
            ctx.SaveChanges();
            MessageBox.Show("Usuário cadastrado com sucesso");
            this.Close();
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Selecionar imagem";
            dialog.Filter = "Imagens (*.jpg;*.png;)|*.jpg;*.png;";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string caminho = dialog.FileName;

                // Exemplo: colocar a imagem em um PictureBox
                ftCredencial.Image = Image.FromFile(caminho);
            }
        }

        private void btnGerarAleatorio_Click(object sender, EventArgs e)
        {
            string dados = TxtNome.Text;
            DateTime? dataNasci = null;

            if (dataNasc.CustomFormat != " ")
            {
                dataNasci = dataNasc.Value;
            }
            string[] partes = dados.Split(' ');
            if (partes.Length >= 2 && dataSelecionada) 
            {
                string primeiroNome = partes[0];
                string ultimoSobrenome = partes[partes.Length - 1];
                string ano2Digitos = dataNasci.Value.ToString("yy");
                TxtUsuario.Text = $"{primeiroNome}.{ultimoSobrenome}{ano2Digitos}.";
            }
            else
            {
                MessageBox.Show("Digite nome completo e coloque a data de nascimento");
                TxtNome.Focus();
            }
        }

        private void FormsCadastrar_Load(object sender, EventArgs e)
        {
            dataNasc.Format = DateTimePickerFormat.Custom;
            dataNasc.CustomFormat = "  /  /";
            dataSelecionada = false;
        }

        private void dataNasc_ValueChanged(object sender, EventArgs e)
        {
            dataNasc.CustomFormat = "dd/MM/yyyy";
            dataSelecionada = true;
        }
    }
}
