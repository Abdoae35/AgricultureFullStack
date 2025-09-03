using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace AgricultureFrontEnd.Controllers;

[Authorize(Roles = "Admin")]
public class ShowDataController : Controller
{
    private readonly HttpClient _httpClient;

    public ShowDataController(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://localhost:7197/");
    }

    // Get All Trees
    public async Task<IActionResult> AllTrees()
    {
        var response = await _httpClient.GetFromJsonAsync<List<TreeReadVM>>("Tree/GetAll");
        return View(response);
    }

    // Get All Locations
    public async Task<IActionResult> AllLocations()
    {
        var response = await _httpClient.GetFromJsonAsync<List<LocationNameReadVM>>("Location/GetAll");
        return View(response);
    }

    // Delete Tree
    [HttpDelete]
    public async Task<IActionResult> DeleteTree(int id)
    {
        var response = await _httpClient.DeleteAsync($"Tree/Delete/{id}");

        if (response.IsSuccessStatusCode)
        {
            return Json(new { success = true, message = "Tree deleted successfully." });
        }
        return Json(new { success = false, message = "Failed to delete tree." });
    }

    // Delete Location
    [HttpDelete]
    public async Task<IActionResult> DeleteLocation(int id)
    {
        var response = await _httpClient.DeleteAsync($"Location/Delete/{id}");

        if (response.IsSuccessStatusCode)
        {
            return Json(new { success = true, message = "Location deleted successfully." });
        }
        return Json(new { success = false, message = "Failed to delete location." });
    }
}