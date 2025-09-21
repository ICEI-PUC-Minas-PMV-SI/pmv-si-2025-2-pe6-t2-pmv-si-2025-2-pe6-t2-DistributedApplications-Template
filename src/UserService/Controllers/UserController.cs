using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SqlKata.Execution;
using UserService.Models;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/user")]
    [Authorize]
    public class UserController(QueryFactory db) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = db
                .Query("Users")
                .Get<User>();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = db
                .Query("Users")
                .Where("Id", id)
                .FirstOrDefault<User>();

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [HttpGet("username/{username}")]
        [AllowAnonymous]
        public IActionResult GetByUsername(
            string username)
        {
            var user = db
                .Query("Users")
                .Where("Username", username)
                .FirstOrDefault<User>();

            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [HttpPost]
        public IActionResult Create(
            [FromBody] User user)
        {
            var id = db
                .Query("Users")
                .InsertGetId<int>(
                    new
                    {
                        user.Name,
                        user.Username
                    });

            user.Id = id;

            return CreatedAtAction(
                nameof(this.GetById),
                new { id = user.Id },
                user);
        }

        [HttpPut("{id}")]
        public IActionResult Update(
            int id,
            [FromBody] User user)
        {
            var exists = db
                .Query("Users")
                .Where("Id", id)
                .FirstOrDefault();

            if (exists == null)
            {
                return NotFound();
            }

            db
                .Query("Users")
                .Where("Id", id)
                .Update(
                    new
                    {
                        user.Name,
                        user.Username
                    });

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var exists = db
                .Query("Users")
                .Where("Id", id)
                .FirstOrDefault();

            if (exists == null)
            {
                return NotFound();
            }

            db
                .Query("Users")
                .Where("Id", id)
                .Delete();

            return NoContent();
        }
    }
}
