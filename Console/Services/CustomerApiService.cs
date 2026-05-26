using ConsoleApp.Models;
using System.Net.Http.Json;

namespace ConsoleApp.Services;

public class CustomerApiService
{
    private readonly HttpClient _client;

    public CustomerApiService(HttpClient client)
    {
        _client = client;
    }

    public async Task<CustomerModel?> GetByIdAsync(int id)
    {
        var response = await _client.GetAsync($"api/customer/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CustomerModel>();
    }

    public async Task<IEnumerable<CustomerModel>> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<IEnumerable<CustomerModel>>("api/customer") ?? [];
    }

    public async Task<CustomerModel?> CreateAsync(CustomerModel customer)
    {
        var response = await _client.PostAsJsonAsync("api/customer", customer);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CustomerModel>();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _client.DeleteAsync($"api/customer/{id}");
        response.EnsureSuccessStatusCode();
    }
}
