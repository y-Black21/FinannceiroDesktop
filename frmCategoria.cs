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
    #region Eventos
    public partial class frmCategoria : Form
    {
        public frmCategoria()
        {
            InitializeComponent();
        }

        int idRegistro = 0;

        private void frmCategoria_Load(object sender, EventArgs e)
        {
            Util.ConfigurarEstadoTela(Util.EstadoTela.Novo, btnCadastrar, btnAlterar, btnExcluir);
            Util.ConfigurarGrid(grdCategorias);
            ConsultarCategoria();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if(ValidarCampos())
            {
                Cadastrar();
                LimparCampos();
                ConsultarCategoria();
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
                AlterarCategoria();
                LimparCampos();
                ConsultarCategoria();
            }
            
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Util.MSG_EXCLUSAO, Util.TITULO_CONFIRMACAO, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Excluir();
                LimparCampos();
                ConsultarCategoria();
            }
        }

        private void grdCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //Verificar se tem linha
            if(grdCategorias.RowCount > 0 )
            {
                tb_categoria objLinhaClicada = (tb_categoria)grdCategorias.CurrentRow.DataBoundItem;
                //popular os campos
                txtNomeCategoria.Text = objLinhaClicada.nome_categoria;
                idRegistro = objLinhaClicada.id_categoria;

                Util.ConfigurarEstadoTela(Util.EstadoTela.Edicao, btnCadastrar, btnAlterar, btnExcluir);
            }
        }
        #endregion

        #region Métodos
        private void Excluir()
        {
            CategoriaDAO objDAO = new CategoriaDAO();

            try
            {
                objDAO.ExcluirCategoria(idRegistro);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO_EXCLUIR, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AlterarCategoria()
        {
            tb_categoria objCategoria = new tb_categoria();
            CategoriaDAO objDAO = new CategoriaDAO();

            try
            {
                objCategoria.nome_categoria = txtNomeCategoria.Text;
                objCategoria.id_categoria = idRegistro;
                objDAO.AlterarCategoria(objCategoria);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConsultarCategoria()
        {
            CategoriaDAO objDAO = new CategoriaDAO();
            List<tb_categoria> lstCategorias = objDAO.ConsultarCategoria(Util.CodigoLogado);
            //Ocultando as colunas
            grdCategorias.DataSource = lstCategorias;
            grdCategorias.Columns["id_categoria"].Visible = false;
            grdCategorias.Columns["id_usuario"].Visible = false;
            grdCategorias.Columns["tb_usuario"].Visible = false;
            grdCategorias.Columns["tb_movimento"].Visible = false;
            //Modificando o cabeçalho
            grdCategorias.Columns["nome_categoria"].HeaderText = "categoria";
        }

        private void Cadastrar()
        {
            tb_categoria objCategoria = new tb_categoria();
            CategoriaDAO objDAO = new CategoriaDAO();

            try
            {
                objCategoria.nome_categoria = txtNomeCategoria.Text;
                objCategoria.id_usuario = Util.CodigoLogado;

                objDAO.CadastrarCategoria(objCategoria);

                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidarCampos()
        {
            bool flag = true;
            string campos = string.Empty;

            if(txtNomeCategoria.Text.Trim() == string.Empty)
            {
                flag = false;
                campos = "\n- Nome";
            }
            if(!flag)
            {
                MessageBox.Show(Util.MSG_OBRIGATORIO + campos, Util.TITULO_ATENCAO, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return flag;
        }
        
        private void LimparCampos()
        {
            txtNomeCategoria.Clear();
            txtNomeCategoria.Focus();
            idRegistro = 0;
        }

        #endregion
    }
}
