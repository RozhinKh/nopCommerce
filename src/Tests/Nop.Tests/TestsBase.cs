using System;
using System.Security.Principal;

namespace Nop.Tests
{
    public abstract class TestsBase : IDisposable
    {
        public TestsBase()
        {
        }

        public virtual void Dispose()
        {
        }

        protected static IPrincipal CreatePrincipal(string name, params string[] roles)
        {
            return new GenericPrincipal(new GenericIdentity(name, "TestIdentity"), roles);
        }
    }
}
