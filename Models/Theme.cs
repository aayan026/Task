using System;
using System.Collections.Generic;

namespace Task_hw.Models;

public partial class Theme
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<BooksLibrary> BooksLibraries { get; set; } = new List<BooksLibrary>();
}
