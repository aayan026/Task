using System;
using System.Collections.Generic;

namespace Task_hw.Models;

public partial class AuthorsLibrary
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public virtual ICollection<BooksLibrary> BooksLibraries { get; set; } = new List<BooksLibrary>();
}
