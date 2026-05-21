using System.IO.Compression;
using System.Net;
using System.Net.Sockets;

class Program
{
    private static int port = 5000;

    static void Main(string[] args)
    {
        TcpListener server = new TcpListener(IPAddress.Any, port);
        server.Start();
        Console.WriteLine($"Server started on port {port}");
        Console.WriteLine("Waiting for clients...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine($"Client connected: {client.Client.RemoteEndPoint}");

            Thread thread = new Thread(() => HandleClient(client));
            thread.IsBackground = true;
            thread.Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        try
        {
            NetworkStream stream = client.GetStream();

            // استقبال حجم الملف
            byte[] sizeBuffer = new byte[8];
            stream.Read(sizeBuffer, 0, 8);
            long fileSize = BitConverter.ToInt64(sizeBuffer, 0);
            Console.WriteLine($"Receiving file of size: {fileSize} bytes");

            // استقبال الملف نفسه
            byte[] fileData = new byte[fileSize];
            int totalRead = 0;
            while (totalRead < fileSize)
            {
                int read = stream.Read(fileData, totalRead, (int)(fileSize - totalRead));
                if (read == 0)
                {
                    Console.WriteLine("Client Disconnected while Recieving");
                    return;
                }
                totalRead += read;
            }
            Console.WriteLine("File received successfully");

            // ضغط الملف
            byte[] compressedData = CompressData(fileData);
            Console.WriteLine($"Compressed size: {compressedData.Length} bytes");

            // إرسال حجم الملف المضغوط
            byte[] compressedSize = BitConverter.GetBytes((long)compressedData.Length);
            stream.Write(compressedSize, 0, 8);

            // إرسال الملف المضغوط
            stream.Write(compressedData, 0, compressedData.Length);
            Console.WriteLine("Compressed file sent to client");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            client.Close();
            Console.WriteLine("Client disconnected");
        }
    }

    static byte[] CompressData(byte[] data)
    {
        using (MemoryStream outputStream = new MemoryStream())
        {
            using (GZipStream gzip = new GZipStream(outputStream, CompressionMode.Compress))
            {
                gzip.Write(data, 0, data.Length);
            }
            return outputStream.ToArray();
        }
    }
}