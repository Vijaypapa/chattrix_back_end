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
    public class CylinderMovementsController : ControllerBase
    {
        private readonly ICylinderMovementsRepository _repository;

        public CylinderMovementsController(ICylinderMovementsRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<ResponseModel<IEnumerable<CylinderMovement>>> GetAll()
        {
            var movements = _repository.GetAll();
            return Ok(new ResponseModel<IEnumerable<CylinderMovement>> { Success = true, Data = movements });
        }

        [HttpGet("{id}")]
        public ActionResult<ResponseModel<CylinderMovement>> GetById(int id)
        {
            var movement = _repository.GetById(id);
            if (movement == null)
            {
                return NotFound(new ResponseModel<CylinderMovement> { Success = false, Message = "Movement not found." });
            }
            return Ok(new ResponseModel<CylinderMovement> { Success = true, Data = movement });
        }

        [HttpPost]
        public ActionResult<ResponseModel<CylinderMovement>> Create(CylinderMovement movement)
        {
            _repository.Add(movement);
            return Ok(new ResponseModel<CylinderMovement> { Success = true, Data = movement });
        }

        [HttpPut("{id}")]
        public ActionResult<ResponseModel<CylinderMovement>> Update(int id, CylinderMovement movement)
        {
            if (id != movement.MovementId)
            {
                return BadRequest(new ResponseModel<CylinderMovement> { Success = false, Message = "ID mismatch." });
            }
            _repository.Update(movement);
            return Ok(new ResponseModel<CylinderMovement> { Success = true, Data = movement });
        }

        [HttpDelete("{id}")]
        public ActionResult<ResponseModel<bool>> Delete(int id)
        {
            _repository.Delete(id);
            return Ok(new ResponseModel<bool> { Success = true, Data = true });
        }
    }
}
