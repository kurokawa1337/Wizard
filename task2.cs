using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
using var context = new HogwartsDbContext();

var newWizards = new List<Wizard>
{
    new Wizard { Name = "Гаррі Поттер", House = "Грифіндор", EnrollmentYear = 1991 },
    new Wizard { Name = "Герміона Грейнджер", House = "Грифіндор", EnrollmentYear = 1991 },
    new Wizard { Name = "Рон Візлі", House = "Грифіндор", EnrollmentYear = 1991 },
    new Wizard { Name = "Драко Мелфой", House = "Слизерин", EnrollmentYear = 1991 },
    new Wizard { Name = "Луна Лавґуд", House = "Рейвенклов", EnrollmentYear = 1992 }
};

context.Wizards.AddRange(newWizards);
context.SaveChanges();

Console.WriteLine("--- Усі чарівники в базі ---");
foreach (var w in context.Wizards.ToList())
{
    Console.WriteLine($"{w.Name} - {w.House} ({w.EnrollmentYear})");
}

Console.WriteLine("\n--- Чарівники з Грифіндору ---");

var gryffindors = context.Wizards
    .Where(w => w.House == "Грифіндор")
    .ToList();

foreach (var wizard in gryffindors)
{
    Console.WriteLine($"Ім'я: {wizard.Name}, Рік вступу: {wizard.EnrollmentYear}");
}

var ron = context.Wizards.FirstOrDefault(w => w.Name == "Рон Візлі");

if (ron != null)
{
    ron.EnrollmentYear = 1992;
    context.SaveChanges();
    
    Console.WriteLine("\n[Успіх] Рік вступу Рона Візлі оновлено на 1992.");
}