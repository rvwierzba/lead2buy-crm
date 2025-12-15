using CsvHelper.Configuration;

namespace Lead2Buy.API.DTOs.Leads
{
    /// <summary>
    /// Mapeamento CSV para LeadImportDto usando CsvHelper.
    /// Permite nomes alternativos e campos opcionais.
    /// </summary>
    public class LeadImportDtoMap : ClassMap<LeadImportDto>
    {
        public LeadImportDtoMap()
        {
            Map(m => m.Name).Optional();
            Map(m => m.Phone).Optional();
            Map(m => m.Email).Optional();
            Map(m => m.Source).Optional();

            Map(m => m.Gender).Optional();
            Map(m => m.DateOfBirth).Optional();

            Map(m => m.Cep).Optional();
            Map(m => m.Street).Optional();
            Map(m => m.Number).Optional();
            Map(m => m.Neighborhood).Optional();
            Map(m => m.City).Optional();
            Map(m => m.State).Optional();

            Map(m => m.Observations).Optional();

            // ✅ Aceita tanto "FunnelStage" quanto "Status" no CSV
            Map(m => m.FunnelStage)
                .Name("FunnelStage", "Status")
                .Optional();
        }
    }
}
