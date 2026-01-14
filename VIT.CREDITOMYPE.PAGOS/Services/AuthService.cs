using VIT.CREDITOMYPE.PAGOS.WEB.Models;

namespace VIT.CREDITOMYPE.PAGOS.WEB.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string?> LoginAsync(LoginViewModel model)
        {
            //  var response = await _http.PostAsJsonAsync("/auth/login", model);

            //if (!response.IsSuccessStatusCode)
            //    return null;

            // return await response.Content.ReadAsStringAsync();
            return  "true";
        }
    }
}

