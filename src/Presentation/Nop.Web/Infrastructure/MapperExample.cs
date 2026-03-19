using AutoMapper;

namespace Nop.Web.Infrastructure
{
    /// <summary>
    /// Example demonstrating how to use IMapper with dependency injection
    /// 
    /// This file serves as documentation. It shows how to properly inject and use
    /// AutoMapper in controllers, services, and other components.
    /// </summary>
    /// <remarks>
    /// DELETE THIS FILE after understanding the pattern. It's provided as a reference.
    /// </remarks>
    public class MapperInjectionExample
    {
        // EXAMPLE 1: Service with IMapper dependency injection
        public class ExampleService
        {
            private readonly IMapper _mapper;

            /// <summary>
            /// Constructor injection of IMapper
            /// The Autofac container will automatically inject the singleton IMapper instance.
            /// </summary>
            public ExampleService(IMapper mapper)
            {
                _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            }

            /// <summary>
            /// Example of mapping an entity to a model
            /// </summary>
            public TDestination MapEntity<TSource, TDestination>(TSource source)
                where TDestination : class
            {
                return _mapper.Map<TSource, TDestination>(source);
            }
        }

        // EXAMPLE 2: Controller with IMapper dependency injection
        public class ExampleController
        {
            private readonly IMapper _mapper;

            /// <summary>
            /// Constructor injection in a controller
            /// </summary>
            public ExampleController(IMapper mapper)
            {
                _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            }

            /// <summary>
            /// Example action that uses the mapper
            /// </summary>
            public void ExampleAction()
            {
                // Use the injected mapper
                // var model = _mapper.Map<Entity, Model>(entity);
            }
        }

        // EXAMPLE 3: How NOT to do it (deprecated - static access)
        public class DeprecatedStaticAccessExample
        {
            /// <summary>
            /// OLD WAY - Don't do this in new code
            /// This still works for backward compatibility, but it should be avoided.
            /// </summary>
            public void OldStaticAccessPattern()
            {
                // Using static access is deprecated:
                // var model = AutoMapperConfiguration.Mapper.Map<Entity, Model>(entity);
                // 
                // Instead, use dependency injection as shown in ExampleService and ExampleController above.
            }
        }
    }
}
