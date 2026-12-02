
using Microsoft.AspNetCore.Mvc;
using BL;
using DTO;

namespace MyProjectWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowerController : ControllerBase
    {
        private readonly BorrowerBL _bl;

        public BorrowerController(BorrowerBL bl)
        {
            _bl = bl;
        }

        [HttpGet]
        public List<BorrowerDto> Get()
        {
            return _bl.GetAll();
        }

        [HttpGet("{id}")]
        public BorrowerDto? Get(int id)
        {
            return _bl.GetById(id);
        }

        [HttpPost]
        public string Post([FromBody] CreateBorrowerDto input)
        {
            return _bl.Add(input);
        }

        [HttpPut("{id}")]
        public string Put(
            int id, [FromBody] CreateBorrowerDto input)
        {
            return _bl.Update(id, input);
        }

        [HttpDelete("{id}")]
        public string Delete(int id)
        {
            return _bl.Delete(id);
        }
    }
}
