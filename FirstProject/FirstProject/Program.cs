using FirstProject;

int SetMenu()
{
    Console.WriteLine("Secim edin:\n1-Creat\n2-Delete\n3-GetAll\n4-GetSingle\n0-Quit");
    var result = int.TryParse(Console.ReadLine(), out int option);
    if (!result) Console.WriteLine("Invalid input, try again!");
    return option;
}
int id = 0;

bool isExited = false;

IService<Category> _service = new CategoryService();
while (!isExited)
{
    var option = SetMenu();
    Console.WriteLine("\n");
    switch (option)
    {
        case 1:
            Console.Write("Enter category name:");
            var name = Console.ReadLine();
            var category = new Category()
            {
                Id = id + 1,
                Name = name
            };
            id++;

            var message = _service.Create(category);
            Console.WriteLine(message);
            break;
        case 2:
            Console.Write("Enter category id for delete:");
            int.TryParse(Console.ReadLine(), out int idForDelete);
            var categoryForDelete = _service.GetById(idForDelete);
            _service.Delete(categoryForDelete);
            break;
        case 3:
            var query = _service.GetAll();
            foreach (var item in query)
            {
                Console.WriteLine($"{item.Id} - {item.Name}");
            }
            break;
        case 4:
            Console.Write("Enter category id:");
            int.TryParse(Console.ReadLine(), out int categoryId);
            var singleCategory = _service.GetById(categoryId);
            Console.WriteLine($"{singleCategory.Id} - {singleCategory.Name}");
            break;
        case 0:
            isExited = true; break;
        default:
            Console.WriteLine("Invalid input. Try Again"); break;
    }
}