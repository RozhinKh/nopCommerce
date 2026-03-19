using System;
using System.Collections;

namespace Nop.Core.Fakes
{
    /// <summary>
    /// Fake HTTP session state for testing purposes.
    /// In ASP.NET Core, session handling is different and typically uses ISession.
    /// </summary>
    public class FakeHttpSessionState : IEnumerable
    {
        private readonly Dictionary<string, object> _sessionItems;

        public FakeHttpSessionState(Dictionary<string, object> sessionItems = null)
        {
            _sessionItems = sessionItems ?? new Dictionary<string, object>();
        }

        public int Count => _sessionItems.Count;

        public ICollection Keys => _sessionItems.Keys;

        public object this[string name]
        {
            get
            {
                _sessionItems.TryGetValue(name, out var value);
                return value;
            }
            set { _sessionItems[name] = value; }
        }

        public object this[int index]
        {
            get
            {
                var key = _sessionItems.Keys.ElementAt(index);
                return _sessionItems[key];
            }
            set
            {
                var key = _sessionItems.Keys.ElementAt(index);
                _sessionItems[key] = value;
            }
        }

        public bool Exists(string key)
        {
            return _sessionItems.ContainsKey(key);
        }

        public void Add(string name, object value)
        {
            _sessionItems[name] = value;
        }

        public IEnumerator GetEnumerator()
        {
            return _sessionItems.GetEnumerator();
        }

        public void Remove(string name)
        {
            _sessionItems.Remove(name);
        }
    }
}
