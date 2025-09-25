using ApiClassService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace DianamicFormBuilderApi2025
{
    public class ApiConst
    {
        public const string Issuer = "user001";
        public const string Audience = "MiniApiUser";
        public const string key = "28216481291932476666777888999-888-777";// "this is my custom Secret key for authentication";//"282164812919324767788";

        public const string AuthSchemes = "Identity.Application" + "," + JwtBearerDefaults.AuthenticationScheme;
        public async Task<JwtTokenInfo> CreateToken(JwtTokenUser model)
        {
            JwtTokenInfo tokeninf = new JwtTokenInfo();
            try
            {
                var user = "user001";
                var password = "~qia@q1w2e3r4~";


                if (user == model.UserId && password == model.Password)
                {
                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ApiConst.key));
                    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    tokeninf.createtime = DateTime.UtcNow;
                    tokeninf.expirytime = DateTime.UtcNow.AddHours(model.Expirhour);
                    var token = new JwtSecurityToken(ApiConst.Issuer, ApiConst.Audience, expires: tokeninf.expirytime, signingCredentials: creds);
                    tokeninf.tokenstr = new JwtSecurityTokenHandler().WriteToken(token);
                    tokeninf.tokenmsg = "Token created successfully";
                    tokeninf.istokenstr = true;
                }
            }
            catch (Exception ex)
            {
                tokeninf.tokenmsg = ex.Message;
            }
            return await Task.FromResult(tokeninf);
        }
    }
}
