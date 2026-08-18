using Microsoft.AspNetCore.Mvc;
using WorkManagementLite.Application.Handlers;
using WorkManagementLite.Application.ProjectTasks.DTO;

namespace WorkManagementLite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectTaskController : ControllerBase
    {
        private readonly ProjectTaskHandler _projectTaskHandler;

        public ProjectTaskController(ProjectTaskHandler projectTaskHandler)
        {
            _projectTaskHandler = projectTaskHandler;
        }

        [HttpPost]
        public async Task<ActionResult<CreateProjectTaskResponse>> CreateProjectTask([FromBody] ProjectTaskCreateRequest request)
        {
            var result = await _projectTaskHandler.CreateProjectTask(request);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            else
            {
                return BadRequest(result.ErrorMessage);
            }
        }
        [HttpGet]
        public async Task<ActionResult<GetProjectTaskQueryResponse>> GetProjectTasks([FromQuery] GetProjectTasksRequest request)
        {
            var result = await _projectTaskHandler.GetProjectTasks(request);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            else
            {
                return BadRequest(result.ErrorMessage);
            }
        }
    }
}