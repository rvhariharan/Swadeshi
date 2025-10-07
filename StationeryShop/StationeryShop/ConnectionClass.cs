using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace StationeryShop
{
    class ConnectionClass
    {
        public string GetConnection()
        {
           

            string fullpath = Application.StartupPath;
            
            string fullpath1 = fullpath.Substring(0, fullpath.IndexOf("\\bin"));
           
            return "Data Source=.\\SQLEXPRESS;AttachDbFilename=" + fullpath1 + "\\ssdb.mdf;Integrated Security=True;User Instance=True";
        }
    }
}
