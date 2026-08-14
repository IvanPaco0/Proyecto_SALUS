using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;

namespace DAL
{
    public abstract class _012IP_AbstractDAL<T> where T : class
    {
        protected SqlConnection _sqlserver;
        protected SqlCommand _sqlcommand;

        protected _012IP_AbstractDAL()
        {
            _sqlserver = new SqlConnection("Data Source=.;Initial Catalog=Salus;Integrated Security=True");
            _sqlcommand = new SqlCommand();
            _sqlcommand.Connection = _sqlserver;
            _sqlcommand.CommandType = System.Data.CommandType.Text;
        }
    }

}
