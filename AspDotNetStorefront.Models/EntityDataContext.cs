using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AspDotNetStorefront.Models
{
    public partial class EntityDataContext
    {
        //MC 5/3/17 - We will no longer have to configure DBML manually for debug/release/staging/production
        public EntityDataContext() :  
            base(ConfigurationManager.ConnectionStrings["DBConn"].ToString())
        {
            OnCreated();
        }   
    }   
}
