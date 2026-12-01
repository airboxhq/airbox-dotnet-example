using Airbox;

var client = new AirboxClient(Environment.GetEnvironmentVariable("WHATSAPP_API_KEY"));

var data = await client.Messages.SendAsync(
    new SendMessageRequest
    {
        To = "+77011234567",
        Channel = "whatsapp",
        Type = "text",
        Text = new Text
        {
            Body = "Hello! Your order #1042 is ready, and you can pick it up today until 8 pm.",
        },
    },
    new RequestOptions { IdempotencyKey = "order-1042" });

Console.WriteLine(data);
