namespace cs5APBD.Models.DTOs;

public class ComponentInPcDto
{
    public int Amount { get; set; }
    public ComponentDetailDto Component { get; set; } = null!;
}