namespace TodoServerApp.Data.Models
{
    // Ответ на вопрос.
    public class Answer
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public string Text { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public ForumUser Author { get; set; } = new ForumUser();
        public int Rating { get; set; }
        public bool IsHidden { get; set; }
    }
}
