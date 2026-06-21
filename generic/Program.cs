//Generic(BaseEntity - den miras alan entity - ler ucun) sekilde DataList classi yaradib, onun ucun Add, GetById, Delete, GetAll methodlari yazirsiz


using generic;
using System.Runtime.ConstrainedExecution;

//DataList<Book> books = new DataList<Book>();
//while (true)
//{
//    Console.WriteLine("1-Add, 2-GetById, 3-Delete, 4-GetAll");
//    Console.WriteLine("Input choice:");
//    string choice = Console.ReadLine();
//    switch (choice)
//    {
//        case "1":
//            Console.WriteLine("Input id:");
//            int id= int.Parse(Console.ReadLine());
//            Console.WriteLine("Input name:");
//            string name = Console.ReadLine();
//            Console.WriteLine("Input pages:");
//            int pages = int.Parse(Console.ReadLine());
//            books.Add( new Book
//            {
//                Id=id,
//                Name=name,
//                Pages=pages
//            });
//            break;
//        case "2":
//            Console.WriteLine("Input id:");
//            int id2 = int.Parse(Console.ReadLine());
//            var data = books.GetById(id2);
//            Console.WriteLine($"Id: {data.Id} Name: {data.Name} Pages: {data.Pages}");
//            break;
//        case "3":
//            Console.WriteLine("Input id to delete item:");
//            int id3=int.Parse(Console.ReadLine());
//            books.Delete(id3);
//            break;
//          case "4":
//            foreach (var item in books.GetAll())
//            {
//                Console.WriteLine($"Id: {item.Id} Name: {item.Name} Pages: {item.Pages}");
//            }
//            break;

//    }
//}

DataList<Car> cars = new();

while (true)
{
    Console.WriteLine("1-Add, 2-GetById, 3-Delete, 4-GetAll");
    Console.WriteLine("Input choice:");
    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            Console.WriteLine("Input id:");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Input name:");
            string name = Console.ReadLine();
            Console.WriteLine("Input speed:");
            int speed = int.Parse(Console.ReadLine());
            cars.Add(new Car
            {
                Id = id,
                Name = name,
                Speed = speed
            });
            break;
        case "2":
            Console.WriteLine("Input id:");
            int id2 = int.Parse(Console.ReadLine());
            var data = cars.GetById(id2);
            Console.WriteLine($"Id: {data.Id} Name: {data.Name} Pages: {data.Speed}");
            break;
        case "3":
            Console.WriteLine("Input id to delete item:");
            int id3 = int.Parse(Console.ReadLine());
            cars.Delete(id3);
            break;
        case "4":
            foreach (var item in cars.GetAll())
            {
                Console.WriteLine($"Id: {item.Id} Name: {item.Name} Pages: {item.Speed}");
            }
            break;

    }
}


