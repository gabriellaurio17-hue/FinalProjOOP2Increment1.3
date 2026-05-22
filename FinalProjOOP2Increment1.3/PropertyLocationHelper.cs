using System;
using System.Collections.Generic;

namespace FinalProjOOP2Increment1._3
{
    public static class PropertyLocationHelper
    {
        private static readonly Random random = new Random();

        // House and Lot - Location Categories
        private static readonly List<string> houseAndLotLocationCategories = new List<string>
        {
            "Cebu City",
            "Mandaue City",
            "Consolacion/Liloan"
        };

        // Condominium - Location Categories
        private static readonly List<string> condominiumLocationCategories = new List<string>
        {
            "Cebu IT Park",
            "Cebu Business Park",
            "Banilad",
            "Mabolo",
            "Mactan"
        };

        // Commercial Lot - Location Categories
        private static readonly List<string> commercialLotLocationCategories = new List<string>
        {
            "Cebu IT Park",
            "Cebu Business Park",
            "Banilad",
            "Mandaue",
            "Mactan",
            "SRP",
            "Downtown Cebu"
        };

        // Mapping of (PropertyType, LocationCategory) → SpecificLocation
        private static readonly Dictionary<string, Dictionary<string, string>> specificLocationMapping = new Dictionary<string, Dictionary<string, string>>
        {
            {
                "HouseAndLot", new Dictionary<string, string>
                {
                    { "Cebu City", "Mabolo Garden Village" },
                    { "Mandaue City", "Camella Homes Mandaue" },
                    { "Consolacion/Liloan", "Maria Luisa Subdivision" }
                }
            },
            {
                "Condominium", new Dictionary<string, string>
                {
                    { "Cebu IT Park", "The Persimmon" },
                    { "Cebu Business Park", "Ayala Center Cebu Condos" },
                    { "Banilad", "City Suites" },
                    { "Mabolo", "Horizon Residences" },
                    { "Mactan", "Shangri-La's Mactan Resort & Spa Residences" }
                }
            },
            {
                "CommercialLot", new Dictionary<string, string>
                {
                    { "Cebu IT Park", "Asiatown IT Park lots" },
                    { "Cebu Business Park", "Ayala Center Cebu commercial lots" },
                    { "Banilad", "Banilad Town Centre commercial lots" },
                    { "Mandaue", "North Reclamation Area (NRA) industrial lots" },
                    { "Mactan", "Mactan Export Zone (MEZ) lots" },
                    { "SRP", "SRP commercial waterfront lots" },
                    { "Downtown Cebu", "Colon Street commercial lots" }
                }
            }
        };

        public static List<string> GetLocationCategories(string propertyType)
        {
            switch (propertyType.ToLower())
            {
                case "houseandlot":
                case "house and lot":
                case "house":
                    return houseAndLotLocationCategories;

                case "condominium":
                case "condo":
                    return condominiumLocationCategories;

                case "commerciallot":
                case "commercial lot":
                case "commercial":
                    return commercialLotLocationCategories;

                default:
                    return new List<string> { "Cebu City" };
            }
        }

        public static string GetSpecificLocation(string propertyType, string locationCategory)
        {
            string normalizedPropertyType = NormalizePropertyType(propertyType);

            if (specificLocationMapping.TryGetValue(normalizedPropertyType, out var categoryMapping))
            {
                if (categoryMapping.TryGetValue(locationCategory, out string specificLocation))
                {
                    return specificLocation;
                }
            }

            // Fallback to category if no specific mapping found
            return locationCategory;
        }

        public static string GetAutoLocation(string propertyType)
        {
            var categories = GetLocationCategories(propertyType);
            return GetRandomLocation(categories);
        }

        private static string NormalizePropertyType(string propertyType)
        {
            if (string.IsNullOrWhiteSpace(propertyType))
                return "HouseAndLot";

            switch (propertyType.ToLower())
            {
                case "houseandlot":
                case "house and lot":
                case "house":
                    return "HouseAndLot";
                case "condominium":
                case "condo":
                    return "Condominium";
                case "commerciallot":
                case "commercial lot":
                case "commercial":
                    return "CommercialLot";
                default:
                    return "HouseAndLot";
            }
        }

        private static string GetRandomLocation(List<string> locations)
        {
            if (locations == null || locations.Count == 0)
                return "Cebu City";

            int index = random.Next(locations.Count);
            return locations[index];
        }
    }
}
