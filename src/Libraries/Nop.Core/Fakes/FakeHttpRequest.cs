using System;
using System.Collections.Specialized;
using Microsoft.AspNetCore.Http;

namespace Nop.Core.Fakes
{
    /// <summary>
    /// Fake HTTP request for testing purposes.
    /// In ASP.NET Core, this wraps HttpRequest.
    /// </summary>
    public class FakeHttpRequest : HttpRequest
    {
        private readonly NameValueCollection _formParams;
        private readonly NameValueCollection _queryStringParams;
        private readonly NameValueCollection _headers;
        private readonly NameValueCollection _serverVariables;
        private readonly string _relativeUrl;
        private readonly Uri _url;
        private readonly Uri _urlReferrer;
        private readonly string _httpMethod;
        private readonly IRequestCookieCollection _cookies;

        public FakeHttpRequest(string relativeUrl, string method,
            NameValueCollection formParams, NameValueCollection queryStringParams,
            NameValueCollection serverVariables)
        {
            _httpMethod = method ?? "GET";
            _relativeUrl = relativeUrl;
            _formParams = formParams;
            _queryStringParams = queryStringParams;
            _serverVariables = serverVariables;
            _headers = new NameValueCollection();
            _cookies = new FakeCookieCollection();

            //ensure collections are not null
            if (_formParams == null)
                _formParams = new NameValueCollection();
            if (_queryStringParams == null)
                _queryStringParams = new NameValueCollection();
            if (_serverVariables == null)
                _serverVariables = new NameValueCollection();
        }

        public FakeHttpRequest(string relativeUrl, string method, Uri url, Uri urlReferrer,
            NameValueCollection formParams, NameValueCollection queryStringParams,
            NameValueCollection serverVariables)
            : this(relativeUrl, method, formParams, queryStringParams, serverVariables)
        {
            _url = url;
            _urlReferrer = urlReferrer;
        }

        public FakeHttpRequest(string relativeUrl, Uri url, Uri urlReferrer)
            : this(relativeUrl, "GET", url, urlReferrer, null, null, null)
        {
        }

        public override NameValueCollection ServerVariables => _serverVariables;

        public override IFormCollection Form
        {
            get
            {
                var dict = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>();
                foreach (var key in _formParams.AllKeys)
                {
                    dict[key] = new Microsoft.Extensions.Primitives.StringValues(_formParams[key]);
                }
                return new FormCollection(dict);
            }
        }

        public override IQueryCollection Query
        {
            get
            {
                var dict = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>();
                foreach (var key in _queryStringParams.AllKeys)
                {
                    dict[key] = new Microsoft.Extensions.Primitives.StringValues(_queryStringParams[key]);
                }
                return new QueryCollection(dict);
            }
        }

        public override IHeaderDictionary Headers
        {
            get
            {
                var dict = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>();
                foreach (var key in _headers.AllKeys)
                {
                    dict[key] = new Microsoft.Extensions.Primitives.StringValues(_headers[key]);
                }
                return new HeaderDictionary(dict);
            }
        }

        public override IRequestCookieCollection Cookies => _cookies;

        public override string Path
        {
            get { return _relativeUrl; }
        }

        public override Uri Url => _url;

        public override Uri UrlReferrer => _urlReferrer;

        public override string PathInfo => "";

        public override string Method
        {
            get { return _httpMethod; }
        }

        public override string Host => null;

        public override bool IsHttps => false;

        public override string Scheme => "http";

        public override IHeaderDictionary Header => Headers;

        public override long? ContentLength { get; set; }

        public override string ContentType { get; set; }

        public override Stream Body { get; set; }
    }

    /// <summary>
    /// Fake cookie collection for testing.
    /// </summary>
    public class FakeCookieCollection : IRequestCookieCollection
    {
        private readonly Dictionary<string, string> _cookies = new Dictionary<string, string>();

        public string this[string key]
        {
            get
            {
                _cookies.TryGetValue(key, out var value);
                return value;
            }
        }

        public ICollection<string> Keys => _cookies.Keys;

        public int Count => _cookies.Count;

        public bool ContainsKey(string key)
        {
            return _cookies.ContainsKey(key);
        }

        public IEnumerator<KeyValuePair<string, string>> GetEnumerator()
        {
            return _cookies.GetEnumerator();
        }

        public bool TryGetValue(string key, out string value)
        {
            return _cookies.TryGetValue(key, out value);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return _cookies.GetEnumerator();
        }
    }
}
