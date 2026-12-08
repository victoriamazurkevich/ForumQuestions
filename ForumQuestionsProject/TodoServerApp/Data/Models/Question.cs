namespace TodoServerApp.Data.Models
{
    // Вопрос, который пользователь добавляет на форум.
    public class Question
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public ForumUser Author { get; set; } = new ForumUser();
        public int Rating { get; set; }
        public bool IsHidden { get; set; }
        public List<Answer> Answers { get; set; } = new List<Answer>();
    }
}
