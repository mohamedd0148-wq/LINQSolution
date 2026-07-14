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

			// Assignment02 	
 		Console.WriteLine("");
        Console.WriteLine("Assignment02");
         Console.WriteLine("");	

			#region Question 01

Console.WriteLine("");
Console.WriteLine("Q_01");
Console.WriteLine("");

var q2Result01 = ProductList
    .OrderByDescending(p => p.UnitPrice)
    .Take(3);

foreach (var product in q2Result01)
{
    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
}

#endregion


#region Question 02

Console.WriteLine("");
Console.WriteLine("Q_02");
Console.WriteLine("");

int pageNumber = 2;
int pageSize = 5;

var q2Result02 = ProductList
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);

foreach (var product in q2Result02)
{
    Console.WriteLine(product.ProductName);
}

#endregion


#region Question 03

Console.WriteLine("");
Console.WriteLine("Q_03");
Console.WriteLine("");

var q2Result03 = ProductList
    .OrderBy(p => p.UnitPrice)
    .TakeWhile(p => p.UnitPrice < 25);

foreach (var product in q2Result03)
{
    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
}

#endregion


#region Question 04

Console.WriteLine("");
Console.WriteLine("Q_04");
Console.WriteLine("");

var q2Result04 = ProductList
    .Where(p => p.Category == "Seafood")
    .All(p => p.UnitsInStock > 0);

Console.WriteLine(q2Result04);

#endregion


#region Question 05

Console.WriteLine("");
Console.WriteLine("Q_05");
Console.WriteLine("");

int[] ids = { 3, 9, 13, 18 };

var q2Result05 = ids.Contains(9);

Console.WriteLine(q2Result05);

#endregion


#region Question 06

Console.WriteLine("");
Console.WriteLine("Q_06");
Console.WriteLine("");

var q2Result06 = ProductList
    .GroupBy(p => p.Category);

foreach (var group in q2Result06)
{
    Console.WriteLine($"{group.Key} - {group.Count()} products");
}

#endregion


#region Question 07

Console.WriteLine("");
Console.WriteLine("Q_07");
Console.WriteLine("");

var q2Result07 = ProductList
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        ProductNames = g.Select(p => p.ProductName)
    });

foreach (var group in q2Result07)
{
    Console.WriteLine(group.Category);

    foreach (var name in group.ProductNames)
    {
        Console.WriteLine(name);
    }
}

#endregion


#region Question 08

Console.WriteLine("");
Console.WriteLine("Q_08");
Console.WriteLine("");

var q2Result08 = ProductList
    .GroupBy(p => p.Category)
    .Where(g => g.Count() > 3);

foreach (var group in q2Result08)
{
    Console.WriteLine($"{group.Key} - {group.Count()} products");
}

#endregion


#region Question 09

Console.WriteLine("");
Console.WriteLine("Q_09");
Console.WriteLine("");

var q2Result09 =
    from customer in CustomerList
    group customer by customer.Country
    into countryGroup
    select new
    {
        Country = countryGroup.Key,
        Count = countryGroup.Count(),
        TotalOrderValue = countryGroup
            .SelectMany(c => c.Orders)
            .Sum(o => o.Total)
    };

foreach (var group in q2Result09)
{
    Console.WriteLine(
        $"{group.Country} - {group.Count} - {group.TotalOrderValue}"
    );
}

#endregion


#region Question 10

Console.WriteLine("");
Console.WriteLine("Q_10");
Console.WriteLine("");

var q2Result10 = ProductList
    .Sum(p => p.UnitsInStock);

Console.WriteLine(q2Result10);

#endregion


#region Question 11

Console.WriteLine("");
Console.WriteLine("Q_11");
Console.WriteLine("");

var q2CheapestPrice = ProductList
    .Min(p => p.UnitPrice);

var q2MostExpensivePrice = ProductList
    .Max(p => p.UnitPrice);

Console.WriteLine($"Cheapest Price: {q2CheapestPrice}");
Console.WriteLine($"Most Expensive Price: {q2MostExpensivePrice}");

#endregion


#region Question 12

Console.WriteLine("");
Console.WriteLine("Q_12");
Console.WriteLine("");

var q2Result12 = ProductList
    .Select(p => p.Category)
    .Distinct();

foreach (var category in q2Result12)
{
    Console.WriteLine(category);
}

#endregion


#region Question 13

Console.WriteLine("");
Console.WriteLine("Q_13");
Console.WriteLine("");

int[] q2SetA = { 1, 3, 5, 7, 9, 11, 13 };
int[] q2SetB = { 3, 6, 9, 12, 15, 13 };

var q2Result13 = q2SetA.Except(q2SetB);

foreach (var id in q2Result13)
{
    Console.WriteLine(id);
}

#endregion


#region Question 14

Console.WriteLine("");
Console.WriteLine("Q_14");
Console.WriteLine("");

string[] q2List1 = { "Germany", "France", "UK", "Spain" };
string[] q2List2 = { "france", "SPAIN", "Italy" };

var q2Result14 = q2List1.Except(
    q2List2,
    StringComparer.OrdinalIgnoreCase
);

foreach (var country in q2Result14)
{
    Console.WriteLine(country);
}

#endregion


#region Question 15

Console.WriteLine("");
Console.WriteLine("Q_15");
Console.WriteLine("");

var q2ProductDictionary = ProductList
    .ToDictionary(p => p.ProductID);

var q2Product18 = q2ProductDictionary[18];

Console.WriteLine(
    $"{q2Product18.ProductName} - {q2Product18.UnitPrice}"
);

#endregion


#region Question 16

Console.WriteLine("");
Console.WriteLine("Q_16");
Console.WriteLine("");

var q2Result16 = ProductList
    .First(p => p.UnitPrice > 50);

Console.WriteLine(
    $"{q2Result16.ProductName} - {q2Result16.UnitPrice}"
);

#endregion


#region Question 17

Console.WriteLine("");
Console.WriteLine("Q_17");
Console.WriteLine("");

var q2Result17 = ProductList
    .FirstOrDefault(p => p.UnitPrice > 500);

if (q2Result17 is null)
{
    Console.WriteLine("Product not found");
}
else
{
    Console.WriteLine(q2Result17.ProductName);
}

#endregion


#region Question 18

Console.WriteLine("");
Console.WriteLine("Q_18");
Console.WriteLine("");

var q2Result18 = Enumerable.Range(1, 10)
    .Select(n => 7 * n);

foreach (var number in q2Result18)
{
    Console.WriteLine(number);
}

#endregion


#region Question 19

Console.WriteLine("");
Console.WriteLine("Q_19");
Console.WriteLine("");

var q2Result19 = Enumerable.Range(1, 30)
    .Where(n => n % 2 == 0);

foreach (var number in q2Result19)
{
    Console.WriteLine(number);
}

#endregion


#region Question 20

Console.WriteLine("");
Console.WriteLine("Q_20");
Console.WriteLine("");

var q2Result20 = ProductList
    .Select(p => p.ProductName)
    .Take(3)
    .Concat(
        CustomerList
            .Select(c => c.CompanyName)
            .Take(3)
    );

foreach (var item in q2Result20)
{
    Console.WriteLine(item);
}

#endregion


#region Question 21

Console.WriteLine("");
Console.WriteLine("Q_21");
Console.WriteLine("");

var q2Result21 = ProductList.Zip(
    CustomerList,
    (product, customer) =>
        $"{product.ProductName} sold to {customer.CompanyName}"
);

foreach (var item in q2Result21)
{
    Console.WriteLine(item);
}

#endregion
		}
	}
}
