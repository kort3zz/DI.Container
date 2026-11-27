using MyDI.Container.Lifetimes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MyDI.Container.Core
{
    public class ServiceProvider : IDisposable
    {
        private readonly List<ServiceDescriptor> _descriptors;
        private readonly Dictionary<Type, object> _singletons = new();
        private readonly List<IDisposable> _transientDisposables = new();
        private bool _disposed;

        public ServiceProvider(List<ServiceDescriptor> descriptors)
        {
            this._descriptors = descriptors;
        }

        public ServiceScope CreateScope()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ServiceProvider));
            }

            return new ServiceScope(this);
        }

        private ConstructorInfo SelectConstructor(Type implementationType, HashSet<Type> checkingTypes)
        {
            var constructors = implementationType.GetConstructors()
                .OrderByDescending(x => x.GetParameters().Length);

            foreach (var constructor in constructors)
            {
                bool canUseConstructor = true;

                foreach (var parameter in constructor.GetParameters())
                {
                    ServiceDescriptor? descriptor = _descriptors.FirstOrDefault(
                        x => x.ServiceType == parameter.ParameterType);

                    if (descriptor == null || checkingTypes.Contains(parameter.ParameterType))
                    {
                        canUseConstructor = false;
                        break;
                    }

                    checkingTypes.Add(parameter.ParameterType);

                    try
                    {
                        SelectConstructor(descriptor.ImplementationType, checkingTypes);
                    }
                    catch (InvalidOperationException)
                    {
                        canUseConstructor = false;
                        break;
                    }
                    finally
                    {
                        checkingTypes.Remove(parameter.ParameterType);
                    }
                }

                if (canUseConstructor)
                {
                    return constructor;
                }
            }

            throw new InvalidOperationException(
                $"Не удалось найти подходящий конструктор для {implementationType.Name}");
        }

        public object Resolve(Type serviceType)
        {
            return Resolve(serviceType, null, _transientDisposables, new HashSet<Type>());
        }

        internal object Resolve(Type serviceType, Dictionary<Type, object>? scopedInstances, List<IDisposable> transientDisposables)
        {
            return Resolve(serviceType, scopedInstances, transientDisposables, new HashSet<Type>());
        }

        private object Resolve(Type serviceType, Dictionary<Type, object>? scopedInstances, List<IDisposable> transientDisposables, HashSet<Type> resolvingTypes)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ServiceProvider));
            }

            ServiceDescriptor? descriptor = _descriptors.FirstOrDefault(
                x => x.ServiceType == serviceType);

            if (descriptor == null)
            {
                throw new InvalidOperationException("Сервис не зарегистрирован");
            }

            if (descriptor.Lifetime == ServiceLifetime.Singleton)
            {
                if (_singletons.TryGetValue(serviceType, out object? existingInstance))
                {
                    return existingInstance;
                }
            }

            if (descriptor.Lifetime == ServiceLifetime.Scoped)
            {
                if (scopedInstances == null)
                {
                    throw new InvalidOperationException(
                        "Scoped-сервис можно получить только через Scope");
                }

                if (scopedInstances.TryGetValue(serviceType, out object? existingScopedInstance))
                {
                    return existingScopedInstance;
                }
            }

            if (!resolvingTypes.Add(serviceType))
            {
                throw new InvalidOperationException(
                    $"Обнаружена циклическая зависимость: {serviceType.Name}");
            }

            try
            {
                Dictionary<Type, object>? currentScopedInstances = scopedInstances;

                List<IDisposable> currentTransientDisposables = transientDisposables;

                if (descriptor.Lifetime == ServiceLifetime.Singleton)
                {
                    currentScopedInstances = null;
                    currentTransientDisposables = _transientDisposables;
                }

                object instance = CreateInstance(descriptor.ImplementationType, currentScopedInstances, currentTransientDisposables, resolvingTypes);

                if (descriptor.Lifetime == ServiceLifetime.Singleton)
                {
                    _singletons.Add(serviceType, instance);
                }

                if (descriptor.Lifetime == ServiceLifetime.Scoped)
                {
                    scopedInstances!.Add(serviceType, instance);
                }

                if (descriptor.Lifetime != ServiceLifetime.Singleton && instance is IDisposable disposable)
                {
                    transientDisposables.Add(disposable);
                }

                return instance;
            }
            finally
            {
                resolvingTypes.Remove(serviceType);
            }
        }

        private object CreateInstance(Type implementationType, Dictionary<Type, object>? scopedInstance, List<IDisposable> transientDisposables, HashSet<Type> resolvingTypes)
        {
            ConstructorInfo constructor = SelectConstructor(implementationType, new HashSet<Type>(resolvingTypes));

            var parameters = constructor.GetParameters();

            object[] arguments = new object[parameters.Length];

            for (int i = 0; i < parameters.Length; i++)
            {
                Type parameterType = parameters[i].ParameterType;

                arguments[i] = Resolve(parameterType, scopedInstance, transientDisposables, resolvingTypes);
            }
            return constructor.Invoke(arguments);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            foreach (object instance in _singletons.Values.Reverse())
            {
                if (instance is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
            _singletons.Clear();

            for (int i = _transientDisposables.Count - 1; i >= 0; i--)
            {
                _transientDisposables[i].Dispose();
            }

            _transientDisposables.Clear();

            Console.WriteLine("Ресурсы ServiceProvider освобождены");
        }
    }
}
