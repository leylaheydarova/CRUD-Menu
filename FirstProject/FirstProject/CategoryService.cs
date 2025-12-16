namespace FirstProject
{
    public class CategoryService : IService<Category>
    {
        List<Category> _categories = new List<Category>();
        public string Create(Category entity)
        {
            _categories.Add(entity);
            return "Added successfully!";
        }

        public string Delete(Category entity)
        {
            _categories.Remove(entity);
            return "Removed successfully.";
        }

        public List<Category> GetAll()
        {
            return _categories.ToList();
        }

        public Category GetById(int id) //stack
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }
    }
}
