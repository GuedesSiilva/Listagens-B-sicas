using Listagens_Básicas.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Listagens_Básicas.Components
{
    public partial class PessoaControl : UserControl
    {
        public Pessoa Pessoa { get; set; }

        public PessoaControl()
        {
            InitializeComponent();
        }

        public PessoaControl(Pessoa pessoa)
        {
            InitializeComponent();
            this.Pessoa = pessoa;

            if (pessoa.Foto != null)
            {
                pictureBox1.Image = Image.FromStream(new MemoryStream(pessoa.Foto));
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                pictureBox1.Image = null;
            }
            label1.Text = $"Nome: {pessoa.Nome}";
            label2.Text = $"CPF: {pessoa.CPF}";
            label3.Text = $"Idade: {pessoa.DataNascimento.Value.ToShortDateString()}";
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
