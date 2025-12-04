using System;
// DTOs/Dashboard/LeadsOverTimeDto.cs


namespace Lead2Buy.API.DTOs.Dashboard
{
    /// <summary>
    /// Representa a quantidade de leads criados em um período (mês/ano).
    /// </summary>
    public class LeadsOverTimeDto
    {
        /// <summary>
        /// Mês/ano no formato "MMM/yy" (ex: "Nov/25").
        /// </summary>
        public string Date { get; set; } = string.Empty;

        /// <summary>
        /// Total de leads no período.
        /// </summary>
        public int Count { get; set; }
    }
}
