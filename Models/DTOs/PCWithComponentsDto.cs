namespace cs5APBD.Models.DTOs;

public class PcWithComponentsDto : PcResponseDto
{
    public List<ComponentInPcDto> Components { get; set; } = new();
}