using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;

namespace ProductApi.API.Controllers;

[ApiController]
[Route("api/[controller]")] // La ruta base será: /api/products
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    // Inyectamos el servicio mediante su interfaz (Inversión de Dependencias)
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product is null)
            return NotFound(new { message = "Producto no encontrado." });

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var created = await _productService.CreateAsync(dto);
        // Devuelve HTTP 201 Created junto con la cabecera Location apuntando al nuevo recurso
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto)
    {
        var updated = await _productService.UpdateAsync(id, dto);
        if (updated is null)
            return NotFound(new { message = "Producto no encontrado." });

        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _productService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Producto no encontrado." });

        return NoContent(); // HTTP 204 No Content
    }

    // Endpoint para cargar o reemplazar la imagen de un producto (multipart/form-data)
    [HttpPost("{id:guid}/image")]
    public async Task<IActionResult> UploadImage(Guid id, IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { message = "Debes seleccionar un archivo de imagen." });

        using var stream = file.OpenReadStream();
        var updated = await _productService.UploadOrReplaceImageAsync(
            id, stream, file.FileName, file.ContentType, file.Length);

        if (updated is null)
            return NotFound(new { message = "Producto no encontrado." });

        return Ok(updated);
    }

    // Endpoint para consultar/descargar la imagen desde el contenedor privado de Azure
    [HttpGet("{id:guid}/image")]
    public async Task<IActionResult> GetImage(Guid id)
    {
        var imageResult = await _productService.GetImageAsync(id);
        if (imageResult is null)
            return NotFound(new { message = "El producto no existe o no tiene imagen asociada." });

        // Devuelve el archivo binario directamente al navegador con su tipo MIME (image/jpeg, etc.)
        return File(imageResult.Value.Content, imageResult.Value.ContentType);
    }
}
