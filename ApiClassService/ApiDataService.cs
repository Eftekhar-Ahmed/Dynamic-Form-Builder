using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClassService
{
    public  class ApiDataService
    {
        private ApiProcAccess APIDataService1;// = new ApiProcAccess("MSSQLConnStrQIA", "API");
        public ApiDataService(ApiAccParms pap1a)
        {
            this.APIDataService1 = new ApiProcAccess("MSSQLConnStrQIA", "API", pap1a);
        }

        public async Task<DataSet> GetDataSetAsync()
        {
            DataSet ds1 = new DataSet();
            try
            {
                ds1 = await this.APIDataService1.GetDataSetResultAsync();
            }
            catch (Exception exp)
            {

            }
            return await Task.FromResult(ds1);
        }


    }
}
