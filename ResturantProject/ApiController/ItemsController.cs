using Microsoft.AspNetCore.Mvc;
using ResturantProject.Bl;
using ResturantProject.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ResturantProject.ApiController
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        IMenus menus;
        public ItemsController(IMenus _menus)
        {
              this.menus = _menus;
        }

        // GET: api/<ItemsController>
        [HttpGet]
        public IEnumerable<MenuList> Get()
        {
            return menus.GetData();
        }

        // GET api/<ItemsController>/5
        [HttpGet("{id}")]
        public MenuList Get(int id)
        {
            return menus.GetById(id);
        }

        [HttpGet("GetItems/{items}")]
        public List<VwItems> GetItems(int items)
        {
            return menus.GetAllItemsData(items);
        }

        // POST api/<ItemsController>
        [HttpPost]
        public void Post([FromBody] MenuList value)
        {
             menus.Save(value);
        }



        [HttpPost]
        [Route("Delete")]
        public void Delete([FromBody] int id)
        {
            menus.Delete(id);
        }


    }
}
