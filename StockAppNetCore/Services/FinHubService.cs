using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.JSInterop.Implementation;
using StockAppNetCore.ServiceContracts;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace StockAppNetCore.Services
{
    public class FinHubService:IFinHubService
    {
        private readonly IHttpClientFactory _HttpClientFactory;
        private readonly IConfiguration _config;

        public FinHubService(IHttpClientFactory HttpClientFactory, IConfiguration config)
        {
            _HttpClientFactory = HttpClientFactory;
            _config = config;
        }

        public async Task<Dictionary<string,object>> GetStockPrice(string stockSymbol)
        {

            //  var Api_Key = Environment.GetEnvironmentVariable("apikey");
            string Api_Key = "d26temhr01qvrais1m50d26temhr01qvrais1m5g";
            Console.WriteLine($"API Key: {Api_Key}");
            

            
            using (HttpClient httpClient = _HttpClientFactory.CreateClient())
            {
                HttpRequestMessage httpRequestMessage = new HttpRequestMessage() {RequestUri=new Uri($"https://finnhub.io/api/v1/quote?symbol={stockSymbol}&token={Api_Key}"),Method=HttpMethod.Get };


                HttpResponseMessage httpResponseMessage= await httpClient.SendAsync(httpRequestMessage);
                Stream stream=  httpResponseMessage.Content.ReadAsStream();

                StreamReader streamReader = new StreamReader(stream);

                string response=  streamReader.ReadToEnd();
                Dictionary<string,object>? responseDict =JsonSerializer.Deserialize<Dictionary<string,object>>(response);

                if(responseDict == null)
                {
                    throw new InvalidOperationException("Failed to deserialize response from FinHub API.");
                }
                if(responseDict.ContainsKey("error"))
                {
                    throw new Exception($"Error from FinHub API: {responseDict["error"]}");
                }

                return responseDict;
            }
        }



    }
}
