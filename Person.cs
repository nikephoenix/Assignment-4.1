using System;

public class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string MobilePhone { get; set; }
    public string WorkPhone { get; set; }
    public string Address { get; set; }

    // Use a display name for the dictionary key.
    public string FullName => $"{FirstName} {LastName}";
}