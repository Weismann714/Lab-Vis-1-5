using System.Collections.Specialized;
using FilmCatalog.Models;

namespace FilmCatalog.Services;

public interface IFilmService
{
    event NotifyCollectionChangedEventHandler? Changed;
    Film[] Snapshot();
    Film? Find(int id);
    int Add(Film film);
    bool Update(Film film);
    bool Delete(int id);
}
