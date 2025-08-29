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
    public partial class frmMeusDados : Form
    {
        public frmMeusDados()
        {
            InitializeComponent();
        }

        string senhaAtual = string.Empty;

        #region ENUM
        private enum GrupoInformacao
        {
            Edicao,
            MudarSenha,
            VerificarSenha
        }
        #endregion

        #region Eventos
        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if(ValidarCampos(GrupoInformacao.VerificarSenha))
            {

            }
        }

        private void btnSalvarMeusDados_Click(object sender, EventArgs e)
        {
            if(ValidarCampos(GrupoInformacao.Edicao))
            {
                AlterarMeusDados();
            }
        }

        private void btnSalvarSenha_Click(object sender, EventArgs e)
        {
            if (ValidarCampos(GrupoInformacao.MudarSenha))
            {
                AlterarSenha();
            }
        }

        private void frmMeusDados_Load(object sender, EventArgs e)
        {
            LiberarCamposSenha(GrupoInformacao.VerificarSenha);
            CarregarMeusDados();
        }
        #endregion

        #region Métodos
        private void LImparCampos()
        {
            txtNovaSenha.Clear();
            txtRepitaSenha.Clear();
            txtSenhaAtual.Clear();
        }

        private void AlterarSenha()
        {
            UsuarioDAO objDAO = new UsuarioDAO();
            tb_usuario objUsuario = new tb_usuario();
            try
            {

                objUsuario.senha_usuario = txtNovaSenha.Text;
                objUsuario.id_usuario = Util.CodigoLogado;

                objDAO.AlterarSenha(objUsuario);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LiberarCamposSenha(GrupoInformacao.VerificarSenha);
                senhaAtual = txtNovaSenha.Text;
                LImparCampos();
            }


            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AlterarMeusDados()
        {
            UsuarioDAO objDAO = new UsuarioDAO();
            tb_usuario objUsuario = new tb_usuario();

            try
            {
                objUsuario.nome_usuario = txtNome.Text;
                objUsuario.email_usuario = txtEmail.Text;
                objUsuario.id_usuario = Util.CodigoLogado;

                objDAO.AlterarMeusDados(objUsuario);
                MessageBox.Show(Util.MSG_SUCESSO, Util.TITULO_SUCESSO, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show(Util.MSG_ERRO, Util.TITULO_ERRO, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarMeusDados()
        {
            UsuarioDAO objDAO = new UsuarioDAO();
            tb_usuario objUsuario = objDAO.CarregarMeusDados(Util.CodigoLogado);
            txtNome.Text = objUsuario.nome_usuario;
            txtEmail.Text = objUsuario.email_usuario;
            senhaAtual = objUsuario.senha_usuario;
        }

        private void LiberarCamposSenha(GrupoInformacao grupo)
        {
            switch (grupo)
            {
                case GrupoInformacao.VerificarSenha:

                    txtNovaSenha.Enabled = false;
                    txtRepitaSenha.Enabled = false;
                    btnSalvarSenha.Enabled = false;

                    txtSenhaAtual.Enabled = true;
                    btnVerificar.Enabled = true;
                    break;

                case GrupoInformacao.MudarSenha:
                    txtNovaSenha.Enabled = true;
                    txtRepitaSenha.Enabled = true;
                    btnSalvarSenha.Enabled = true;

                    txtSenhaAtual.Enabled = false;
                    btnVerificar.Enabled = false;
                    break;
            }

        }


        private bool ValidarCampos(GrupoInformacao grupo)
        {
            bool flag = true;
            string campos = string.Empty;

            switch (grupo)
            {
                case GrupoInformacao.Edicao:
                    if (txtNome.Text.Trim() == string.Empty)
                    {
                        flag = false;
                        campos = "\n- Nome";
                    }

                    if (txtEmail.Text.Trim() == string.Empty)
                    {
                        flag = false;
                        campos += "\n- E-mail";
                    }
                    else if (!Util.IsValidEmail(txtEmail.Text.Trim()))
                    {
                        flag = false;
                        campos += "\n- O e-mail está incorreto!";
                    }
                    else if (!new UsuarioDAO().VerificarEmailDuplicado(txtEmail.Text.Trim(), Util.CodigoLogado))
                    {
                        flag = false;
                        campos += "\n- O e-mail já está cadastrado!";
                    }
                    break;

                case GrupoInformacao.VerificarSenha:

                    if (txtSenhaAtual.Text.Trim() == string.Empty)
                    {
                        flag = false;
                        campos = "\n- Senha atual";
                    }
                    else if(txtSenhaAtual.Text.Trim() != senhaAtual)
                    {
                        flag = false;
                        campos = "\n- A senha atual está incorreta!";
                    }
                    else
                    {
                        LiberarCamposSenha(GrupoInformacao.MudarSenha);
                    }

                    break;
                case GrupoInformacao.MudarSenha:

                    if (txtSenhaAtual.Text.Trim() == string.Empty)
                    {
                        flag = false;
                        campos = "\n- Senha";
                    }
                    else if (txtNovaSenha.Text.Trim().Length < 6)
                    {
                        flag = false;
                        campos = "\n- A senha deverá conter no mínimo, 6 caracteres!";
                    }
                    else if (txtNovaSenha.Text.Trim() != txtRepitaSenha.Text.Trim())
                    {
                        flag = false;
                        campos = "\n- A senha e repetir senha, não são iguais!";
                    }

                    break;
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
