using IHMS.Models;

namespace IHMS.Data
{
    public class DataSeeder
    {
        public static void SeedVaccines(AppDbContext context)
        {
            if (!context.VaccineDetails.Any())
            {
                var vaccines = new List<VaccineDetails>
                {
                    new VaccineDetails { VaccineName = "OPV & Pentavalent (DTP-HepB-Hib) – 1st dose", RecommendedAgeValue = 2, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "fIPV (Fractional IPV) – 1st dose", RecommendedAgeValue = 2, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "OPV & Pentavalent (DTP-HepB-Hib) – 2nd dose", RecommendedAgeValue = 4, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "fIPV (Fractional IPV) – 2nd dose", RecommendedAgeValue = 4, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "OPV & Pentavalent (DTP-HepB-Hib) – 3rd dose", RecommendedAgeValue = 6, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "MMR – 1st dose", RecommendedAgeValue = 9, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "Live JE – Single dose", RecommendedAgeValue = 12, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "OPV & DTP – 4th dose", RecommendedAgeValue = 18, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "MMR – 2nd dose", RecommendedAgeValue = 36, RecommendedAgeUnit = "Months", Notes = "" },
                    new VaccineDetails { VaccineName = "OPV & DT – 5th dose", RecommendedAgeValue = 60, RecommendedAgeUnit = "Months", Notes = "" }
                };

                context.VaccineDetails.AddRange(vaccines);
                context.SaveChanges();
            }
        }
    }
}
