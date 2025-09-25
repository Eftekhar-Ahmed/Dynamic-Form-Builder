using Newtonsoft.Json;

namespace DianamicFormBuilder.Models
{
    public static class AppBasicInfo
    {
           
        public static string usrid1a = "QIA";
        public static string usrpass1a = "QIA@321";
        public static HttpClient qiaApiClient = new HttpClient() { Timeout = TimeSpan.FromMinutes(10) };
        public static ApiAcessClass.JwtTokenInfo ApiToken;

        public static void ConnectApi()
        {
            
            AppBasicInfo.qiaApiClient.BaseAddress = new Uri("http://localhost:5232/api/");          
            AppBasicInfo.qiaApiClient.DefaultRequestHeaders.Accept.Clear();
            AppBasicInfo.qiaApiClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public static async Task<string> GetApiToken()
        {
            string msg1 = "Successful";
            try
            {
               
                var jwtoken1 = new ApiAcessClass.JwtTokenUser() { UserId = "user001", Password = "~qia@q1w2e3r4~", Expirhour = 6 };
                var result = await AppBasicInfo.qiaApiClient.PostAsJsonAsync("Jwt", jwtoken1);
                result.EnsureSuccessStatusCode();
                if (result.IsSuccessStatusCode)
                {
                    try
                    {
                        string tokenjson1 = await result.Content.ReadAsStringAsync();
                        AppBasicInfo.ApiToken = JsonConvert.DeserializeObject<ApiAcessClass.JwtTokenInfo>(tokenjson1);
                    }
                    catch (Exception exp)
                    {
                        msg1 = "ApiToken Creation Error Occurred " + exp.Message;
                    }
                }
                return await Task.FromResult(msg1);
            }
            catch (Exception exp)
            {
                msg1 = "Connection Error while creation ApiToken";
                return await Task.FromResult(msg1);
            }
        }
    }
}
