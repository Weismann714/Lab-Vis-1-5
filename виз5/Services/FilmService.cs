using System.Collections.ObjectModel;
using System.Collections.Specialized;
using FilmCatalog.Models;

namespace FilmCatalog.Services;

public sealed class FilmService : IFilmService
{
    private readonly object gate = new();
    private readonly ObservableCollection<Film> films = new();
    private int nextId;

    public event NotifyCollectionChangedEventHandler? Changed;

    public FilmService()
    {
        films.CollectionChanged += (_, e) => Changed?.Invoke(this, e);
        Seed("Солярис", "Андрей Тарковский", 1972, 9);
        Seed("Курьер", "Карен Шахназаров", 1986, 8);
        Seed("Сталкер", "Андрей Тарковский", 1979, 9);
        Seed("Берегись автомобиля", "Эльдар Рязанов", 1966, 8);
        Seed("Кин-дза-дза!", "Георгий Данелия", 1986, 9);
    }

    private void Seed(string title, string director, int year, int rating) =>
        Add(new Film { Title = title, Director = director, Year = year, Rating = rating });

    public Film[] Snapshot()
    {
        lock (gate) return films.Select(f => f.Copy()).ToArray();
    }

    public Film? Find(int id)
    {
        lock (gate) return films.FirstOrDefault(f => f.Id == id)?.Copy();
    }

    public int Add(Film film)
    {
        lock (gate)
        {
            var copy = film.Copy();
            copy.Id = ++nextId;
            films.Add(copy);
            return copy.Id;
        }
    }

    public bool Update(Film film)
    {
        lock (gate)
        {
            var current = films.FirstOrDefault(f => f.Id == film.Id);
            if (current is null) return false;
            films[films.IndexOf(current)] = film.Copy();
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (gate)
        {
            var current = films.FirstOrDefault(f => f.Id == id);
            return current is not null && films.Remove(current);
        }
    }
}
