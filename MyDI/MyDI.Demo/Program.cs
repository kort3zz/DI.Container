using MyDI.Container.Core;
using MyDI.Container.Lifetimes;
using MyDI.Demo;

ServiceCollection services = new();

// Регистрируем сервисы
services.Register(
    typeof(ILoggerService),
    typeof(LoggerService),
    ServiceLifetime.Singleton);

services.Register(
    typeof(IPaymentService),
    typeof(PaymentService),
    ServiceLifetime.Transient);

services.Register(
    typeof(IUserService),
    typeof(UserService),
    ServiceLifetime.Scoped);

// Создаём Provider
using (ServiceProvider provider = services.Build())
{
    // Создаём Scope
    using (ServiceScope scope = provider.CreateScope())
    {
        // Получаем сервисы
        IPaymentService payment =
            (IPaymentService)scope.Resolve(typeof(IPaymentService));

        IUserService user =
            (IUserService)scope.Resolve(typeof(IUserService));

        // Используем сервисы
        payment.Pay();
        user.SayHello();
    }
}

Console.WriteLine("Работа программы завершена");
