using System;
using negocio;

namespace precentacion
{
    public partial class Default : System.Web.UI.Page
    {
        private readonly CNPersonas bll = new CNPersonas();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            bool acceso = bll.Login(txtUsuario.Text, txtClave.Text);
            if (acceso)
            {
                // Ruta raíz segura
                Response.Redirect("~/Principal.aspx");
            }
            else
            {
                lblMensaje.Text = "Usuario o clave incorrectos";
            }
        }
    }
}           