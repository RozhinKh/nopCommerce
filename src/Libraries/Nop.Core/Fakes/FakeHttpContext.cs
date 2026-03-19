using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Principal;
using Microsoft.AspNetCore.Http;

namespace Nop.Core.Fakes
{
    /// <summary>
    /// Fake HTTP context for testing purposes.
    /// In ASP.NET Core, this is a simplified implementation.
    /// </summary>
    public class FakeHttpContext : HttpContext
    {
        private readonly NameValueCollection _formParams;
        private IPrincipal _principal;
        private readonly NameValueCollection _queryStringParams;
        private readonly string _relativeUrl;
        private readonly string _method;
        private readonly Dictionary<string, object> _sessionItems;
        private readonly NameValueCollection _serverVariables;
        private HttpResponse _response;
        private HttpRequest _request;
        private readonly IDictionary _items;

        public FakeHttpContext(string relativeUrl, string method = null)
            : this(relativeUrl, method, null, null, null, null, null)
        {
        }

        public FakeHttpContext(string relativeUrl,
            IPrincipal principal, NameValueCollection formParams,
            NameValueCollection queryStringParams, Dictionary<string, object> sessionItems, 
            NameValueCollection serverVariables)
            : this(relativeUrl, null, principal, formParams, queryStringParams, sessionItems, serverVariables)
        {
        }

        public FakeHttpContext(string relativeUrl, string method,
            IPrincipal principal, NameValueCollection formParams,
            NameValueCollection queryStringParams, Dictionary<string, object> sessionItems, 
            NameValueCollection serverVariables)
        {
            _relativeUrl = relativeUrl;
            _method = method;
            _principal = principal;
            _formParams = formParams;
            _queryStringParams = queryStringParams;
            _sessionItems = sessionItems;
            _serverVariables = serverVariables;

            _items = new Hashtable();
        }

        public static FakeHttpContext Root()
        {
            return new FakeHttpContext("~/");
        }

        /// <summary>
        /// Gets or sets the HTTP request.
        /// </summary>
        public override HttpRequest Request
        {
            get
            {
                return _request ?? new FakeHttpRequest(_relativeUrl, _method, _formParams, _queryStringParams, _serverVariables);
            }
            set { _request = value; }
        }

        /// <summary>
        /// Gets or sets the HTTP response.
        /// </summary>
        public override HttpResponse Response
        {
            get
            {
                return _response ?? new FakeHttpResponse();
            }
            set { _response = value; }
        }

        /// <summary>
        /// Gets or sets the user.
        /// </summary>
        public override System.Security.Claims.ClaimsPrincipal User
        {
            get
            {
                return _principal as System.Security.Claims.ClaimsPrincipal;
            }
            set
            {
                if (value is IPrincipal principal)
                    _principal = principal;
            }
        }

        /// <summary>
        /// Gets items collection.
        /// </summary>
        public override IDictionary Items => _items;

        /// <summary>
        /// Gets the request context.
        /// </summary>
        public Dictionary<string, object> Session => _sessionItems;

        /// <summary>
        /// Abort response.
        /// </summary>
        public override void Abort()
        {
            // Fake implementation
        }

        /// <summary>
        /// Dispose.
        /// </summary>
        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
