using MyDI.Container.Lifetimes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MyDI.Container.Core
{
    public class ServiceCollection
    {
        private readonly List<ServiceDescriptor> _descriptors = new();

        public void Register(Type serviceType, Type implementationType, ServiceLifetime lifetime)
        {
            ArgumentNullException.ThrowIfNull(serviceType);
            ArgumentNullException.ThrowIfNull(implementationType);

            if (!implementationType.IsClass || implementationType.IsAbstract)
            {
                throw new ArgumentException("Тип реализации должен быть не обстрактным классом");
            }

            if (!serviceType.IsAssignableFrom(implementationType))
            {
                throw new ArgumentException($"{implementationType.Name} не реализует или не наследует {serviceType.Name}");
            }

            if (!Enum.IsDefined(lifetime))
            {
                throw new ArgumentException("Некорректный ServiceLifetime");
            }



            ServiceDescriptor descriptor = new(serviceType, implementationType, lifetime);

            _descriptors.Add(descriptor);
        }

        public ServiceProvider Build()
        {
            return new ServiceProvider(_descriptors);
        }
    }
}
