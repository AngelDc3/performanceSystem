using System.Collections.Generic;
using performanceSystem.Models;

namespace performanceSystem.Data
{
    public interface ITareaDao
    {
        IEnumerable<Tarea> GetAll();
        Tarea? GetById(int id);
        void Create(Tarea tarea);
        void Update(Tarea tarea);
        void Delete(int id);
    }
}
