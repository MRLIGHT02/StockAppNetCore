using Microsoft.JSInterop.Implementation;
using StockAppNetCore.ServiceContracts;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace StockAppNetCore.Services
{
    public class FinHubService:IFinHubService
    {
        private readonly IHttpClientFactory _HttpClientFactory;

        public FinHubService(IHttpClientFactory HttpClientFactory)
        {
            _HttpClientFactory = HttpClientFactory;
        }

        public async Task<Dictionary<string,object>> GetStockPrice()
        {

            string Api_Key = "d26temhr01qvrais1m50d26temhr01qvrais1m5g";
            using (HttpClient httpClient = _HttpClientFactory.CreateClient())
            {
                HttpRequestMessage httpRequestMessage = new HttpRequestMessage() {RequestUri=new Uri($"https://finnhub.io/api/v1/quote?symbol=AAPL&token={Api_Key}"),Method=HttpMethod.Get };


                HttpResponseMessage httpResponseMessage= await httpClient.SendAsync(httpRequestMessage);
                Stream stream=  httpResponseMessage.Content.ReadAsStream();

                StreamReader streamReader = new StreamReader(stream);

                string response=  streamReader.ReadToEnd();
                Dictionary<string,object>? responseDict =JsonSerializer.Deserialize<Dictionary<string,object>>(response);
                return responseDict;
            }
        }



    }
}
