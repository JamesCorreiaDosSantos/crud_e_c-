using System;
using System.Data;
using System.Windows.Forms;

namespace _2020_Seg_SBD
{
    public partial class frmCliente : Form
    {
        public frmCliente()
        {
            InitializeComponent();

            // Cadastro o = new Cadastro();
            // o.ResetarBaseDados();
            // Carregar os dados do BD:
            // Carregar();
        }


        private void tsbFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsbIncluir_Click(object sender, EventArgs e)
        {
            grbOpcoes.Visible = true;
            Limpar();

            txtNome.ReadOnly = false;
            txtTelefone.ReadOnly = false;
            this.cpfTxtBox.ReadOnly = false;
            this.emailTxtBox.ReadOnly = false;
            this.dtNascimentoDatePicker.Enabled = true;
            this.lblConsulta.Text = "Inclusão";
        }

        private void Limpar()
        {
            this.txtCodigo.Clear();
            this.txtNome.Clear();
            this.txtTelefone.Clear();
            this.cpfTxtBox.Clear();
            this.emailTxtBox.Clear();
            this.dtNascimentoDatePicker.Value = DateTime.Now;
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            // Chamar código para inclusão do cliente:
            Cadastro oCad = new Cadastro();
            oCad.PessoaNome = this.txtNome.Text;
            oCad.PessoaCpf = this.cpfTxtBox.Text.Replace(".", "").Replace("-", "").Replace("\\", "");
            oCad.PessoaEmail = this.emailTxtBox.Text;
            oCad.PessoaDataNascimento = this.dtNascimentoDatePicker.Value;
            oCad.PessoaTelefone = this.txtTelefone.Text.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");

            if (this.lblConsulta.Text.Equals("Inclusão"))
            {
                oCad.Gravar(0);
            }
            else
            {
                oCad.Gravar(Convert.ToInt16(this.txtCodigo.Text));
            }

            grbOpcoes.Visible = false;
            // Carregar os dados do BD:
            Carregar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            grbOpcoes.Visible = false;
            // Carregar os dados do BD:
            Carregar();
        }

        private void frmCliente_Load(object sender, EventArgs e)
        {
            // Carregar os dados do BD:
            Carregar();
        }

        private void Carregar()
        {
            BindingSource dados = new BindingSource();
            dados.DataSource = new Cadastro().Listar();
            dgvDados.DataSource = dados;

            txtNome.ReadOnly = true;
            txtTelefone.ReadOnly = true;
            cpfTxtBox.ReadOnly = true;
            emailTxtBox.ReadOnly = true;
            dtNascimentoDatePicker.Enabled = false;
            this.dgvDados.Enabled = true;

            this.lblConsulta.Text = "Consulta";

        }

        private void dgvDados_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.txtCodigo.Text = dgvDados.Rows[dgvDados.CurrentRow.Index].Cells[0].Value.ToString();
            this.txtNome.Text = dgvDados.Rows[dgvDados.CurrentRow.Index].Cells[1].Value.ToString();
            this.cpfTxtBox.Text = dgvDados.Rows[dgvDados.CurrentRow.Index].Cells[2].Value.ToString();
            this.emailTxtBox.Text = dgvDados.Rows[dgvDados.CurrentRow.Index].Cells[3].Value.ToString();
            this.txtTelefone.Text = dgvDados.Rows[dgvDados.CurrentRow.Index].Cells[5].Value.ToString();
            DateTime parsedDate;
            if (DateTime.TryParse(dgvDados.Rows[dgvDados.CurrentRow.Index].Cells[4].Value.ToString(), out parsedDate))
            {
                this.dtNascimentoDatePicker.Value = parsedDate;
            }
            else
            {
                MessageBox.Show("Data de nascimento inválida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tsbAlterar_Click(object sender, EventArgs e)
        {
            // O botão alterar habilita os controles, da mesma forma que o incluir.
            // Só não limpa os mesmos, pois os dados a serem alterados já estão na tela.
            grbOpcoes.Visible = true;
            txtNome.ReadOnly = false;
            txtTelefone.ReadOnly = false;
            this.cpfTxtBox.ReadOnly = false;
            this.emailTxtBox.ReadOnly = false;
            this.dtNascimentoDatePicker.Enabled = true;
            this.dgvDados.Enabled = false;
            this.lblConsulta.Text = "Alteração";

        }

        private void tsbExcluir_Click(object sender, EventArgs e)
        {
            this.lblConsulta.Text = "EXCLUSÃO";
            var resp = MessageBox.Show("Deseja excluir o registro " + this.txtCodigo.Text + "?",
                "Confirma", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
            {
                Cadastro o = new Cadastro();
                o.Excluir(Convert.ToInt32(this.txtCodigo.Text));
            }
            Carregar();
        }

    }
}

