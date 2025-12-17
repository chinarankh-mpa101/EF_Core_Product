using ConsoleApp1.Context;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Hello, World!");
			// ORM nedir? -- Object Relational Mapping Sql querysi yazmadan database ile elaqemizi qurmagimiza komek edir
			// Entity Framework nedir? -- Microsoftun ORM aletidir
			// Dapper -- ADO.NET-in ustunde qurulmus yüngül ORM aletidir
			//var products=context.Products.Include(x=>x.Category).ToList();
			//foreach(var product in products)
			//{
			//             Console.WriteLine(product);
			//         }

			using AppDbContext context = new AppDbContext();
		start:
			Console.WriteLine("1.Product yarat");
			Console.WriteLine("2.Product sil");
			Console.WriteLine("3.Product Update et");
			Console.WriteLine("4.Productlari goster");
			string input = Console.ReadLine();
			Console.Clear();
			switch (input)
			{
				case "4":
					PrintAllProducts(context);
					//foreach(var product in products)
					//{
					//	Console.WriteLine(product);
					//}
					break;
				case "1":
					string name = getNameFromConsole();
					string description = getDescriptionFromConsole();

					decimal price = getPriceFromConsole();
					int categoryId = getCategoryIdFromConsole(context);
					Product product = new Product()
					{
						Name = name,
						Description = description,
						Price = price,
						CategoryId = categoryId

					};
					context.Products.Add(product);
					var result = context.SaveChanges();
					if (result > 0)
					{
						Console.WriteLine("Product ugurla elave olundu");
					}
					context.SaveChanges();
					break;
				case "2":
					PrintAllProducts(context);
					Console.WriteLine("Silmek istediyiniz id-ni secin");
					int id = GetIdFromConsole();
					Product? deletedProduct = context.Products.FirstOrDefault(x => x.Id == id);
					if (deletedProduct is null)
					{
						Console.WriteLine("Bele product yoxdur");
						break;
					}
					context.Products.Remove(deletedProduct);
					context.SaveChanges();
					Console.WriteLine("Product ugurla silindi");
					break;
				case "3":
					PrintAllProducts(context);
                    Console.WriteLine("Update etmek istediyiniz idni daxil edin");
                    var updatedId = GetIdFromConsole();
					var existProduct=context.Products.AsNoTracking().FirstOrDefault(x=>x.Id==updatedId);
					if(existProduct==null)
					{
						Console.WriteLine("Bele product yoxdur");
						break;
					}
					string newName=getNameFromConsole();
					string newDescription=getDescriptionFromConsole();
					decimal newPrice=getPriceFromConsole();
					int newCategoryId=getCategoryIdFromConsole(context);
					existProduct.Name=newName;
					existProduct.Description=newDescription;
					existProduct.Price=newPrice;
					existProduct.CategoryId=newCategoryId;
                    context.Products.Update(existProduct);
                    Console.WriteLine("Product ugurla update olundu");
                    context.SaveChanges();
					break;
				default:
					break;
					

			}
            Console.WriteLine();
            goto start;
		}

		private static int getCategoryIdFromConsole(AppDbContext context)
		{
			var categories = context.Categories.ToList();
			categories.ForEach(c => Console.WriteLine(c));
		categoryIdInput:
			Console.WriteLine("Istediyiniz category idni daxil edin:");
			string categoryIdInput = Console.ReadLine();
			var isParsedCategoryId = int.TryParse(categoryIdInput, out int categoryId);
			if (!isParsedCategoryId)
			{
				Console.WriteLine("Duzgun deyer daxil edin");
				goto categoryIdInput;
			}
			bool isExistCategory = context.Categories.Any(x => x.Id == categoryId);
			if (!isExistCategory)
			{
				Console.WriteLine("Bele category yoxdur.Duzgun deyer daxil edin");
				goto categoryIdInput;
			}

			return categoryId;
		}

		private static decimal getPriceFromConsole()
		{
		priceInput:
			Console.WriteLine("Zehmet olmasa price daxil edin:");
			string priceInput = Console.ReadLine();
			var isParsedPrice = decimal.TryParse(priceInput, out decimal price);
			if (!isParsedPrice || price < 0)
			{
				Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin: ");
				goto priceInput;
			}

			return price;
		}

		private static string getDescriptionFromConsole()
		{
			Console.WriteLine("Zehmet olmasa description daxil edin: ");
			string description = Console.ReadLine();
			return description;
		}

		private static string getNameFromConsole()
		{
		inputName:
			Console.Write("Zehmet olmasa product adini daxil edin: ");
			string name = Console.ReadLine();
			if (name == null || name.Length < 3)
			{
				Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin: ");
				goto inputName;
			}

			return name;
		}

		private static int GetIdFromConsole()
		{
		idInput:
			string idInput = Console.ReadLine();
			bool isParsedId = int.TryParse(idInput, out int id);
			if (!isParsedId)
			{
				Console.WriteLine("Zehmet olmasa duzgun deyer daxil edin:");
				goto idInput;
			}

			return id;
		}

		private static void PrintAllProducts(AppDbContext context)
		{
			var products = context.Products.Include(x => x.Category).ToList();
			products.ForEach(product => Console.WriteLine(product));
		}
	}
}
