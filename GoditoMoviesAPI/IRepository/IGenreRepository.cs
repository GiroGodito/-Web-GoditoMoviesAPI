using GoditoMoviesAPI.Entities;

namespace GoditoMoviesAPI.IRepository
{
    public interface IGenreRepository
    {
        List<Genre> GetAllGenres();
        Task<Genre?> GetById(int id);

        List<Genre> GetByTitle(string title);

        List<Genre> Create(Genre movie);

        public bool Exists(string name);
    }
}
