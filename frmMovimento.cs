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
using DAO;

namespace FinannceiroDesktop
{
    public partial class frmMovimento : Form
    {
        public frmMovimento()
        {
            InitializeComponent();
        }
        #region Eventos

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if(ValidarCampos())
            {
                RealizarMovimento();
            }

        }
        private void frmMovimento_Load(object sender, EventArgs e)
        {
            CarregarCategoria();
            CarregarEmpresa();
            CarregarConta();
            LimparCampos();
        }

        #endregion

        #region Métodos
        private void RealizarMovimento()
        {

            try
            {
                new MovimentoDAO().RealizarMovimento(new tb_movimento
                {
                    data_movimento = dtpMovimento.Value.Date,
                    id_categoria = (int)cbCategoria.SelectedValue,
                    id_empresa = (int)cbEmpresa.SelectedValue,
                    id_conta = (int)cbConta.SelectedValue,
                    id_usuario = Util.CodigoLogado,
                    obs_movimento = txtObs.Text,
                    tipo_movimento = cbTipo.SelectedIndex,
                    valor_movimento = Convert.ToDecimal(txtValor.Text),
                });
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarConta();
                LimparCampos();
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CarregarConta()
        {
            List<tb_conta> lstContas = new ContaDAO().ConsultarConta(Util.CodigoLogado);

            for (int i = 0; i < lstContas.Count; i++)
            {
                lstContas[i].banco_conta += " / Conta: " + lstContas[i].agencia_conta + " - " + lstContas[i].numero_conta
                                         + " / Saldo: " + lstContas[i].saldo_conta.ToString("C2");
            }
            cbConta.DisplayMember = "banco_conta";
            cbConta.ValueMember = "id_conta";

            cbConta.DataSource = lstContas;
        }
        private void CarregarEmpresa()
        {
            cbEmpresa.DisplayMember = "nome_empresa";
            cbEmpresa.ValueMember = "id_empresa";

            cbEmpresa.DataSource = new EmpresaDAO().ConsultarEmpresa(Util.CodigoLogado);
        }
        private void CarregarCategoria()
        {
            cbCategoria.DisplayMember = "nome_categoria";
            cbCategoria.ValueMember = "id_categoria";

            cbCategoria.DataSource = new CategoriaDAO().ConsultarCategoria(Util.CodigoLogado);
        }

        private void LimparCampos()
        {
            dtpMovimento.Value = DateTime.Now;
            cbTipo.SelectedIndex = -1;
            txtValor.Clear();
            txtObs.Clear();
            cbCategoria.SelectedIndex = -1;
            cbEmpresa.SelectedIndex = -1;
            cbConta.SelectedIndex = -1;
            dtpMovimento.Focus();
        }
        private bool ValidarCampos()
        {
            bool flag = true;
            string campos = string.Empty;

            if(cbTipo.SelectedIndex == -1)
            {
                flag = false;
                campos = "\n- Tipos";
            }
            if (txtValor.Text.Trim() == string.Empty)
            {
                flag = false;
                campos += "\n- Valor";
            }
            if (cbCategoria.SelectedIndex == -1)
            {
                flag = false;
                campos += "\n- Categoria";
            }
            if (cbEmpresa.SelectedIndex == -1)
            {
                flag = false;
                campos += "\n- Empresa";
            }
            if (cbConta.SelectedIndex == -1)
            {
                flag = false;
                campos += "\n- Conta";
            }
            if (!flag)
            {
                MessageBox.Show(Util.MSG_OBRIGATORIO + campos, Util.TITULO_ATENCAO, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return flag;
        }

        #endregion

        
    }
}
