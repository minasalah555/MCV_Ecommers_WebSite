using PWD.Models;

namespace PWD.Repositre
{
    public interface IRepository<T>
    {
        // CRUD
        List<T> GetAll();
        T GetByID(int id );
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        void Save();

    }
}
