namespace AgenciaDeTurismo.Services
{
    public class LoggerService
    {
        private static List<string> MemoryLogs = new List<string>();

        public void LogToConsole(string message)
        {
            Console.WriteLine(message);
        }
        public void LogToFile(string message) 
        {
            string caminhoArquivo = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logs.txt");
            System.IO.File.AppendAllText(caminhoArquivo, $"Log registrado {DateTime.Now}: {message}{Environment.NewLine}");
        }

        public void LogToMemory(string message)
        {
            MemoryLogs.Add($"Log registrado {DateTime.Now}: {message}\n");
        }
    }
}
