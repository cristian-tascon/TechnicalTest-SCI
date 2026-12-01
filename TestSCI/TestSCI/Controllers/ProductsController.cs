using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestSCI.Dtos;
using TestSCI.Models;
using TestSCI.Repositories;

namespace TestSCI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public sealed class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        /// <summary>Lista todos los productos.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<Product>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var products = await _repository.GetAllAsync(ct);
            return Ok(products);
        }

        /// <summary>Obtiene un producto por Id.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var product = await _repository.GetByIdAsync(id, ct);
            return product is null ? NotFound() : Ok(product);
        }

        /// <summary>Crea un producto.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(Product), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(ProductRequest request, CancellationToken ct)
        {
            var product = new Product
            {
                Name = request.Name,
                Description = request.Description,
                Price = request.Price
            };

            var newId = await _repository.CreateAsync(product, ct);
            var created = await _repository.GetByIdAsync(newId, ct);

            return CreatedAtAction(nameof(GetById), new { id = newId }, created);
        }

        /// <summary>Actualiza un producto existente.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, ProductRequest request, CancellationToken ct)
        {
            var product = new Product
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price
            };

            var updated = await _repository.UpdateAsync(product, ct);
            return updated ? NoContent() : NotFound();
        }

        /// <summary>Elimina un producto.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var deleted = await _repository.DeleteAsync(id, ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}
