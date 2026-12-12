// first block only
//First try
//Returning the weather.
//Returning the email status.
//Got the weather.
//Got the email status.

//--------------------------------------

// first and second block
//First try
//Returning the weather.
//Returning the email status.
//Got the weather.
//Got the email status.

//Second try
//Returning the email status.
//Returning the weather.
//Got the weather.
//Got the email status.

// I don't see any difference in the concurrency

TaskTest taskText = new TaskTest();
await taskText.DoTaskTest();

class Weather
{
    public int? Temp { get; set; }
}

class EmailStatus
{
    public string? Status { get; set;  }
}


class TaskTest
{
    public async Task DoTaskTest()
    {
        // Tasks processed in parallel
        Console.WriteLine("First try");
        Task<Weather> weatherTask1 = GetWeatherAsync();
        Task<EmailStatus> emailTask1 = GetEmailStatusAsync();
        Weather weather = await weatherTask1;
        Console.WriteLine("Got the weather.");
        EmailStatus email = await emailTask1;
        Console.WriteLine("Got the email status.");



        // Tasks processed in parallel
        Console.WriteLine("\nSecond try");
        Task<Weather> weatherTask2 = GetWeatherAsync();
        Task<EmailStatus> emailTask2 = GetEmailStatusAsync();
        Task.WaitAll(weatherTask2, emailTask2);
        Console.WriteLine("Got the weather.");
        Console.WriteLine("Got the email status.");

        // all tasks done
    }


    static async Task<Weather> GetWeatherAsync()
    {
        await Task.Delay(TimeSpan.FromSeconds(2));

        Console.WriteLine("Returning the weather.");
        return new Weather { Temp = 45 };
    }

    static async Task<EmailStatus> GetEmailStatusAsync()
    {
        await Task.Delay(TimeSpan.FromSeconds(2));

        Console.WriteLine("Returning the email status.");
        return new EmailStatus { Status = "Great!!"};
    }
}



