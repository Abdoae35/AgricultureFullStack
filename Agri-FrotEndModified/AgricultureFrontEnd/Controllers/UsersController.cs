using Microsoft.AspNetCore.Mvc;
using AgricultureFrontEnd.Models.Vm.UsersVM;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UsersController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> ShowUsers()
    {
        using var client = _httpClientFactory.CreateClient();
        var response = await client.GetFromJsonAsync<List<UserReadVM>>(
            "https://localhost:7197/User/GetAll");

        return View(response);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteUser(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid user ID.");
        }

        using var client = _httpClientFactory.CreateClient();
        var url = $"https://localhost:7197/User/DeleteUser/{id}";

        var response = await client.DeleteAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            return BadRequest($"Failed to delete user with ID {id}.");
        }

        var users = await client.GetFromJsonAsync<List<UserReadVM>>("https://localhost:7197/User/GetAll");
        return PartialView("_UsersTable", users ?? new List<UserReadVM>());
    }
}