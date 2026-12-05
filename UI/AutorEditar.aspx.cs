using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using BE;
using BL;

namespace UI
{
    public partial class AutorEditar : System.Web.UI.Page
    {
        private AutorBL autorBL=new AutorBL();

        protected void Page_Load(object sender, EventArgs e)
        {
            int ID = Convert.ToInt32(Request.QueryString["param"]);
            AutorBE autorBE = autorBL.FindById(ID);
            
            //mostrar
            txtID.Text = ID.ToString();
            txtApellido.Text=autorBE.Apellido.ToString();
            txtNombre.Text=autorBE.Nombre.ToString();
            txtFechaNacimiento.Text = autorBE.FechaNacimiento.ToString();
            txtNaciolalidad.Text=autorBE.Nacionalidad.ToString();
        }
    }
}