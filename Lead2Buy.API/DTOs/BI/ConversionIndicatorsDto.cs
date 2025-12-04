using System;


namespace Lead2Buy.API.DTOs.BI
{
    /// <summary>
    /// Indicadores de conversão do funil.
    /// </summary>
    public class ConversionIndicatorsDto
    {
        public double ConversionRate { get; set; }
        public int AverageConversionTimeDays { get; set; }
        public double LossRate { get; set; }
        public string Stage { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
