using System.Data;
using System.Xml;
using Newtonsoft.Json;

namespace DianamicFormBuilder.Models
{
    public class ApiRequestClass
    {     
        public ApiAcessClass.ApiAcessClassparam setparamFormrmberInfoInsert(FormDetails.FormData formData)
        {
       
            DataSet ds1 = new DataSet("FormDS");
            DataTable tblFields = new DataTable("Fields");
            tblFields.Columns.Add("Label", typeof(string));
            tblFields.Columns.Add("Required", typeof(bool));
            tblFields.Columns.Add("Option", typeof(string));


            foreach (var field in formData.Fields)
            {
                DataRow dr = tblFields.NewRow();
                dr["Label"] = field.Label;
                dr["Required"] = field.Required;
                dr["Option"] = field.Option;
                tblFields.Rows.Add(dr);
            }

            ds1.Tables.Add(tblFields);
            ApiAcessClass.ApiAcessClassparam pap1 = new ApiAcessClass.ApiAcessClassparam
            {
                ProcName = "dbo.SYS_SP_LIS_ENTRY_CODEBOOK_01",                
                ProcID = "SaveForm",              
                parmJson1 = JsonConvert.SerializeObject(ds1, Newtonsoft.Json.Formatting.Indented),
                ds1nam = ds1.DataSetName,
                parm01 = formData.FormTitle     
                                                   
            };

            return pap1;
        }

        //Api Request Parameter For Retrive all Form
        public ApiAcessClass.ApiAcessClassparam setparamforRetriveAllForm()
        {
         
            ApiAcessClass.ApiAcessClassparam pap1 = new ApiAcessClass.ApiAcessClassparam
            {
                ProcName = "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01",                
                ProcID = "GetSaveForm",             
                                                                  
            };
            return pap1;
        }

        //Api Request Parameter For Retrive individual Form
        public ApiAcessClass.ApiAcessClassparam setparamForIndividualForm(string id)
        {


            ApiAcessClass.ApiAcessClassparam pap1 = new ApiAcessClass.ApiAcessClassparam
            {
                ProcName = "dbo.SYS_SP_LIS_REPORT_CODEBOOK_01",
                ProcID = "GetindividualSaveForm",
                parm01=id

            };

            return pap1;
        }

    }
}
