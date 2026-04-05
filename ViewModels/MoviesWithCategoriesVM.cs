namespace Cinema_website.ViewModels
{
    public class MoviesWithCategoriesVM
    {
        public IEnumerable<Movie> Movies { get; set; } = [];

        public Dictionary<string, int> CategoriesWithTotal { get; set; }= [];

    }
}
