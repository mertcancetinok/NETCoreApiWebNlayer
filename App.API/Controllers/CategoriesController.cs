using App.Services.Categories;
using Microsoft.AspNetCore.Mvc;
using App.Services.Categories.Create;
using App.Services.Categories.Update;

namespace App.API.Controllers;

public class CategoriesController(ICategoryService categoryService) : CustomBaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => CreateActionResult(await categoryService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => CreateActionResult(await categoryService.GetByIdAsync(id));

    [HttpGet("{categoryId:int}/products")]
    public async Task<IActionResult> GetByIdWithProducts(int categoryId) => CreateActionResult(await categoryService.GetByIdWithProductsAsync(categoryId));

    [HttpGet("products")]
    public async Task<IActionResult> GetAllWithProducts() => CreateActionResult(await categoryService.GetAllWithProductsAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryRequest request) => CreateActionResult(await categoryService.CreateAsync(request));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCategoryRequest request) => CreateActionResult(await categoryService.UpdateAsync(id, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => CreateActionResult(await categoryService.DeleteAsync(id));

}
