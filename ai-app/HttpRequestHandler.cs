using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ai_app;

public static class HttpRequestHandler
{
    public static JsonNode? ParseJsonResponse(string responseBody)
    {
        try
        {
            return JsonNode.Parse(responseBody);
        }
        catch (JsonException e)
        {
            Console.WriteLine("Failed to parse JSON response.");
            Console.WriteLine($"Error: {e.Message}");
            return null;
        }
    }

    public static HttpResponseContent? MakeApiRequest(Uri uri)
    {
        HttpClient client = new HttpClient();
        try
        {
            using HttpResponseMessage response = client.GetAsync(uri).Result;
            response.EnsureSuccessStatusCode();

            return new HttpResponseContent(response.Content);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("Exception caught!");
            Console.WriteLine($"Request error: {e.Message}");
            return null;
        }
    }

    public static HttpResponseContent? MakeApiRequest(Uri uri, HttpMethod method)
    {

        HttpClient client = new HttpClient();
        try
        {
            using HttpResponseMessage response = client.SendAsync(new HttpRequestMessage(method, uri)).Result;
            response.EnsureSuccessStatusCode();

            return new HttpResponseContent(response.Content);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("Exception caught!");
            Console.WriteLine($"Request error: {e.Message}");
            return null;
        }
    }

    public static HttpResponseContent? MakeApiRequest(Uri uri, HttpMethod method, string body)
    {
        HttpClient client = new HttpClient();
        try
        {
            using HttpResponseMessage response = client.SendAsync(new HttpRequestMessage(method, uri)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json")
                }).Result;
            response.EnsureSuccessStatusCode();
            return new HttpResponseContent(response.Content);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("Exception caught!");
            Console.WriteLine($"Request error: {e.Message}");
            return null;
        }
    }

    public static HttpResponseContent? MakeApiRequest(Uri uri, HttpMethod method, string body, Dictionary<string, string> headers)
    {
        HttpClient client = new HttpClient();
        try
        {
            HttpRequestMessage request = new HttpRequestMessage(method, uri)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            };
            foreach (var header in headers)
            {
                request.Headers.Add(header.Key, header.Value);
            }
            using HttpResponseMessage response = client.SendAsync(request).Result;
            response.EnsureSuccessStatusCode();
            return new HttpResponseContent(response.Content);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("Exception caught!");
            Console.WriteLine($"Request error: {e.Message}");
            return null;
        }
    }
    public static HttpResponseContent? MakeApiRequest(HttpRequestMessage requestMessage)
    {
        HttpClient client = new HttpClient();
        try
        {
            using HttpResponseMessage response = client.SendAsync(requestMessage).Result;
            //response.EnsureSuccessStatusCode();
            return new HttpResponseContent(response.Content);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("Exception caught!");
            Console.WriteLine($"Request error: {e.Message}");
            return null;
        }
    }
}