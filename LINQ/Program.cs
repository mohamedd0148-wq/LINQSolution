using static LINQ.DataSources.Source;
namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{

			// Assignment 


			Console.WriteLine("");
			Console.WriteLine("Q_01");
			Console.WriteLine("");


			#region Question 01

			// Get all products from the "Seafood" category.
			// Print each product's name and price.

			var result01 = ProductList
				.Where(p => p.Category == "Seafood");

			foreach (var product in result01)
			{
				Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_02");
			Console.WriteLine("");



			#region Question 02

			// Get a list of only the product names from ProductList.
			// Print each name.

			var result02 = ProductList
				.Select(p => p.ProductName);

			foreach (var name in result02)
			{
				Console.WriteLine(name);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_03");
			Console.WriteLine("");



			#region Question 03

			// Sort all products by UnitPrice ascending.
			// Print each product's name and price.

			var result03 = ProductList
				.OrderBy(p => p.UnitPrice);

			foreach (var product in result03)
			{
				Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
			}

			#endregion


			Console.WriteLine("");
			Console.WriteLine("Q_04");
			Console.WriteLine("");



			#region Question 04

			// Get all products where UnitPrice is between 10 and 30.

			var result04 = ProductList
				.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

			foreach (var product in result04)
			{
				Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_05");
			Console.WriteLine("");



			#region Question 05

			// Get all products that are in stock
			// and belong to the "Condiments" category.

			var result05 = ProductList
				.Where(p => p.UnitsInStock > 0 &&
							p.Category == "Condiments");

			foreach (var product in result05)
			{
				Console.WriteLine(
					$"{product.ProductName} - {product.UnitsInStock}"
				);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_06");
			Console.WriteLine("");


			#region Question 06

			// Create a new anonymous type with:
			// Name
			// Price
			// StockStatus

			var result06 = ProductList
				.Select(p => new
				{
					Name = p.ProductName,
					Price = p.UnitPrice,
					StockStatus = p.UnitsInStock > 0
						? "Available"
						: "Out of Stock"
				});

			foreach (var product in result06)
			{
				Console.WriteLine(
					$"{product.Name} - {product.Price} - {product.StockStatus}"
				);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_07");
			Console.WriteLine("");


			#region Question 07

			// Print each product's name along with
			// its 1-based position in the list.

			var result07 = ProductList
				.Select((p, i) => new
				{
					Position = i + 1,
					Name = p.ProductName
				});

			foreach (var product in result07)
			{
				Console.WriteLine(
					$"{product.Position}. {product.Name}"
				);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_08");
			Console.WriteLine("");


			#region Question 08

			// Sort ProductList by Category ascending,
			// then UnitPrice descending.

			var result08 = ProductList
				.OrderBy(p => p.Category)
				.ThenByDescending(p => p.UnitPrice);

			foreach (var product in result08)
			{
				Console.WriteLine(
					$"{product.Category} - {product.ProductName} - {product.UnitPrice}"
				);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_09");
			Console.WriteLine("");



			#region Question 09

			// Get all products from the "Beverages" category,
			// sorted by UnitsInStock descending.
			// Print name and stock.

			var result09 = ProductList
				.Where(p => p.Category == "Beverages")
				.OrderByDescending(p => p.UnitsInStock);

			foreach (var product in result09)
			{
				Console.WriteLine(
					$"{product.ProductName} - {product.UnitsInStock}"
				);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_10");
			Console.WriteLine("");



			#region Question 10

			// Using QUERY SYNTAX with a compound from clause,
			// list all orders placed in 1997 or later.
			// Show CustomerID and OrderDate.

			var result10 =
				from customer in CustomerList
				from order in customer.Orders
				where order.OrderDate.Year >= 1997
				select new
				{
					customer.CustomerID,
					order.OrderDate
				};

			foreach (var item in result10)
			{
				Console.WriteLine(
					$"{item.CustomerID} - {item.OrderDate}"
				);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_11");
			Console.WriteLine("");


			#region Question 11

			// Show position number alongside ProductName.

			var result11 = ProductList
				.Select((p, i) => new
				{
					Position = i + 1,
					ProductName = p.ProductName
				});

			foreach (var product in result11)
			{
				Console.WriteLine(
					$"{product.Position}. {product.ProductName}"
				);
			}

			#endregion

			Console.WriteLine("Q_12");

			#region Question 12

			// Sort first by word length,
			// then by a case-insensitive sort.

			string[] Arr =
			{
	"aPPLE",
	"AbAcUs",
	"bRaNcH",
	"BlUeBeRrY",
	"ClOvEr",
	"cHeRry"
};

			var result12 = Arr
				.OrderBy(word => word.Length)
				.ThenBy(
					word => word,
					StringComparer.OrdinalIgnoreCase
				);

			foreach (var word in result12)
			{
				Console.WriteLine(word);
			}

			#endregion

			Console.WriteLine("");
			Console.WriteLine("Q_13");
			Console.WriteLine("");


			#region Question 13

			// Get all digits whose second letter is 'i'
			// and reverse their original order.

			string[] digits =
			{
	"zero",
	"one",
	"two",
	"three",
	"four",
	"five",
	"six",
	"seven",
	"eight",
	"nine"
};

			var result13 = digits
				.Where(digit => digit.Length > 1 &&
								digit[1] == 'i')
				.Reverse();

			foreach (var digit in result13)
			{
				Console.WriteLine(digit);
			}

			#endregion

		}
	}
}
