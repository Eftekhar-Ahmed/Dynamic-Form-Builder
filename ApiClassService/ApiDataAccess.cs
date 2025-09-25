using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ApiClassService
{
    [Serializable]
    public class ApiDataAccess
    {
        
        private SqlConnection m_Conn = new SqlConnection();
        private Hashtable m_Erroobj;
        public ApiDataAccess(string ConnStr, string ConnType, ApiAccParms pap1a)

        {
            string MSSQLConnStrAPIa = "TASDESK11\\SQL2K22ENT;";
            string dbName = pap1a.DbName;
            string dbAuth1 = "User ID=" + pap1a.UserID + ";Password=" + pap1a.UserPwd;
            dbAuth1 = dbAuth1 + ";MultipleActiveResultSets=False;TrustServerCertificate=True;Connect Timeout=600;Max Pool Size=200";
            switch (ConnType)
            {
                case "Fixed":
                    MSSQLConnStrAPIa = ConnStr;
                    break;
                case "API":
                    MSSQLConnStrAPIa = this.MSSQLConnStrAPI(ConnStr);
                    break;
            }
            this.m_Conn = new SqlConnection(MSSQLConnStrAPIa + ";Database=" + dbName + ";" + dbAuth1);
            this.m_Erroobj = new Hashtable();
        }
        private string MSSQLConnStrAPI(string ConnStr1)
        {
            string projectPath = AppDomain.CurrentDomain.BaseDirectory.Split(new String[] { @"bin\" }, StringSplitOptions.None)[0];
            IConfigurationRoot configuration = new ConfigurationBuilder().SetBasePath(projectPath).AddJsonFile("appsettings.json").Build();
            string? ii = configuration.GetConnectionString(ConnStr1);
            SqlConnectionStringBuilder Builder1 = new SqlConnectionStringBuilder(ii);
            ii = Builder1.ConnectionString;
            return ii;
        }
  
        public Hashtable ErrorObject
        {
            get
            {
                return this.m_Erroobj;
            }
        }
        private void SetError(Exception ex)
        {
            this.m_Erroobj["Src"] = ex.Source;
            this.m_Erroobj["Msg"] = ex.Message;
            this.m_Erroobj["Location"] = ex.StackTrace;
        }
        public async Task<DataSet> GetDataSetAsync(SqlCommand Cmd)
        {
            DataSet ds1 = new DataSet();
            try
            {
                SqlDataAdapter adp = new SqlDataAdapter();
                adp.SelectCommand = Cmd;
                Cmd.Connection = this.m_Conn;
                Cmd.CommandTimeout = 0;// 120;
                adp.Fill(ds1);
            }
            catch (Exception ex)
            {
                this.SetError(ex);
                ds1.Tables.Add(ApiUtility.GetErrorTable(this.ErrorObject["Location"].ToString(), this.ErrorObject["Src"].ToString(), this.ErrorObject["Msg"].ToString()));
            }
            return await Task.FromResult(ds1);
        }

       
    }
}
