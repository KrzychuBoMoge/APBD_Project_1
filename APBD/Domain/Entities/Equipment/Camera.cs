using APBD.Domain.Enums;

namespace APBD.Domain.Entities.Equipment;

public class Camera : Equipment
{
    private Resolution resolution = Resolution.Unknow;
    private bool hasMicrophone  = false;
    public Camera(string name) : base(name)
    {
        setEquipmentType(EquipmentType.Camera);
    }

     
    public Camera(String name, Resolution resolution, bool hasMicrophone) : base(name)
    {
        setEquipmentType(EquipmentType.Camera);
        this.resolution = resolution;
        this.hasMicrophone = hasMicrophone;
    }
    
    public Resolution getResolution()
    {
        return resolution;
    }
    public bool getHasMicrophone()
    {
        return hasMicrophone;
    }
    
}