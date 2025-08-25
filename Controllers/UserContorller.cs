using Microsoft.AspNetCore.Mvc;
using IterableExample.Repositories;
using System;
using System.Collections.Generic;
using IterableProjectCs.Models;

namespace IterableExample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // POST /api/users/add
        [HttpPost("add")]
        public ActionResult AddUsers([FromBody] List<User> newUsers)
        {
            UserRepository.AddUsers(newUsers);
            return Ok($"{newUsers.Count} kullanıcı eklendi.");
        }

        // GET /api/users/list
        [HttpGet("list")]
        public IEnumerable<User> ListUsers()
        {
            // Tüm kullanıcıları JSON olarak döndür (IEnumerable ile)
            return UserRepository.GetAllUsers();
        }

        // GET /api/users/print
        [HttpGet("print")]
        public ActionResult PrintUsers()
        {
            // Tüm kullanıcıları sunucu konsoluna yazdır
            foreach (var user in UserRepository.GetAllUsers())
            {
                Console.WriteLine($"Kullanıcı: {user.Name}");
            }
            return Ok("Tüm kullanıcılar konsola yazdırıldı.");
        }
    }
}
