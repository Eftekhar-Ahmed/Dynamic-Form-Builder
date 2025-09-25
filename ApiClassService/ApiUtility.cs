using Newtonsoft.Json;
using System.Data;
using System.IO.Compression;
using System.Text;


namespace ApiClassService
{
    public static class ApiUtility
    {
        public static DataAccParms ConvertApiAccParams2DataAccParms(ApiAccParms pap1a)
        {
            DataSet? ds1 = JsonConvert.DeserializeObject<DataSet>(pap1a.parmJson1);
            if (ds1 != null) ds1.DataSetName = pap1a.ds1nam;

            DataSet? ds2 = JsonConvert.DeserializeObject<DataSet>(pap1a.parmJson2);
            if (ds2 != null) ds2.DataSetName = pap1a.ds2nam;

            var papd1 = new DataAccParms(pap1a.ProcName, pap1a.ProcID,
                ds1, ds2, pap1a.parmBin01, pap1a.parm01, pap1a.parm02, pap1a.parm03, pap1a.parm04, pap1a.parm05, pap1a.parm06,
                pap1a.parm07, pap1a.parm08, pap1a.parm09, pap1a.parm10, pap1a.parm11, pap1a.parm12, pap1a.parm13, pap1a.parm14,
                pap1a.parm15, pap1a.parm16, pap1a.parm17, pap1a.parm18, pap1a.parm19, pap1a.parm20);

            return papd1;
        }

        public static string StrCompress(string s)
        {
            var bytes = Encoding.Unicode.GetBytes(s);
            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(mso, CompressionMode.Compress))
                {
                    msi.CopyTo(gs);
                }
                return Convert.ToBase64String(mso.ToArray());
            }
        }

        public static DataTable GetErrorTable(string Location1 = "", string Src1 = "", string Msg1 = "")
        {
           
            DataTable tbl1 = new DataTable("ErrorTable");
            tbl1.Columns.Add("errornumber", typeof(Int32));
            tbl1.Columns.Add("errorseverity", typeof(Int32));
            tbl1.Columns.Add("errorstate", typeof(Int32));
            tbl1.Columns.Add("errorprocedure", typeof(String));
            tbl1.Columns.Add("process_id", typeof(String));
            tbl1.Columns.Add("errorline", typeof(Int32));
            tbl1.Columns.Add("errormessage", typeof(String));          
            tbl1.Rows.Add(new Object[] { 0, 0, 0, Location1, Src1, 0, Msg1 });
            return tbl1;
        }


    }
}
