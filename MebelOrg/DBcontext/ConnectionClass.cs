using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MebelOrg.DBcontext
{
    internal class ConnectionClass
    {
        public static MebelOrgEntities1 connect = new MebelOrgEntities1();
        public static User CurrentUser = null;
    }
}
