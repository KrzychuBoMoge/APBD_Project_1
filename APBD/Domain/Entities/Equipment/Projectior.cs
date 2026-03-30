using APBD.Domain.Enums;

namespace APBD.Domain.Entities.Equipment;

public class Projectior : Equipment
{
    private readonly Resolution resolution = Resolution.Unknow;
    private readonly ProjectorTechnology technology = ProjectorTechnology.Uknow;

    public Projectior(string name) : base(name)
    {       
    }

    public Projectior(String name, Resolution resolution, ProjectorTechnology technology) : base(name)
    {
        this.resolution = resolution;
        this.technology =  technology;
    }
    
    public Resolution getResolution(){return resolution;}
    public ProjectorTechnology getProjectorTechnology(){return technology;}
}