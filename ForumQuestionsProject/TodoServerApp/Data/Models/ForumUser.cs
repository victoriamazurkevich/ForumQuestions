namespace TodoServerApp.Data.Models
{
    // Пользователь форума.
    public class ForumUser
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public bool IsModerator { get; set; }
    }
}
