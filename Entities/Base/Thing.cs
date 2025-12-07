namespace DelvinPakhshBackend.Entities.Base
{
    public abstract class Thing
    {
        public int Id { get; set; }
        public string Guid { get; set; } = System.Guid.NewGuid().ToString();
    }
}