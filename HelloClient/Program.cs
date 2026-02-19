using graft.nuget.graftcode_hello_world;

graft.nuget.graftcode_hello_world.GraftConfig.Host = "ws://localhost:80/ws";

Console.WriteLine(HelloService.Hello());