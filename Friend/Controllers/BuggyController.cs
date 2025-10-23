using System;
using Microsoft.AspNetCore.Mvc;

namespace Friend.Controllers;

public class BuggyController : BaseApiController
{
    [HttpGet("auth")] // http://localhost:5170/api/buggy/auth
    public IActionResult GetPerson()
    {
        return Unauthorized();
    }

    [HttpGet("not-found")]
    public IActionResult GetNotFound()
    {
        return NotFound();
    }

    [HttpGet("server-error")]
    public IActionResult GetServerError()
    {
        throw new Exception("This is a server error");
    }

    [HttpGet("bad-request")]
    public IActionResult GetBadRequest()
    {
        return BadRequest("This is a bad request");
    }
}
