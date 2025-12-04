using System;


namespace Lead2Buy.API.DTOs.Dashboard
{
    /// <summary>
    /// Representa a performance de geração de leads por fonte de origem.
    /// </summary>
    public class PerformanceBySourceDto
    {
        /// <summary>
        /// Fonte de origem do lead (ex: Google Ads, Instagram, etc.).
        /// </summary>
        public string Source { get; set; } = string.Empty;

        /// <summary>
        /// Quantidade de leads provenientes dessa fonte.
        /// </summary>
        public int Count { get; set; }
    }
}
