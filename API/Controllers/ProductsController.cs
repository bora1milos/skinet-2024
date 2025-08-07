using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductRepository productRepository) : ControllerBase
{
    private readonly IProductRepository m_productRepository = productRepository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts(string? brand, string? type, string? sort)
    {
        return Ok(await m_productRepository.GetProductsAsync(brand, type, sort));
    }

    [HttpGet("{id:int}")] // api/product/id
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await m_productRepository.GetProductsByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return product;
    }

    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        m_productRepository.AddProduct(product);
        if (await m_productRepository.SaveChangesAsync())
        {
            return CreatedAtAction("GetProduct", new {id = product.Id}, product);
        }

        return BadRequest("problem creating product");
    }

    [HttpPut("{id:int}")] // api/product/id
    public async Task<ActionResult> UpdateProduct(int id, Product product)
    {
        if (product.Id != id || !ProductExist(id))
        {
            return BadRequest("cannot update this item!");
        }

        m_productRepository.UpdateProduct(product);
        if (await m_productRepository.SaveChangesAsync())
        {
            return NoContent();
        }

        return BadRequest("problem updating product");  
    }

    [HttpDelete("{id:int}")] // api/product/id
    public async Task<ActionResult> DeleteProduct(int id)
    {
        if (!ProductExist(id))
        {
            return BadRequest("Cannot update this item!");
        }

        var product = await m_productRepository.GetProductsByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        m_productRepository.DeleteProduct(product);
        if (await m_productRepository.SaveChangesAsync())
        {
            return NoContent();
        }

        return BadRequest("problem deleting product");  
    }

     [HttpGet("brands")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
    {
        return Ok(await m_productRepository.GetBrandsAsync());
    }

    [HttpGet("types")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
    {
        return Ok(await m_productRepository.GetTypesAsync());
    }

    private bool ProductExist(int id) => m_productRepository.ProductExists(id);
}
