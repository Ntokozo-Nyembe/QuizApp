namespace Quiz.Models
{
    public class Question
    {
        public string Topic { get; set; }
        public string Text { get; set; }
        public string Answer { get; set; }

        public Question(string topic, string text, string answer)
        {
            Topic = topic;
            Text = text;
            Answer = answer;
        }
    }
}
