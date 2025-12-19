using ConsoleApp3;
using Microsoft.Extensions.DependencyInjection;
internal class Program
{
    private static void Main(string[] args)
    {
       var services=new ServiceCollection();

        //services.AddSingleton<IMessage,MessageService>();
        //services.AddTransient<IMessage, MessageService>();
        services.AddScoped<IMessage, MessageService>();
        var provider=services.BuildServiceProvider();
        
        //Transient and Singleton
        //var s1= provider.GetRequiredService<IMessage>();
        // Console.WriteLine(s1.Id);
        // var s2=provider.GetService<IMessage>();
        // Console.WriteLine(s2.Id);

        Console.WriteLine("Using Scope1");
        using (var scope1=provider.CreateScope())
        {
            var a = scope1.ServiceProvider.GetRequiredService<IMessage>();
            var b = scope1.ServiceProvider.GetRequiredService<IMessage>();

            Console.WriteLine(a.Id);
            Console.WriteLine(b.Id);

        }
        Console.WriteLine("-----------------------------------");

        Console.WriteLine("Using Scope2");
        using (var scope2 = provider.CreateScope())
        {
            var c = scope2.ServiceProvider.GetRequiredService<IMessage>();
            var d = scope2.ServiceProvider.GetRequiredService<IMessage>();

            Console.WriteLine(c.Id());
            Console.WriteLine(d.Id());

        }

    }
}