using System;
using System.Collections.Generic;
using AutoMapper;

namespace Nop.Core.Infrastructure.Mapper
{
    /// <summary>
    /// AutoMapper configuration
    /// 
    /// This static class provides backward compatibility with existing code that uses
    /// AutoMapperConfiguration.Mapper directly. It is initialized during application startup
    /// in Program.cs with the same configuration as the DI container.
    /// 
    /// For new code, inject IMapper via dependency injection instead of using this static accessor.
    /// </summary>
    public static class AutoMapperConfiguration
    {
        private static MapperConfiguration _mapperConfiguration;
        private static IMapper _mapper;
        
        /// <summary>
        /// Initialize mapper with a list of configuration actions
        /// 
        /// This method is called during application startup in Program.cs and should only
        /// be called once. It creates a MapperConfiguration and IMapper instance that are
        /// shared across the application (singleton pattern).
        /// </summary>
        /// <param name="configurationActions">Configuration actions discovered from IMapperConfiguration implementations</param>
        public static void Init(List<Action<IMapperConfigurationExpression>> configurationActions)
        {
            if (configurationActions == null)
                throw new ArgumentNullException("configurationActions");

            _mapperConfiguration = new MapperConfiguration(cfg =>
            {
                foreach (var ca in configurationActions)
                    ca(cfg);
            });

            _mapper = _mapperConfiguration.CreateMapper();
        }

        /// <summary>
        /// Gets the static IMapper instance
        /// 
        /// DEPRECATED: Use dependency injection to inject IMapper instead.
        /// This is provided for backward compatibility during migration.
        /// </summary>
        public static IMapper Mapper
        {
            get
            {
                if (_mapper == null)
                    throw new InvalidOperationException("AutoMapper has not been initialized. Call Init() during application startup.");
                return _mapper;
            }
        }
        
        /// <summary>
        /// Gets the static MapperConfiguration instance
        /// 
        /// DEPRECATED: Use dependency injection instead.
        /// This is provided for backward compatibility during migration.
        /// </summary>
        public static MapperConfiguration MapperConfiguration
        {
            get
            {
                if (_mapperConfiguration == null)
                    throw new InvalidOperationException("AutoMapper has not been initialized. Call Init() during application startup.");
                return _mapperConfiguration;
            }
        }
    }
}