namespace ControlDeBrigadas.API.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; set; }

        public DateOnly CreateDate { get; set; }

        public DateOnly UpdateDate { get; set; }

        public bool Active { get; set; }
        
    }
}