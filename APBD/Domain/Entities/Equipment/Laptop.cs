using APBD.Domain.Enums;

namespace APBD.Domain.Entities.Equipment;

public class Laptop : Equipment
{
    private String serialNumber = String.Empty;
    private String inventoryNumber = String.Empty;
    public Laptop(string name) : base(name)
    {
        setEquipmentType(EquipmentType.Laptop);
    }

    public Laptop(string name, String serialNumber, String inventoryNumber) : base(name)
    {
        setEquipmentType(EquipmentType.Laptop);
        this.serialNumber = serialNumber;
        this.inventoryNumber = inventoryNumber;
    }
    
    public String getSerialNumber(){return serialNumber;}
    public String getInventoryNumber(){return inventoryNumber;}
    
}