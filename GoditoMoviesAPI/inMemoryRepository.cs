using GoditoMoviesAPI.Entities;

namespace GoditoMoviesAPI.IRepository //project --> add class --> inMemoryRepository
{
    public class inMemoryRepository : IGenreRepository
    {
        private List<Genre> _genres = new List<Genre>
            {
                new Genre{ Id = 1, Name="Pirates of the Carribean"},
                new Genre{ Id = 2, Name="Avengers: Endgame"}
            };

        public List<Genre> GetAllGenres() {
            return _genres;
        }

        public async Task<Genre?> GetById(int id) {
            await Task.Delay(TimeSpan.FromSeconds(1));
            return _genres.FirstOrDefault(m => m.Id == id);
        }

        public List<Genre> GetByTitle(string title) {
            return _genres.FindAll(m => m.Name.ToLower().Contains(title.ToLower()));
        }

        public List<Genre> Create(Genre movie) { 
            _genres.Add(movie);
            return _genres;
        }

        public bool Exists(string name) {
            return _genres.Any(g => g.Name.ToLower() == name.ToLower());
        }
    }// inMemoryRepository class end
}
