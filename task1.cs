using System;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;

using var context = new HogwartsDbContext();

var wizards = context.Wizards
    .Include(w => w.Wand) 
    .ToList();

foreach (var wizard in wizards)
{
    string wandMaterial = wizard.Wand?.CoreMaterial ?? "Немає палички";
    Console.WriteLine($"Wizard: {wizard.Name}, House: {wizard.House}, Wand: {wandMaterial}");
}