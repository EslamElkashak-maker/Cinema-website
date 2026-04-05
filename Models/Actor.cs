namespace Cinema_website.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Bio { get; set; }

        public List<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
    }
}
