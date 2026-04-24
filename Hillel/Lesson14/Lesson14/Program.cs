using Lesson14;

WeatherForecast weatherForecast = new WeatherForecast();

string result = await weatherForecast.GetWeatherAsync("New York");

Console.WriteLine(result);

// Thread thread1 = new Thread(DoWork1);
// thread1.Start();
//
// Thread thread2 = new Thread(DoWork2);
// thread2.Start();

// DoWork1();
//
// HttpClient client = new HttpClient();
//
// client.BaseAddress = new Uri("https://google.com/");
//
// var result = await client.GetAsync("https://google.com/");
//
//
// void DoWork1()
// {
//     int i = 0;
//     
//     while (true)
//     {
//         i++;
//         Console.WriteLine($"Thread{Thread.CurrentThread.ManagedThreadId}: {i}");
//         Thread.Sleep(1000);
//
//         if (i == 100)
//         {
//             break;
//         }
//     }
// }
//
// void DoWork2()
// {
//     int i = 0;
//     
//     while (true)
//     {
//         i++;
//         Console.WriteLine($"Thread{Thread.CurrentThread.ManagedThreadId}: {i}");
//         Thread.Sleep(1000);
//         
//         if (i == 100)
//         {
//             break;
//         }
//     }
// }

//1 CPU bound task
// 2 IO bound task

