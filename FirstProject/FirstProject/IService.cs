namespace FirstProject
{
    public interface IService<T> where T : class
    {
        string Create(T entity);
        string Delete(T entity);
        List<T> GetAll();
        T GetById(int id);
    }
}
