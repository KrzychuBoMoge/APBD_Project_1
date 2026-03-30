using APBD.Domain.Enums;

namespace APBD.Domain.Entities.Equipment;

public class Projector : Equipment
{
    private readonly Resolution resolution = Resolution.Unknow;
    private readonly ProjectorTechnology technology = ProjectorTechnology.Uknow;

    public Projector(string name) : base(name)
    {       
        setEquipmentType(EquipmentType.Projector);
    }

    public Projector(String name, Resolution resolution, ProjectorTechnology technology) : base(name)
    {
        setEquipmentType(EquipmentType.Projector);
        this.resolution = resolution;
        this.technology =  technology;
    }
    
    public Resolution getResolution(){return resolution;}
    public ProjectorTechnology getProjectorTechnology(){return technology;}
}