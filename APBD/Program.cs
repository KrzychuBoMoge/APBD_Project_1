using System.Diagnostics;
using APBD.Domain.Enums;
using APBD.Domain.Exception;
using APBD.System;

Service service = new Service();

service.createEmployee("Adam", "Nowak");
service.createEmployee("Dawid", "Nowak");

service.createStudent("Jakub", "Jakubiak");
service.createStudent("Adam", "Jakubiak");
service.createStudent("Dawid", "Jakubiak");

service.createLaptop("Dell");
service.createLaptop("Lenovo", "7dkkem329", "LAP001");
service.createProjector("Sony");
service.createProjector("Sony", Resolution._4K, ProjectorTechnology.LCOS);
service.createCamera("Microsoft");
service.createCamera("Microsoft", Resolution._4K, true);

service.loan("Jakub Jakubiak", 
    "Adam Nowak", 
    0, 
    DateTime.Today, 
    5);
try
{
    service.loan("Jakub Jakubiak",
        "Adam Nowak",
        0,
        DateTime.Today,
        5);
}
catch (EquipmentExcludedFromRental e)
{
    Console.WriteLine("Equipment excluded from rental");
}

service.returned(0);

service.showAllLoans();
