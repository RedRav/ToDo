using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoDatabase.Business.BdModelsEntity;
using ToDoDatabase.Business.ControllersModels;

namespace ToDoDatabase.Data
{
    public class ToDoTaskRepository : IToDoTaskRepository
    {
        private readonly ToDoDbContext _context;

        public ToDoTaskRepository(ToDoDbContext context)
        {
            _context = context;
        }

        public async Task<ToDoTask?> Create(ToDoTask entity)
        {
            await _context.ToDoTasks.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async void Delete(ToDoTask entity)
        {
            _context.ToDoTasks.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public IQueryable<ToDoTask> GetAll()
        {
            return _context.ToDoTasks.AsQueryable();
        }

        public async Task<ToDoTask?> GetByIdAsync(Guid id)
        {
            return await _context.ToDoTasks.FindAsync(id);
        }

        public async void Update(ToDoTask entity)
        {
            _context.ToDoTasks.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
