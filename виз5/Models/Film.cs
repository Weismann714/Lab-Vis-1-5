using System.ComponentModel.DataAnnotations;

namespace FilmCatalog.Models;

public sealed class Film
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название фильма.")]
    [StringLength(120, ErrorMessage = "Название длиннее 120 символов.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Введите имя режиссёра.")]
    [StringLength(100, ErrorMessage = "Имя длиннее 100 символов.")]
    public string Director { get; set; } = "";

    [Range(1888, 2100, ErrorMessage = "Укажите год от 1888 до 2100.")]
    public int Year { get; set; } = DateTime.Today.Year;

    [Range(1, 10, ErrorMessage = "Укажите рейтинг от 1 до 10.")]
    public int Rating { get; set; } = 1;

    public Film Copy() => (Film)MemberwiseClone();
}
