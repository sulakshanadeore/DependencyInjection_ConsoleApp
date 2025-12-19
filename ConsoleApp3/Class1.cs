using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public interface IMessage
    {
        string Print();

        //void Generate();

        public Guid Id { get; }




    }
    public class MessageService:IMessage
    {
        public Guid Id { get; } = Guid.NewGuid();

        public string Print()
        {
            //   throw new NotImplementedException();
            //Console.WriteLine("Hello World from ASP.NET WEBAPI HOME CONTROLLER");
            return ("Hello World from ASP.NET WEBAPI");
        }
    }
}
