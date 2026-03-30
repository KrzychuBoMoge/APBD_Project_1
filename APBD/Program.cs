using APBD.Domain.Entities.Equipment;
using APBD.Domain.Enums;
using APBD.Entities;

new Laptop("Dell");
new Laptop("Dell");
new Laptop("Dell");
Projectior projectior = new Projectior("HP");
Camera Camera = new Camera("Camera", Resolution.FullHD, true);
Projectior projectior2 = new Projectior("Sony", Resolution._4K, ProjectorTechnology.LCOS);

Console.WriteLine(projectior.getObjectId().ToString());

Console.WriteLine(Camera.getResolution().ToString());
Console.WriteLine(Camera.getObjectId().ToString());

Console.WriteLine(projectior2.getObjectId().ToString());
Console.WriteLine(projectior2.getResolution().ToString());
Console.WriteLine(projectior2.getObjectId().ToString());
