namespace AIMultiAgentWebApp.Models
{
    public class HotelService
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Hours { get; set; }

        // Embedding
        public float[] Embedding { get; set; }
    }
}
