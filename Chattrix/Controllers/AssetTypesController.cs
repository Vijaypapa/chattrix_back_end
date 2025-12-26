using Chattrix.Domain.Abstractions;
using Chattrix.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chattrix.Controllers
{
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Produces("application/json")]
    [Route("api/[controller]/[action]")]
    public class AssetTypesController : ControllerBase
    {
        private readonly IAssetTypeRepository _repo;

        public AssetTypesController(IAssetTypeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _repo.GetAll();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var result = _repo.GetById(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public IActionResult Create([FromBody] AssetType model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("Name is required");

            var result = _repo.Add(model);
            return CreatedAtAction(nameof(Get), new { id = result.AssetTypeId }, result);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] AssetType model)
        {
            if (id != model.AssetTypeId)
                return BadRequest();

            var result = _repo.Update(model);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _repo.Delete(id);
            return success ? NoContent() : NotFound();
        }
    }
}
