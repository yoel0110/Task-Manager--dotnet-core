using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Task_Manager__dotnet_core.Entities;

namespace Task_Manager__dotnet_core.Controller;

[ApiController]
[Route("task/")]
public class TaskController(TaskServices _task): ControllerBase
{
    [HttpGet("/properties")]
    public async Task<IActionResult> GetProperties()
    {
        var variables = Environment.GetEnvironmentVariables();

        var result = variables
            .Cast<System.Collections.DictionaryEntry>()
            .ToDictionary(
                entry => entry.Key?.ToString() ?? "",
                entry => entry.Value?.ToString() ?? ""
            );
        return Ok(result);
    }
    
    [HttpGet("list")]
    public async Task<ActionResult<IEnumerable<TaskU>>> GetAll()
    {
        return Ok(_task._taskUs);
    }

    [HttpPost("create")]
    public ActionResult CreateOne([FromBody] TaskDto dto)
    {
        var task = TaskU.Create(dto.Title, dto.Point);
        _task._taskUs.Add(task);
        return Ok(new {Status="Created", Task=task});
    } 
}