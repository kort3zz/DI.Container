using System;
using System.Collections.Generic;
using System.Text;

namespace MyDI.Demo
{
    public class UserService : IUserService
    {
        public void SayHello()
        {
            Console.WriteLine("Привет! DI-контейнер работает!");
        }
    }
}
