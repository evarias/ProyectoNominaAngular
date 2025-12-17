using Microsoft.AspNetCore.Mvc;

namespace PL.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Empleado : ControllerBase
    {
        private readonly BL.Empleado _empleado;

        public Empleado(BL.Empleado empleado)
        {
            _empleado = empleado;
        }

        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            ML.Result result = _empleado.GetAll();
            if (result.Correct)
            {
                return StatusCode(StatusCodes.Status200OK, result);

            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, result);
            }
        }

        [HttpPost]
        [Route("Add")]

        public IActionResult Add([FromBody] ML.Empleado empleado) { 
        
         ML.Result result = _empleado.Add(empleado);
            if (result.Correct)
            {
                return StatusCode(StatusCodes.Status200OK, result);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, result);
            }
        }

        [HttpGet]
        [Route("GetById")]
        public IActionResult Get(int IdEmpleado)
        {
            ML.Result result = _empleado.GetById(IdEmpleado);
            if (result.Correct)
            {
                return StatusCode(StatusCodes.Status200OK, result);

            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, result);
            }
        }

        [HttpPut]
        [Route("Update")]

        public IActionResult Update([FromBody] ML.Empleado empleado)
        {

            ML.Result result = _empleado.Update(empleado);
            if (result.Correct)
            {
                return StatusCode(StatusCodes.Status200OK, result);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, result);
            }
        }

        [HttpDelete]
        public IActionResult Delete(int IdEmpleado)
        {
            ML.Result result = _empleado.Delete(IdEmpleado);

            if (result.Correct)
            {
                return StatusCode(StatusCodes.Status200OK, result);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, result);
            }

        }
    }
}
