using Chattrix.Domain.Abstractions;
using Chattrix.Domain.Entities;
using Chattrix.Domain.Models.ResponseModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chattrix.Controllers
{
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Produces("application/json")]
    [Route("api/[controller]/[action]")]
    public class CylinderInventoryController : ControllerBase
    {
        private readonly ICylinderInventoryRepository _repository;

        public CylinderInventoryController(ICylinderInventoryRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<ResponseModel<IEnumerable<CylinderInventory>>> GetAll()
        {
            var inventories = _repository.GetAll();
            return Ok(new ResponseModel<IEnumerable<CylinderInventory>> { Success = true, Data = inventories });
        }

        [HttpGet("{id}")]
        public ActionResult<ResponseModel<CylinderInventory>> GetById(int id)
        {
            var inventory = _repository.GetById(id);
            if (inventory == null)
            {
                return NotFound(new ResponseModel<CylinderInventory> { Success = false, Message = "Inventory not found." });
            }
            return Ok(new ResponseModel<CylinderInventory> { Success = true, Data = inventory });
        }

        [HttpPost]
        public ActionResult<ResponseModel<CylinderInventory>> Create(CylinderInventory inventory)
        {
            _repository.Add(inventory);
            return Ok(new ResponseModel<CylinderInventory> { Success = true, Data = inventory });
        }

        [HttpPut("{id}")]
        public ActionResult<ResponseModel<CylinderInventory>> Update(int id, CylinderInventory inventory)
        {
            if (id != inventory.InventoryId)
            {
                return BadRequest(new ResponseModel<CylinderInventory> { Success = false, Message = "ID mismatch." });
            }
            _repository.Update(inventory);
            return Ok(new ResponseModel<CylinderInventory> { Success = true, Data = inventory });
        }

        [HttpDelete("{id}")]
        public ActionResult<ResponseModel<bool>> Delete(int id)
        {
            _repository.Delete(id);
            return Ok(new ResponseModel<bool> { Success = true, Data = true });
        }
    }
}
