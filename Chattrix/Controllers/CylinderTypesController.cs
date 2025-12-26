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
    public class CylinderTypesController : ControllerBase
    {
        private readonly ICylinderTypesRepository _repository;

        public CylinderTypesController(ICylinderTypesRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<ResponseModel<IEnumerable<CylinderType>>> GetAll()
        {
            var types = _repository.GetAll();
            return Ok(new ResponseModel<IEnumerable<CylinderType>> { Success = true, Data = types });
        }

        [HttpGet("{id}")]
        public ActionResult<ResponseModel<CylinderType>> GetById(int id)
        {
            var type = _repository.GetById(id);
            if (type == null)
            {
                return NotFound(new ResponseModel<CylinderType> { Success = false, Message = "CylinderType not found." });
            }
            return Ok(new ResponseModel<CylinderType> { Success = true, Data = type });
        }

        [HttpPost]
        public ActionResult<ResponseModel<CylinderType>> Create(CylinderType type)
        {
            _repository.Add(type);
            return Ok(new ResponseModel<CylinderType> { Success = true, Data = type });
        }

        [HttpPut("{id}")]
        public ActionResult<ResponseModel<CylinderType>> Update(int id, CylinderType type)
        {
            if (id != type.CylinderTypeId)
            {
                return BadRequest(new ResponseModel<CylinderType> { Success = false, Message = "ID mismatch." });
            }
            _repository.Update(type);
            return Ok(new ResponseModel<CylinderType> { Success = true, Data = type });
        }

        [HttpDelete("{id}")]
        public ActionResult<ResponseModel<bool>> Delete(int id)
        {
            _repository.Delete(id);
            return Ok(new ResponseModel<bool> { Success = true, Data = true });
        }
    }
}
