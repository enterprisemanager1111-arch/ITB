using System.Configuration;

namespace Hvrx.DataAccess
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
