using APBD.Domain.Enums;

namespace APBD.Domain.Entities.Equipment;

public class Camera : Equipment
{
    private Resolution resolution = Resolution.Unidentify;
    private bool hasMicrophone  = false;
    public Camera(string name) : base(name)
    {
        
    }

     
    public Camera(String name, Resolution resolution, bool hasMicrophone) : base(name)
    {
        setResolution(resolution);
        setHasMicrophone(hasMicrophone);
    }

    private void setResolution(Resolution resolution)
    {
        this.resolution = resolution;
    }
    public Resolution getResolution()
    {
        return resolution;
    }
    public bool getHasMicrophone()
    {
        return hasMicrophone;
    }
    private void setHasMicrophone(bool hasMicrophone){
        this.hasMicrophone = hasMicrophone;
        
    }
}