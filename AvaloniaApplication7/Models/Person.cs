using System;

namespace AvaloniaApplication7.ViewModels;

public class Person
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
}