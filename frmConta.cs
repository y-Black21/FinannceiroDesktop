using DAO;
using FinannceiroDesktop.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinannceiroDesktop
{
    public partial class frmConta : Form
    {
        public frmConta()
        {
            InitializeComponent();
        }

        int idRegistro = 0;
        #region Eventos
        private void frmConta_Load(object sender, EventArgs e)
        {
            Util.ConfigurarEstadoTela(Util.EstadoTela.Novo, btnCadastrar, btnAlterar, btnExcluir);
            Util.ConfigurarGrid(grdContas);
            ConsultarContas();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
           if (ValidarCampos())
            {
                Cadastrar();
                LimparCampos();
                ConsultarContas();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Util.ConfigurarEstadoTela(Util.EstadoTela.Novo, btnCadastrar, btnAlterar, btnExcluir);
            LimparCampos();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                AlterarConta();
                LimparCampos();
                ConsultarContas();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Util.MSG_EXCLUSAO, Util.TITULO_CONFIRMACAO, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Excluir();
                LimparCampos();
                ConsultarContas();
            }
        }

        private void grdContas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(grdContas.RowCount > 0)
            {
                tb_conta objLinhaClicada = (tb_conta)grdContas.CurrentRow.DataBoundItem;
                txtNomeBanco.Text = objLinhaClicada.banco_conta;
                txtAgencia.Text = objLinhaClicada.agencia_conta;
                txtNumero.Text = objLinhaClicada.numero_conta;
                txtSaldo.Text = objLinhaClicada.saldo_conta.ToString();

                idRegistro = objLinhaClicada.id_conta;

                Util.ConfigurarEstadoTela(Util.EstadoTela.Edicao, btnCadastrar, btnAlterar, btnExcluir);
            }
        }
        #endregion

        #region Métodos
        private void ConsultarContas()
        {
            grdContas.DataSource = new ContaDAO().ConsultarConta(Util.CodigoLogado);
            grdContas.Columns["id_conta"].Visible = false;
            grdContas.Columns["id_usuario"].Visible = false;
            grdContas.Columns["tb_usuario"].Visible = false;
            grdContas.Columns["tb_movimento"].Visible = false;

            grdContas.Columns["banco_conta"].HeaderText = "Banco";
            grdContas.Columns["agencia_conta"].HeaderText = "Agência";
            grdContas.Columns["numero_conta"].HeaderText = "Numero";
            grdContas.Columns["saldo_conta"].HeaderText = "Saldo";
           
        }
        private void Excluir()
        {
            try
            {
                new ContaDAO().ExcluirConta(idRegistro);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO_EXCLUIR, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AlterarConta()
        {
            try
            {
                new ContaDAO().AlterarConta(new tb_conta
                {
                    agencia_conta = txtAgencia.Text,
                    banco_conta = txtNomeBanco.Text,
                    id_usuario = Util.CodigoLogado,
                    numero_conta = txtNumero.Text,
                    saldo_conta = Convert.ToDecimal(txtSaldo.Text),
                    id_conta = idRegistro
                });
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cadastrar()
        {
           
            try
            {
                new ContaDAO().CadastrarConta(new tb_conta
                {
                    agencia_conta = txtAgencia.Text,
                    banco_conta = txtNomeBanco.Text,
                    id_usuario = Util.CodigoLogado,
                    numero_conta = txtNumero.Text,
                    saldo_conta = Convert.ToDecimal(txtSaldo.Text),

                });

                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            txtAgencia.Clear();
            txtNomeBanco.Clear();
            txtNumero.Clear();
            txtSaldo.Clear();
            txtNomeBanco.Focus();
        }
        private bool ValidarCampos()
        {
            bool flag = true;
            string campos = string.Empty;

            if (txtNomeBanco.Text.Trim() == string.Empty)
            {
                flag = false;
                campos = "\n- Nome do banco";
            }
            if (txtAgencia.Text.Trim() == string.Empty)
            {
                flag = false;
                campos += "\n- Agência";
            }
            if (txtNumero.Text.Trim() == string.Empty)
            {
                flag = false;
                campos += "\n- Número";
            }
            if (txtSaldo.Text.Trim() == string.Empty)
            {
                flag = false;
                campos += "\n- Saldo";
            }
            if (!flag)
            {
                MessageBox.Show(Util.MSG_OBRIGATORIO + campos, Util.TITULO_ATENCAO, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return flag;
            #endregion
        }
    }
}
