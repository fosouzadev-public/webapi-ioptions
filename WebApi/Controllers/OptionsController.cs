using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApi.Settings;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class OptionsController : ControllerBase
{
    private readonly RootValues _rootValues;
    private readonly IReadOnlyList<RootObject>  _rootObjectArray;
    
    public OptionsController(
        IOptions<RootValues> rootValues,
        IOptions<List<RootObject>> rootObjectArray)
    {
        _rootValues = rootValues.Value;
        _rootObjectArray = rootObjectArray.Value.AsReadOnly();
    }

    [HttpGet("root-values")]
    public IActionResult GetRootValues()
    {
        return Ok(_rootValues);
    }

    [HttpGet("root-object-array")]
    public IActionResult GetObjectArray()
    {
        return Ok(_rootObjectArray);
    }
}