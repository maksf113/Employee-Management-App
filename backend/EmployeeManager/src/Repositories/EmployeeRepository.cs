using EmployeeManager.src.Data;
using EmployeeManager.src.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManager.src.Repositories
{
    public class EmployeeRepository : IRepository<Employee>
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int Id) // ? marks null-able
        {
            return await _context.Employees.FindAsync(Id);
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id); // could be null-ref
            if(employee == null)
            {
                throw new KeyNotFoundException($"Emplyee with Id {id} not found");
            }
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        } 

    }
}
