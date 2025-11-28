namespace Lead2Buy.API.Dtos.Funnel
{
    public class FunnelStageDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class CreateFunnelStageDto
    {
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
    }

    public class UpdateFunnelStageDto
    {
        public string Name { get; set; } = string.Empty;
        public int Order { get; set; }
    }
}
