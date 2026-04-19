using ai_app;
using System.Text;
using System.Text.Json.Nodes;
using System.Configuration;

List<Dictionary<string, object>> messages = new List<Dictionary<string, object>>();

while (true)
{
    string input;
    while (true)
    {
        Console.WriteLine("What would you like to ask the free ai model?");
        string? userInput = Console.ReadLine();
        if (userInput is null)
        {
            Console.WriteLine("Input cannot be null. Please try again.");
            continue;
        }
        input = userInput;
        break;
    }
    messages.Add(new Dictionary<string, object>
    {
        { "role", "user" },
        { "content", input }
    });

    JsonObject jsonObject = new JsonObject
    {
        ["method"] = "POST",
        ["headers"] = new JsonObject
        {
            ["Authorization"] = "Bearer "+ File.ReadAllText("ApiKey.txt").Trim(),
            ["Content-Type"] = "application/json"
        },
        ["model"] = "nvidia/nemotron-3-super-120b-a12b:free",
        ["reasoning"] = new JsonObject
        {
            ["enabled"] = true
        }
    };

    JsonArray jsonMessages = new JsonArray();

    foreach (var message in messages)
    {
        JsonObject jsonMessage = new JsonObject
        {
            ["role"] = message["role"].ToString(),
            ["content"] = message["content"].ToString()
        };
        jsonMessages.Add(jsonMessage);
    }

    jsonObject["messages"] = jsonMessages;

    Uri uri = new Uri("https://openrouter.ai/api/v1/chat/completions");
    HttpMethod method = HttpMethod.Post;

    HttpRequestMessage requestMessage = new HttpRequestMessage(method, uri)
    {
        Content = new StringContent(jsonObject.ToJsonString(), Encoding.UTF8, "application/json"),
        Headers = {
            { "Authorization", "Bearer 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" },
        }
    };

    HttpResponseContent? response = HttpRequestHandler.MakeApiRequest(requestMessage);

    if (response is not null)
    {
        JsonNode? jsonResponse = HttpRequestHandler.ParseJsonResponse(response.ContentAsString());
        if (jsonResponse is not null)
        {
            
            string? aiString = jsonResponse["choices"]?[jsonResponse["choices"]!.AsArray().Count -1]?["message"]?["content"]?.ToString();
            if (aiString is not null)
            {
                Console.WriteLine("AI Response:");
                Console.WriteLine(aiString);
                messages.Add(new Dictionary<string, object>
                {
                    { "role", "assistant" },
                    { "content", aiString }
                });
            }
        }
    }

    Console.WriteLine("Do you want to ask another question? (yes/no)");
    while (true)
    {
        string? userInput = Console.ReadLine();
        if (userInput is null)
        {
            Console.WriteLine("Input cannot be null. Please try again.");
        }
        else
        {
            if(userInput.ToLower() == "no") return;
            if (userInput.ToLower() == "yes") break;
            Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
        }
    }

}