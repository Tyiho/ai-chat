using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace ai_app;

public class HttpResponseContent
{
    private readonly Stream _contentStream;
    public HttpHeaders Headers { get; }

    public Stream ContentStream
    {
        get
        {
            MemoryStream memoryStream = new MemoryStream();
            _contentStream.Position = 0; // Reset stream position to the beginning
            _contentStream.CopyTo(memoryStream);
            return memoryStream;
        }
    }

    public string ContentAsString()
    {
        _contentStream.Position = 0; // Reset stream position to the beginning
        using var reader = new StreamReader(_contentStream, Encoding.UTF8, true, 1024, leaveOpen: true);
        return reader.ReadToEnd();
    }

    public HttpResponseContent(HttpContent httpContent)
    {
        Headers = httpContent.Headers;
        _contentStream = new MemoryStream();
        httpContent.CopyToAsync(_contentStream).Wait();
    }


}