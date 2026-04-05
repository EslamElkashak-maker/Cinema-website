namespace Cinema_website.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool Status { get; set; }
        public List<Movie> Movies { get; set; } = new List<Movie>();
    }
}
