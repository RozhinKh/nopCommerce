using System;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace Nop.Core.Fakes
{
    /// <summary>
    /// Fake HTTP response for testing purposes.
    /// In ASP.NET Core, this wraps HttpResponse.
    /// </summary>
    public class FakeHttpResponse : HttpResponse
    {
        private readonly MemoryStream _outputStream;
        private readonly StringBuilder _outputString;
        private IResponseCookies _cookies;

        public FakeHttpResponse()
        {
            _outputStream = new MemoryStream();
            _outputString = new StringBuilder();
            _cookies = new FakeResponseCookies();
        }

        public string ResponseOutput => _outputString.ToString();

        public override int StatusCode { get; set; } = 200;

        public override IHeaderDictionary Headers { get; } = new HeaderDictionary();

        public override Stream Body
        {
            get => _outputStream;
            set { }
        }

        public override long? ContentLength { get; set; }

        public override string ContentType { get; set; }

        public override IResponseCookies Cookies => _cookies;

        public override bool HasStarted => false;

        public override void Clear() { }

        public override void OnCompleted(Func<object, Task> callback, object state)
        {
            // Fake implementation
        }

        public override void OnStarting(Func<object, Task> callback, object state)
        {
            // Fake implementation
        }

        public override void Redirect(string location, bool permanent = false)
        {
            // Fake implementation
        }

        public override Task StartAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public override void Write(string s)
        {
            _outputString.Append(s);
        }
    }

    /// <summary>
    /// Fake response cookies for testing.
    /// </summary>
    public class FakeResponseCookies : IResponseCookies
    {
        private readonly Dictionary<string, string> _cookies = new Dictionary<string, string>();

        public void Append(string key, string value)
        {
            _cookies[key] = value;
        }

        public void Append(string key, string value, CookieOptions options)
        {
            _cookies[key] = value;
        }

        public void Delete(string key)
        {
            _cookies.Remove(key);
        }

        public void Delete(string key, CookieOptions options)
        {
            _cookies.Remove(key);
        }
    }
}
