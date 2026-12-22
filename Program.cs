using System.Net;
using System.Text;
using System.Collections.Specialized;

internal class Program
{

  // private static readonly string host = "http://localhost:8001/";

  private static void Main(string[] args)
  {

    var builder = WebApplication.CreateBuilder(args);
    var app = builder.Build();

    int port = int.Parse(
        Environment.GetEnvironmentVariable("PORT") ?? "4444"
    );

    app.Urls.Add($"http://0.0.0.0:{port}");

    Console.WriteLine($"Server runs on port {port}");



    app.MapGet("/app", (string? x, string? y) =>
    {
      int numX;
      int numY;
      string result = "";
      try
      {
        numX = int.Parse(x);
        numY = int.Parse(y);
        if (!IsNaturalNumber(numX) || !IsNaturalNumber(numY))
        {
          throw new Exception();
        }
        int sum = numX + numY;
        result = sum.ToString();
      }
      catch
      {
        result = "NaN";
      }


      return result;
    });

    app.Run();

    // var builder = WebApplication.CreateBuilder(args);
    // var app = builder.Build();

    // int port = int.Parse(
    // Environment.GetEnvironmentVariable("PORT") ?? "4444");
    // string host = $"http://0.0.0.0:{port}/";

    // HttpListener server = new();
    // server.Prefixes.Add(host);
    // server.Start();
    // Console.WriteLine($"Server runs on {host}");

    // while (true)
    // {

    //   string result = "1";
    //   HttpListenerContext context = server.GetContext();

    //   HttpListenerResponse resp = context.Response;
    //   HttpListenerRequest req = context.Request;
    //   NameValueCollection queryParameters = req.QueryString;

    //   Console.WriteLine($"Received request for {req.Url}");
    //   string? x = queryParameters["x"];
    //   string? y = queryParameters["y"];

    //   int numX;
    //   int numY;
    //   try
    //   {
    //     numX = int.Parse(x);
    //     numY = int.Parse(y);
    //     if (!IsNaturalNumber(numX) || !IsNaturalNumber(numY))
    //     {
    //       throw new Exception();
    //     }

    //   }
    //   catch
    //   {
    //     result = "NaN";
    //   }





    //   byte[] buffer = Encoding.UTF8.GetBytes(result);
    //   resp.ContentLength64 = buffer.Length;
    //   resp.ContentType = "text/plain; charset=utf-8";

    //   using Stream ros = resp.OutputStream;
    //   ros.Write(buffer, 0, buffer.Length);

    // }

  }

  private static bool IsNaturalNumber(int num)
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