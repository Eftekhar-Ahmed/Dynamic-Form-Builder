using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DianamicFormBuilder.Models
{
    public static class ProcessClass
    {
        public static async Task<string> GetAppJsonData(ApiAcessClass.ApiAcessClassparam pap1)
        {
            try
            {
                if (AppBasicInfo.qiaApiClient.BaseAddress == null)
                {
                    AppBasicInfo.ConnectApi();
                }

                if (AppBasicInfo.ApiToken == null)
                {
                    await AppBasicInfo.GetApiToken();
                }
                else if (AppBasicInfo.ApiToken.expirytime <= DateTime.UtcNow)
                {
                    await AppBasicInfo.GetApiToken();
                }

                pap1.DbName = "DynamicForm_Sys03";
                pap1.UserID = AppBasicInfo.usrid1a;
                pap1.UserPwd = AppBasicInfo.usrpass1a;

                string JsonDs1 = "";
                string sJSONResponse = JsonConvert.SerializeObject(pap1, Formatting.Indented);
                var plainTextBytes = Encoding.UTF8.GetBytes(sJSONResponse);
                var data1 = Convert.ToBase64String(plainTextBytes);
                AppBasicInfo.qiaApiClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", AppBasicInfo.ApiToken.tokenstr);

                // Call API
                var result = await AppBasicInfo.qiaApiClient.PostAsJsonAsync("dbAsyncRequest", data1);

                if (result.IsSuccessStatusCode)
                {
                    JsonDs1 = await result.Content.ReadAsStringAsync();
                    JsonDs1 = JsonDs1.TrimStart('"').TrimEnd('"');
                    JsonDs1 = StrDecompress(JsonDs1);
                }


                if (string.IsNullOrWhiteSpace(JsonDs1))
                {
                    return null;
                }

                
                if (JsonDs1.Contains("errornumber") &&
                    JsonDs1.Contains("errorseverity") &&
                    JsonDs1.Contains("errorprocedure") &&
                    JsonDs1.Contains("errormessage"))
                {
                    return null;
                }

                return JsonDs1;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // -------- Helpers --------

        public static string StrDecompress(string s)
        {
            var bytes = Convert.FromBase64String(s);
            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(msi, CompressionMode.Decompress))
                {
                    gs.CopyTo(mso);
                }
                return Encoding.Unicode.GetString(mso.ToArray());
            }
        }

        public static List<T> JsonStringToList<T>(this string JsonDs1, string partName1)
        {
            dynamic obj = JsonConvert.DeserializeObject(JsonDs1);
            List<T> lstCopy = JsonConvert.DeserializeObject<List<T>>(JsonConvert.SerializeObject(obj[partName1]));
            return lstCopy;
        }
    }
}
