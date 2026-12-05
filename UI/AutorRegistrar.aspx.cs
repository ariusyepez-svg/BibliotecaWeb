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
    public partial class AutorListar : System.Web.UI.Page
    {
        private AutorBL autorBL = new AutorBL();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            string Apellido=txtApellido.Text;
            string Nombre=txtNombre.Text;
            DateTime fecha_nacimiento = Convert.ToDateTime(txtFechaNacimiento.Text);
            int nacionalidad = Convert.ToInt32(txtNaciolalidad.Text);

            AutorBE autorBE=new AutorBE(Apellido,Nombre,fecha_nacimiento,nacionalidad);
            autorBL.Insert(autorBE);

            Response.Redirect("~/AutorListar.aspx");
        }
    }
}