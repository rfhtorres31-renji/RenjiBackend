using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using renjibackend.Data;
using renjibackend.Interfaces;
using renjibackend.Models;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Collections.Generic;
using renjibackend.DTO;

// Created using Single-Responsibility Principle
// This focuses only on communicating on SQL Server 
namespace renjibackend.Repositories
{
    public class SQLServerAuthenticationRepository : IAuthenticationRepo
    {

        private readonly IrsdbContext _db;


        public SQLServerAuthenticationRepository(IrsdbContext db)
        {
            _db = db;
        }

        public async Task<List<Departments>> GetDepartmentAsync(CancellationToken cancellationToken)
        {
            return await _db.Departments.AsNoTracking().Select(n => new Departments
            {
               Id = n.Id,
               Name = n.Name
            }).ToListAsync();
        }

        public async Task<bool> EmailExistAsync(string email, CancellationToken cancellationToken)
        {
            return await _db.Users.AsNoTracking().AnyAsync(u=>u.Email == email, cancellationToken);
        }


        public async Task AddUserAsync(User user, CancellationToken cancellationToken)
        {
            await _db.Users.AddAsync(user, cancellationToken);
        }
        

        public async Task<User> GetUserByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await _db.Users.AsNoTracking().Where(u => u.Email == email).FirstOrDefaultAsync(cancellationToken);
        }

    }
}
