using Airbox;

var client = new AirboxClient(Environment.GetEnvironmentVariable("AIRBOX_API_KEY"));

try
{
    var data = await client.Messages.SendTextAsync(
        new SendTextParams
        {
            To = "+77011234567",
            Body = "Hello! Your order #1042 is ready, and you can pick it up today until 8 pm.",
            Channel = "whatsapp",
        },
        new RequestOptions { IdempotencyKey = "order-1042" });
    Console.WriteLine(data);
}
catch (AirboxException error)
{
    Console.Error.WriteLine(error.Message);
    Environment.Exit(1);
}
