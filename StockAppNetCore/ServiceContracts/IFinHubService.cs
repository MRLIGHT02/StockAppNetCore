namespace StockAppNetCore.ServiceContracts
{
    public interface IFinHubService
    {
        Task<Dictionary<string, object>> GetStockPrice(string stockSymbol);
        

        
    }
}
