namespace Quiz.Services
{
    public static class ScoreService
    {
        private static string filePath = "highscores.txt";

        public static void SaveScore(double percentage)
        {
            string record = $"{DateTime.Now}: {percentage:F2}%";
            File.AppendAllText(filePath, record + Environment.NewLine);
        }
    }
}
