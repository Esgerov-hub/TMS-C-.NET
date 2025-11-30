using System.Threading.Tasks;
using Application.DTOs.Role;
using Application.Interfaces.IServices;
using k8s.Models;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllAsync();
            if (roles == null)
            {
                return NotFound();
            }
            return Ok(roles);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoleCreateDto dto)
        {
            var id = await _roleService.AddAsync(dto);
            return Ok(new { id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _roleService.GetByIdAsync(id));
        }

        [HttpPut]
        public async Task<IActionResult> Edit([FromBody] RoleUpdateDto dto)
        {
            var role = await _roleService.EditAsync(dto);
            return Ok(role);
        }

    }
}
