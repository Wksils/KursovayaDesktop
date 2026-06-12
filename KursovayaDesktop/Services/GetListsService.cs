using KursovayaDesktop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace KursovayaDesktop.Services
{
    public class GetListsService
    {
        private HttpClient client = new HttpClient();

        public GetListsService()
        {
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + RegisterUser.access_token);
        }
        public async Task<List<LabTests>> getTests()
        {
            var list = await client.GetFromJsonAsync<List<LabTests>>("http://localhost:5043/api/LabTest");
            if (list != null) return list;
            return null!;
        }
        public async Task<List<ProductionBatch>> getBatches()
        {
            var list = await client.GetFromJsonAsync<List<ProductionBatch>>("http://localhost:5043/api/ProductionBatch");
            if (list != null) return list;
            return null!;
        }
        public async Task<List<Recipe>> getRecipes()
        {
            var list = await client.GetFromJsonAsync<List<Recipe>>("http://localhost:5043/api/Recipe");
            if (list != null) return list;
            return null!;
        }
        public async Task<List<TechCard>> getCards()
        {
            var list = await client.GetFromJsonAsync<List<TechCard>>("http://localhost:5043/api/TechCard");
            if (list != null) return list;
            return null!;
        }
        public async Task<List<Product>> GetProducts()
        {
            var list = await client.GetFromJsonAsync<List<Product>>("http://localhost:5043/api/Product");
            if (list != null) return list;
            return null!;
        }
        public async Task ArchiveProduct(Product product)
        {
            try
            {
                var response = await client.PatchAsync("http://localhost:5043/api/Product/" + product.ProductId, null);

                if (!response.IsSuccessStatusCode)
                    MessageBox.Show("Ошибка архивации: " + response.StatusCode);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
