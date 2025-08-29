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
using FinannceiroDesktop.Class;

namespace FinannceiroDesktop
{
    public partial class frmCadastro : Form
    {
        public frmCadastro()
        {
            InitializeComponent();
        }

        #region Eventos
        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if(ValidarCampos())
            {
                Cadastrar();
            }
        }
        #endregion

        #region Métodos
        private void Cadastrar()
        {
            //Criar meu obj que será preenchido com as informações da tela
            tb_usuario objUsuario = new tb_usuario();
            //Cria o obj para criar o método
            UsuarioDAO objDAO = new UsuarioDAO();

            try
            {
                //Preencher os atributos do obj
                objUsuario.nome_usuario = txtNome.Text;
                objUsuario.email_usuario = txtEmail.Text;
                objUsuario.senha_usuario = txtSenha.Text;
                objUsuario.data_cadastro = DateTime.Now;

                //Chama o método
                objDAO.CadastrarUsuario(objUsuario);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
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

            if(txtNome.Text.Trim() == string.Empty)
            {
                flag = false;
                campos = "\n- Nome";
            }

            if(txtEmail.Text.Trim() == string.Empty)
            {
                flag = false;
                campos += "\n- E-mail";
            }
            else if(!Util.IsValidEmail(txtEmail.Text.Trim()))
            {
                flag = false;
                campos += "\n- O e-mail já está incorreto!";
            }
            else if (!new UsuarioDAO().VerificarEmailDuplicado(txtEmail.Text.Trim()))
            {
                flag = false;
                campos += "\n- O e-mail já está cadastrado!";
            }

            if (txtSenha.Text.Trim() == string.Empty)
            {
                flag = false;
                campos += "\n- Senha";
            }else if (txtSenha.Text.Trim().Length < 6)
            {
                flag = false;
                campos += "\n- A senha deverá conter no mínimo, 6 caracteres!";
            }else if(txtSenha.Text.Trim() != txtRepetirSenha.Text.Trim())
            {
                flag = false;
                campos += "\n- A senha e repetir senha, não são iguais!";
            }

            if(!flag)
            {
                MessageBox.Show(Util.MSG_OBRIGATORIO + campos, Util.TITULO_ATENCAO, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return flag;

        }
        #endregion
    }
}
