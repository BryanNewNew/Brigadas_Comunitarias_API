namespace ControlDeBrigadas.API.Dtos.Brigadas
{
    public class BrigadaByIdDto
    {
    public string? BrigadaType { get; set; }
    public string? Description { get; set; }    
    public int  MembersCount { get; set; }
    public bool Active { get; set; }
    
    }
}