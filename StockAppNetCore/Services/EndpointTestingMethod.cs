//using Microsoft.AspNetCore.Mvc.Formatters;
//using System.Threading.Tasks;

//namespace StockAppNetCore.Services
//{
//    public class EndpointTestingMethod

//    {
//        private readonly IHttpClientFactory httpClientFactory;

//        public EndpointTestingMethod(IHttpClientFactory httpClientFactory)
//        {
//            this.httpClientFactory = httpClientFactory;
//        }

//        public async Task TestEndpoint()
//        {
//            using (HttpClient httpClient = httpClientFactory.CreateClient())
//            {
//                HttpRequestMessage httpRequestMessage = new HttpRequestMessage() { RequestUri = new Uri(""), Method = HttpMethod.Get };

//                HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);

//                Stream stream = httpResponseMessage.Content.ReadAsStream();

//                StreamReader reader = new StreamReader(stream);
//                var response = await reader.ReadToEndAsync();
//            }
//        }
//    }
//}
