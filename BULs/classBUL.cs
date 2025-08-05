using DALs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BULs
{
    
    public class classBUL
    {

        private classDAL classDAL = new classDAL();
        public List<int> GetAllClassIds()
        {
            return classDAL.GetAllClassIds();
        }

    }
}
