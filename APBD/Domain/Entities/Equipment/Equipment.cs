using APBD.Domain.Enums;

namespace APBD.Domain.Entities.Equipment;

public abstract class Equipment
{
    private static int ID = 0;
    private int objectId;
    private string name;
    private Status objectStatus = Status.ready;
    private EquipmentType equipmentType;
    public Equipment(String name)
    {
        objectId = getID();
        this.name = name;
    }

    private int getID()
    {
        return ID++;
    }

    public int getObjectId()
    {
        return objectId;
    }
    
    public void SetobjectStatus(Status status)
    {
        objectStatus = status;
    }
    
    public String getName(){
        return name;
    }
    
    protected void setEquipmentType(EquipmentType equipmentType)
    {
        this.equipmentType = equipmentType;
    }
    
    public EquipmentType getEquipmentType()
    {
        return equipmentType;
    }

    public Status getStatus()
    {
        return objectStatus;
    }
}