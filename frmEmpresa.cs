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
    public partial class frmEmpresa : Form
    {
        public frmEmpresa()
        {
            InitializeComponent();
        }

        int idRegistro = 0;

        #region Eventos
        private void frmEmpresa_Load(object sender, EventArgs e)
        {
            Util.ConfigurarEstadoTela(Util.EstadoTela.Novo, btnCadastrar, btnAlterar, btnExcluir);
            Util.ConfigurarGrid(grdEmpresas);
            ConsultarEmpresa();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                Cadastrar();
                LimparCampos();
                ConsultarEmpresa();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            Util.ConfigurarEstadoTela(Util.EstadoTela.Novo, btnCadastrar, btnAlterar, btnExcluir);
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if(ValidarCampos())
            {
                AlterarEmpresas();
                LimparCampos();
                ConsultarEmpresa();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
                if (MessageBox.Show(Util.MSG_EXCLUSAO, Util.TITULO_CONFIRMACAO, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Excluir();
                    LimparCampos();
                    ConsultarEmpresa();
                }
        }

        private void grdEmpresas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (grdEmpresas.RowCount > 0)
            {
                tb_empresa objLinhaClicada = (tb_empresa)grdEmpresas.CurrentRow.DataBoundItem;

                txtNomeEmpresa.Text = objLinhaClicada.nome_empresa;
                txtTelefone.Text = objLinhaClicada.telefone_empresa;
                txtEndereco.Text = objLinhaClicada.endereco_empresa;

                idRegistro = objLinhaClicada.id_empresa;

                Util.ConfigurarEstadoTela(Util.EstadoTela.Edicao, btnCadastrar, btnAlterar, btnExcluir);
            }
        }
        #endregion

        #region Métodos
        private void ConsultarEmpresa()
        {
            EmpresaDAO objDAO = new EmpresaDAO();
            List<tb_empresa> lstEmpresas = objDAO.ConsultarEmpresa(Util.CodigoLogado);
            grdEmpresas.DataSource = lstEmpresas;
            //Ocultar as colunas 
            grdEmpresas.Columns["id_empresa"].Visible = false;
            grdEmpresas.Columns["id_usuario"].Visible = false;
            grdEmpresas.Columns["tb_movimento"].Visible = false;
            grdEmpresas.Columns["tb_usuario"].Visible = false;
            //Mudar o cabeçalho
            grdEmpresas.Columns["nome_empresa"].HeaderText = "Empresa";
            grdEmpresas.Columns["telefone_empresa"].HeaderText = "Telefone";
            grdEmpresas.Columns["endereco_empresa"].HeaderText = "Endereço";


            try
            {
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Excluir()
        {
            EmpresaDAO objDAO = new EmpresaDAO();

            try
            {
                objDAO.ExcluirEmpresa(idRegistro);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO_EXCLUIR, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AlterarEmpresas()
        {
            EmpresaDAO objDAO = new EmpresaDAO();
            tb_empresa objEmpresa = new tb_empresa();

            try
            {
                objEmpresa.nome_empresa = txtNomeEmpresa.Text;
                objEmpresa.telefone_empresa = txtTelefone.Text;
                objEmpresa.endereco_empresa = txtEndereco.Text;
                objEmpresa.id_empresa = idRegistro;

                objDAO.AlterarEmpresa(objEmpresa);

                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Cadastrar()
        {
            EmpresaDAO objDAO = new EmpresaDAO();
            tb_empresa objEmpresa = new tb_empresa();

            try
            {
                objEmpresa.nome_empresa = txtNomeEmpresa.Text;
                objEmpresa.telefone_empresa = txtTelefone.Text;
                objEmpresa.endereco_empresa = txtEndereco.Text;
                objEmpresa.id_usuario = Util.CodigoLogado;

                objDAO.CadastrarEmpresa(objEmpresa);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimparCampos()
        {
            txtNomeEmpresa.Clear();
            txtTelefone.Clear();
            txtEndereco.Clear();
            txtNomeEmpresa.Focus();
        }
        private bool ValidarCampos()
        {
            bool flag = true;
            string campos = string.Empty;

            if(txtNomeEmpresa.Text.Trim() == string.Empty)
            {
                flag = false;
                campos = "\n- Nome da Empresa";

                if(!flag)
                {
                    MessageBox.Show(Util.MSG_OBRIGATORIO + campos, Util.TITULO_ATENCAO , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            return flag;
        }

        #endregion
    }
}
