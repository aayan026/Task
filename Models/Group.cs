using System;
using System.Collections.Generic;

namespace Task_hw.Models;

public partial class Group
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int IdFaculty { get; set; }

    public virtual Faculty IdFacultyNavigation { get; set; } = null!;

    public virtual ICollection<StudentsLibrary> StudentsLibraries { get; set; } = new List<StudentsLibrary>();
}
