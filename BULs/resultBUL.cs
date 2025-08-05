using DALs;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BULs
{
    public class resultBUL
    {
        private resultDAL resultDAL = new resultDAL();

        public void SaveResult(resultDTO result)
        {
            resultDAL.SaveResult(result);
        }
    }
}
