using Chattrix.Domain.Abstractions;
using Chattrix.Domain.Entities;
using Chattrix.Domain.Models.ResponseModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Chattrix.Controllers
{
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Produces("application/json")]
    [Route("api/[controller]/[action]")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetRepository _assetRepository;

        public AssetsController(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var items = _assetRepository.GetAll();
            return Ok(new ResponseModel<IEnumerable<AssetsResponseModel>>(items));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _assetRepository.GetById(id);
            if (item == null)
                return NotFound(new ResponseModel<string>("Asset not found."));

            return Ok(new ResponseModel<AssetsResponseModel>(item));
        }

        [HttpPost]
        public IActionResult Add([FromBody] Asset asset)
        {
            if (asset == null)
                return BadRequest(new ResponseModel<string>("Invalid payload."));

            var result = _assetRepository.Add(asset);
            var responseModel = MapToResponseModel(result);

            return Ok(new ResponseModel<AssetsResponseModel>(responseModel, "Asset added successfully."));
        }

        [HttpPost("{id}")]
        public IActionResult Update(int id, [FromBody] Asset asset)
        {
            if (asset == null || asset.AssetId != id)
                return BadRequest(new ResponseModel<string>("Mismatched asset ID."));

            var result = _assetRepository.Update(asset);
            if (result == null)
                return NotFound(new ResponseModel<string>("Asset not found."));

            var responseModel = MapToResponseModel(result);
            return Ok(new ResponseModel<AssetsResponseModel>(responseModel, "Asset updated successfully."));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _assetRepository.Delete(id);
            if (!result)
                return NotFound(new ResponseModel<string>("Asset not found."));

            return Ok(new ResponseModel<string>("Asset deleted successfully."));
        }

        private AssetsResponseModel MapToResponseModel(Asset asset)
        {
            if (asset == null) return null!;

            return new AssetsResponseModel
            {
                AssetId = asset.AssetId,
                OrganizationId = asset.OrganizationId,
                AssetName = asset.AssetName,
                AssetTypeId = asset.AssetTypeId,
                Capacity = asset.Capacity,
                Unit = asset.Unit,
                Quantity = asset.Quantity,
                Remarks = asset.Remarks,
                IsCylinder = asset.IsCylinder,
                CreatedAt = asset.CreatedAt,
                UpdatedAt = asset.UpdatedAt,
                // Optional: Map nested entities if loaded
                //AssetType = asset.AssetType,
                //Organization = asset.Organization
            };
        }
    }
}
