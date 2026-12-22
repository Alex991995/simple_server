using System.Numerics;

internal class Program
{

  private static void Main(string[] args)
  {

    var builder = WebApplication.CreateBuilder(args);
    var app = builder.Build();

    int port = int.Parse(
        Environment.GetEnvironmentVariable("PORT") ?? "4444"
    );

    app.Urls.Add($"http://0.0.0.0:{port}");

    Console.WriteLine($"Server runs on port {port}");



    app.MapGet("/app/sashe_1995_gmail_com", (string? x, string? y) =>
    {
      BigInteger numX;
      BigInteger numY;
      string result = "";
      try
      {
        numX = BigInteger.Parse(x);
        numY = BigInteger.Parse(y);

        if (!IsNaturalNumber(numX) || !IsNaturalNumber(numY))
        {
          throw new Exception();
        }
        BigInteger sum = numX + numY;
        result = FindNOK(numX, numY).ToString();
      }
      catch
      {
        result = "NaN";
      }


      return result;
    });

    app.Run();

  }

  private static BigInteger FindNOK(BigInteger x, BigInteger y)
  {
    // int gcd = 1;
    // for (int i = 1; i < BigInteger.Min(x, y); i++)
    // {
    //   if (x % i == 0 && y % i == 0)
    //   {
    //     gcd = i;
    //   }
    // }
    // return x * y / gcd;
    BigInteger gcd = BigInteger.GreatestCommonDivisor(x, y);
    return x / gcd * y;
  }

  private static bool IsNaturalNumber(BigInteger num)
  {
    try
    {
      if (num <= 0) throw new Exception("NaN");
      if (num % 1 != 0) throw new Exception("NaN");
    }
    catch
    {
      return false;
    }
    return true;
  }
}