using MyDI.Container.Lifetimes;
using System;

namespace MyDI.Container.Core
{
    public class ServiceDescriptor
    {
        public Type ServiceType { get; } 
        public Type ImplementationType { get; }

        public ServiceLifetime Lifetime { get; }

        public ServiceDescriptor(Type serviceType, Type implementationType, ServiceLifetime lifetime)
        {
            ServiceType = serviceType;
            ImplementationType = implementationType;
            Lifetime = lifetime; 
        }
            
    }
}
