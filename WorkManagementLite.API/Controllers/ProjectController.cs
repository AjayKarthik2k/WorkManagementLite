using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkManagementLite.Application.Handlers;
using WorkManagementLite.Application.Projects.DTO;

namespace WorkManagementLite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly ProjectHandler _projectHandler;
        public ProjectController(ProjectHandler projectHandler)
        {
            this._projectHandler = projectHandler;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectResponse>> GetProjectById(long id)
        {
            var project = await _projectHandler.GetProjectByIdAsync(id);
            return Ok(project);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectResponse>>> GetAllProjects()
        {
            var projects = await _projectHandler.GetAllProjectsAsync();
            return Ok(projects);

        }

        [HttpPost]
        public async Task<ActionResult<ProjectResponse>> CreateProject([FromBody] CreateProjectRequest request)
        {
            var result = await _projectHandler.CreateProjectAsync(request);
            return CreatedAtAction(nameof(GetProjectById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProjectResponse>> UpdateProject(long id, [FromBody] UpdateProjectRequest request)
        {
            var result = await _projectHandler.UpdateProjectAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(long id)
        {
            await _projectHandler.DeleteProjectAsync(id);
            return NoContent();

        }

        [HttpPost("{id}/archive")]
        public async Task<ActionResult<ProjectResponse>> ArchiveProject(long id)
        {
            var result = await _projectHandler.ArchiveProjectAsync(id);
            return Ok(result);
        }

        [HttpPost("{id}/unarchive")]
        public async Task<ActionResult<ProjectResponse>> UnarchiveProject(long id)
        {

            var result = await _projectHandler.UnarchiveProjectAsync(id);
            return Ok(result);

        }
    }
}
