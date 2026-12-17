namespace GymManagementSystemOnline.Entities
{
    public abstract class BaseEntity //This Class Does Not Have DbSet And Does Not Convert To Table In Database
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ? UpdatedAt { get; set; }
    }
}
