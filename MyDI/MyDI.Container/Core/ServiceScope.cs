using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace MyDI.Container.Core
{
    public class ServiceScope : IDisposable
    {
        private readonly ServiceProvider _provider;
        private readonly Dictionary<Type, object> _scopedInstances = new();
        private readonly List<IDisposable> _disposables = new();
        private bool _disposed;

        public ServiceScope(ServiceProvider provider)
        {
            _provider = provider;
        }

        public object Resolve(Type serviceType)
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(ServiceScope));
            }

            return _provider.Resolve(serviceType, _scopedInstances, _disposables);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            for (int i = _disposables.Count - 1; i >= 0; i--)
            {
                _disposables[i].Dispose();
            }

            _disposables.Clear();
            _scopedInstances.Clear();

            Console.WriteLine("Ресурсы освобождены");
        }
    }
}
