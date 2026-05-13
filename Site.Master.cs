using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BIOGHET
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
				if (Page.IsPostBack.Equals(false))
        		{
					if (!String.IsNullOrWhiteSpace(CLSWEB_Parameter.RazaoSocial))
					{
						LbRazaoSocial.Text = CLSWEB_Parameter.RazaoSocial.ToUpper();
					}
				 }
            }
            catch(Exception ex)
            {

            }
            
        }

       
    }
}