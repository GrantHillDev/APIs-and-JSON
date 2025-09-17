using Newtonsoft.Json.Linq;
using System.Runtime.InteropServices.JavaScript;//utilizing that awesome alt + enter hotkey combo, when hovering the cursor over the JObject portion of the fourth line of code descending down from the main method, VSC was able to figure out that JObject is part of a predefined class within the archive that's been coded into the NuGet package that was just added here. Without having added that NuGet package, VSC would have no idea what JObject was.
using System.Threading.Tasks;
using System.Threading;

namespace APIsAndJSON;//you don't have to reinvent the wheel; others have created APIs out there -- use them. But.... where do you find them??

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("One evening, a group of three men happened upon each other, as they each sat down at their favorite table, and at their favorite bar....");
        Console.WriteLine();
        Thread.Sleep(1750);
        Console.WriteLine("Little did either of them know that they all liked the same table, at that same bar....");
        Console.WriteLine();
        Thread.Sleep(1750);
        Console.WriteLine("A dubious conversation of epic proportions was about to go down....");
        Console.WriteLine();
        Thread.Sleep(1750);
        for (var i = 10; i > 0; i--)//created a for loop here because it was easier and more efferent than making it in the other cs file, containing the class method definitions. So now, it's almost like Ron Swanson and Kanye West are having a conversation. And Chuck Norris.
        {
            QuoteGenerator.KanyeQuote();
            Thread.Sleep(3000);
            QuoteGenerator.RonQuote();
            Thread.Sleep(1750);
            QuoteGenerator.ChuckQuote();
            Thread.Sleep(6000);
        }
    }
    //    static void Main(string[] args)//this represents one way in which you could go about writing out the code to be executed, but it might be easier to read if we took this block of code and placed inside of a method, then called upon here inside the main method.
    //    {
    //        var client = new HttpClient();//anytime you see a question mark within a URL, that's a query (for instance, on an http styled website URL).
    //        var KanyeURL = "https://api.kanye.rest";
    //        var kanyeResponse = client.GetStringAsync(KanyeURL).Result;
    //        var kanyeQuote = JObject.Parse(kanyeResponse).GetValue("quote").ToString();//statically written method, because there's no instance of the class being implemented here. We're then getting (reading) the value of what's stored within "quote". Then, I'm guessing it gets converted into a string at the end. If this works as intended, then our kanyeQuote variable should be able to emulate the converted to string value of "quote".
    //        Console.WriteLine($"{kanyeQuote}");
    //    }
}
