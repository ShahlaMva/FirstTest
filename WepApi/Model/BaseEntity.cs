namespace WepApi.Model
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreateTime { get; set; }= DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
