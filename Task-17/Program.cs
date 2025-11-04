using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        List<string> urls = new List<string>
        {
            "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
            "https://picsum.photos/seed/test/400/300.jpg",
            "https://picsum.photos/300/200.jpg"
        };

        HttpClient client = new HttpClient();
        Stopwatch stopwatch = Stopwatch.StartNew();
        List<Task> tasks = new List<Task>();

        foreach (var url in urls)
        {
            tasks.Add(DownloadFileAsync(client, url));
        }

        await Task.WhenAll(tasks);
        stopwatch.Stop();
        Console.WriteLine($"\n All downloads completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds.");
    }

    static async Task DownloadFileAsync(HttpClient client, string url)
    {
        try
        {
            Console.WriteLine($"\nDownloading: {url}");
            string fileName = Path.GetFileName(url);
            byte[] data = await client.GetByteArrayAsync(url);
            await File.WriteAllBytesAsync(fileName, data);
            Console.WriteLine($" Downloaded: {fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error downloading {url}: {ex.Message}");
        }
    }
}

