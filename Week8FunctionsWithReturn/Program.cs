
using System.Diagnostics;
using System.Globalization;

string[] tvShows = { "Firefly", "Office", "The Last of Us", "Friends", "Twin Peaks", "House", "Stranger Things" };
string[] food = { "sushi", "pizza", "Chinese takeaway", "burger and chips", "chicken wings", "chips", "popcorn" };
string[] drinks = { "mineral water", "Coca-Cola", "apple juice", "milk", "beer" };



//Random rnd = new Random();

//int randomIndex = rnd.Next(0, tvShows.Length);

//string randomMovie = tvShows[randomIndex];

//Console.WriteLine(randomMovie);

//randomIndex = rnd.Next(0, food.Length);
//String randomFood = food[randomIndex];
//Console.WriteLine (randomFood);

//randomIndex = rnd.Next(0, drinks.Length);
//string randomDrink = drinks[randomIndex];
//Console.WriteLine(randomDrink);

string randomMovie = PickRandomFromArray(tvShows);
string randomDrink = PickRandomFromArray(drinks);
string randomFood = PickRandomFromArray(food);

Console.WriteLine($"i recomend you to watch {randomMovie} tonight");
Console.WriteLine($"Order some {randomDrink} and {randomFood}");


PickRandomFromArray(tvShows);
PickRandomFromArray(food);
PickRandomFromArray(drinks);

static string PickRandomFromArray(string[] someArray)
{
   Random rnd = new Random();

    int randomIndex = rnd.Next(0, someArray.Length);
    string randomElement = someArray[randomIndex];
   return randomElement;
}