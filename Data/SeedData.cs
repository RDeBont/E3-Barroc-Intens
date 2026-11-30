using System;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace E3_Barroc_Intens.Data
{
    // Test data. Password for all accounts: Welkom123!
    public static class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            SeedUsers(modelBuilder);
            SeedProducts(modelBuilder);
            SeedCustomers(modelBuilder);
        }

        private static void SeedUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Beheerder", Username = "admin", Role = Role.Admin, PasswordHash = "100000.r/PE/pviIkiGgDcWFq34UQ==.clYngbyeCR7q98fT+ojeHlfVN5NUIFQWgVFMl3SHuNc=" },
                new User { Id = 2, Name = "Joris Pulles", Username = "joris", Role = Role.Head, PasswordHash = "100000.LP/YuMmQE5Kl5nzJFNB8QQ==.KJjW95Og2uJLAAFjcRvnVWtcC+TkQHtRgAs76arr2fo=" },
                new User { Id = 3, Name = "Maarten Pulles", Username = "maarten", Role = Role.Head, PasswordHash = "100000.UDIBUjypaiuVeixbisx4wA==.+zOIY0F/o4zKQXpCFBW/Nk46e3EXupEwZqBbM9ApzlQ=" },
                new User { Id = 4, Name = "John Vrees", Username = "john", Role = Role.Head, PasswordHash = "100000.Rpdo13XhII3pzm8BR36RsA==.hVH7zHCvuq+cp3dHIYihzTKRWeoIpmiFgPMu6aMvtA0=" },
                new User { Id = 5, Name = "Simon Nagelkerke", Username = "simon", Role = Role.Head, PasswordHash = "100000.AI4/d9x8njT6a0z0YkG6fg==.TrRUNTV5DJfk9UgN3Xb3qNhyokpT4mubcubk+tGgo4s=" },
                new User { Id = 6, Name = "Guillaume de Randamie", Username = "guillaume", Role = Role.Sales, PasswordHash = "100000.3CPADBSqblFjTbe7r1WTig==.MpEVMgfElywuAi0AiPClgu8K/sgT2OYrb04R/alepu8=" },
                new User { Id = 7, Name = "Annemie Meijaard", Username = "annemie", Role = Role.Sales, PasswordHash = "100000.B0WnjD1u5wNW3o1hmN1JIg==.88xyhxOCWPDLgvUZEspZETWryeiRxprQy0YWvAhWHRQ=" },
                new User { Id = 8, Name = "Ingeborg van Lier", Username = "ingeborg", Role = Role.Finance, PasswordHash = "100000.2mDmSVOxusPhV+353bP5fw==.hEzGwWyZzfFbiPoPdWmbR+xIZ0MgQG2tXRAa8zIzYKo=" },
                new User { Id = 9, Name = "Ashley van de Sluis", Username = "ashley", Role = Role.Finance, PasswordHash = "100000.eBfn/qCBeAFV6tw8aGZOVQ==.UhH/k/Pn07F564WG8FfIgdyFyOCI79nUy8q2ymuofp0=" },
                new User { Id = 10, Name = "Evelien Rosse", Username = "evelien", Role = Role.Purchasing, PasswordHash = "100000.NxBWLqEd7iOB/+RvZ87A6g==.Pb8TPjcza5CjyiM2petVPyUb8NCDrBpz+0kxaqaYlH8=" },
                new User { Id = 11, Name = "Max Roerdomp", Username = "max", Role = Role.Purchasing, PasswordHash = "100000.EdwpdJ5+0Y/JaOPiBhRtnA==.Ru9kNxe4mcdca/X75LDzUE27yXcVgvL9/KG3kSXCiA8=" },
                new User { Id = 12, Name = "Jimmy Choi", Username = "jimmy", Role = Role.Planner, PasswordHash = "100000.ErRmY+pEXviHeFPiyVStvw==.UQKx4KORDmNo1XK73S8LMZEj+trd9wdVucNgw0C2Vb4=" },
                new User { Id = 13, Name = "Muhammad Demir", Username = "muhammad", Role = Role.Technician, PasswordHash = "100000.LqkgLYQJ53eFgu/HcDVqsQ==.Bd+wImzL80Vvc7cOW58Gnb2W3PN0MAXlIWEaH3pqksY=" },
                new User { Id = 14, Name = "Paul Machielsen", Username = "paul", Role = Role.Technician, PasswordHash = "100000.eD+nLxy+B2SDFMx+VYNB2w==.CNIVcwR/1EhaH87aHSzmpj2DKWp/Rnh4+Rs0BmRnIqg=" },
                new User { Id = 15, Name = "Cindy Passier", Username = "cindy", Role = Role.Technician, PasswordHash = "100000.NG/jWd5tI8o6wv823NIqRQ==.YfMbRk+iR54reZJoiaK5i5AB6ggUe2UBoDPb4mh4mdY=" },
                new User { Id = 16, Name = "Piotr Loszarowski", Username = "piotr", Role = Role.Technician, PasswordHash = "100000.ELNDsYLXbNdF3YwLM+sq4A==.YxW6/Xo8wMJ4zJU/ZG2VbgPTUuAnayA3FzfSISmOR84=" },
                // Inactive account to test login
                new User { Id = 17, Name = "Henk Oud", Username = "henk", Role = Role.Sales, PasswordHash = "100000.vbn1T0uGwvZXKbyAnoUCcw==.F/Hf1+BCJgNIpBr5gvkXU6TyTn3NCLQakdbUKzfiWPg=", IsActive = false }
            );
        }

        private static void SeedProducts(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                // Coffee machines (price = lease per month)
                new Product { Id = 1, ProductCode = "S234FREKT", Name = "Barroc Intens Italian Light", Brand = "Barroc Intens", Category = ProductCategory.CoffeeMachines, Unit = "per month", PriceExclVat = 499m, VatPercentage = 21m, InstallationCost = 289m, Stock = 8, Description = "Entry-level model, without bean grinder." },
                new Product { Id = 2, ProductCode = "S234KNDPF", Name = "Barroc Intens Italian", Brand = "Barroc Intens", Category = ProductCategory.CoffeeMachines, Unit = "per month", PriceExclVat = 599m, VatPercentage = 21m, InstallationCost = 289m, Stock = 6, Description = "Standard model, without bean grinder." },
                new Product { Id = 3, ProductCode = "S234NNBMV", Name = "Barroc Intens Italian Deluxe", Brand = "Barroc Intens", Category = ProductCategory.CoffeeMachines, Unit = "per month", PriceExclVat = 799m, VatPercentage = 21m, InstallationCost = 375m, Stock = 4, Description = "With built-in coffee bean grinder." },
                new Product { Id = 4, ProductCode = "S234MMPLA", Name = "Barroc Intens Italian Deluxe Special", Brand = "Barroc Intens", Category = ProductCategory.CoffeeMachines, Unit = "per month", PriceExclVat = 999m, VatPercentage = 21m, InstallationCost = 375m, Stock = 3, Description = "Top model with built-in coffee bean grinder." },

                // Coffee beans (price per kg)
                new Product { Id = 5, ProductCode = "S239KLIUP", Name = "Espresso Beneficio", Brand = "Barroc Intens", Category = ProductCategory.CoffeeBeans, Unit = "per kg", PriceExclVat = 21.60m, VatPercentage = 9m, Stock = 40, Description = "Accessible, smooth coffee from the Matagalpa region in Nicaragua." },
                new Product { Id = 6, ProductCode = "S239MNKLL", Name = "Yellow Bourbon Brasil", Brand = "Barroc Intens", Category = ProductCategory.CoffeeBeans, Unit = "per kg", PriceExclVat = 23.20m, VatPercentage = 9m, Stock = 25, Description = "Rare coffee from the original Bourbon plant with yellow berries." },
                new Product { Id = 7, ProductCode = "S239IPPSD", Name = "Espresso Roma", Brand = "Barroc Intens", Category = ProductCategory.CoffeeBeans, Unit = "per kg", PriceExclVat = 20.80m, VatPercentage = 9m, Stock = 40, Description = "Italian espresso with a strong character and an aromatic finish." },
                new Product { Id = 8, ProductCode = "S239EVVFS", Name = "Red Honey Honduras", Brand = "Barroc Intens", Category = ProductCategory.CoffeeBeans, Unit = "per kg", PriceExclVat = 27.80m, VatPercentage = 9m, Stock = 15, Description = "Extra sweet coffee, dried using the honey method." },

                // Maintenance parts (price per piece)
                new Product { Id = 9, ProductCode = "OND-001", Name = "Rubber (10 mm)", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 0.39m, VatPercentage = 21m, Stock = 50 },
                new Product { Id = 10, ProductCode = "OND-002", Name = "Rubber (14 mm)", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 0.45m, VatPercentage = 21m, Stock = 50 },
                new Product { Id = 11, ProductCode = "OND-003", Name = "Hose", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 4.45m, VatPercentage = 21m, Stock = 20 },
                new Product { Id = 12, ProductCode = "OND-004", Name = "Power supply", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 68.69m, VatPercentage = 21m, Stock = 5 },
                new Product { Id = 13, ProductCode = "OND-005", Name = "Descaler", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 4.00m, VatPercentage = 21m, Stock = 30 },
                new Product { Id = 14, ProductCode = "OND-006", Name = "Water filter", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 299.45m, VatPercentage = 21m, Stock = 1 }, // almost out of stock
                new Product { Id = 15, ProductCode = "OND-007", Name = "Reservoir sensor", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 89.99m, VatPercentage = 21m, Stock = 6 },
                new Product { Id = 16, ProductCode = "OND-008", Name = "Drip stop", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 122.43m, VatPercentage = 21m, Stock = 0 }, // out of stock
                new Product { Id = 17, ProductCode = "OND-009", Name = "Electric pump", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 478.59m, VatPercentage = 21m, Stock = 2 }, // almost out of stock
                new Product { Id = 18, ProductCode = "OND-010", Name = "Gear 110mm", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 5.45m, VatPercentage = 21m, Stock = 15 },
                new Product { Id = 19, ProductCode = "OND-011", Name = "Gear 70mm", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 5.25m, VatPercentage = 21m, Stock = 15 },
                new Product { Id = 20, ProductCode = "OND-012", Name = "Grinder motor", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 119.20m, VatPercentage = 21m, Stock = 4 },
                new Product { Id = 21, ProductCode = "OND-013", Name = "Sieve", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 28.80m, VatPercentage = 21m, Stock = 10 },
                new Product { Id = 22, ProductCode = "OND-014", Name = "Cleaning tablets", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 3.45m, VatPercentage = 21m, Stock = 60 },
                new Product { Id = 23, ProductCode = "OND-015", Name = "Cleaning brushes", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 8.45m, VatPercentage = 21m, Stock = 25 },
                new Product { Id = 24, ProductCode = "OND-016", Name = "Descaling pipe", Category = ProductCategory.MaintenanceParts, Unit = "per piece", PriceExclVat = 21.70m, VatPercentage = 21m, Stock = 8 }
            );
        }

        private static void SeedCustomers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().HasData(
                // Customers (with customer number)
                new Customer
                {
                    Id = 1,
                    CustomerNumber = "15",
                    Name = "Café De Kroon",
                    Phone = "076 123 4567",
                    Email = "info@dekroon.nl",
                    IsCustomer = true,
                    VisitStreet = "Grote Markt",
                    VisitHouseNumber = "3",
                    VisitPostalCode = "4811 XA",
                    VisitCity = "Breda",
                    InvoiceStreet = "Grote Markt",
                    InvoiceHouseNumber = "3",
                    InvoicePostalCode = "4811 XA",
                    InvoiceCity = "Breda",
                    BkrChecked = true,
                    BkrCheckedAt = new DateTime(2026, 11, 12),
                    BkrCheckedById = 8
                },
                new Customer
                {
                    Id = 2,
                    CustomerNumber = "16",
                    Name = "Bistro Jan",
                    Phone = "0164 234 567",
                    Email = "jan@bistrojan.nl",
                    IsCustomer = true,
                    VisitStreet = "Markt",
                    VisitHouseNumber = "12",
                    VisitPostalCode = "4611 GW",
                    VisitCity = "Bergen op Zoom",
                    InvoiceStreet = "Postbus",
                    InvoiceHouseNumber = "88",
                    InvoicePostalCode = "4600 AB",
                    InvoiceCity = "Bergen op Zoom",
                    BkrChecked = true,
                    BkrCheckedAt = new DateTime(2026, 6, 10),
                    BkrCheckedById = 9
                },

                // Prospects (no customer number, no BKR check yet)
                new Customer
                {
                    Id = 3,
                    Name = "Hotel Zuid",
                    Phone = "013 345 6789",
                    Email = "receptie@hotelzuid.nl",
                    IsCustomer = false,
                    VisitStreet = "Stationsplein",
                    VisitHouseNumber = "1",
                    VisitPostalCode = "5038 CA",
                    VisitCity = "Tilburg",
                    InvoiceStreet = "Stationsplein",
                    InvoiceHouseNumber = "1",
                    InvoicePostalCode = "5038 CA",
                    InvoiceCity = "Tilburg"
                },
                new Customer
                {
                    Id = 4,
                    Name = "Lunchroom Bas",
                    Phone = "0165 456 789",
                    Email = "bas@lunchroombas.nl",
                    IsCustomer = false,
                    VisitStreet = "Kade",
                    VisitHouseNumber = "4",
                    VisitPostalCode = "4703 GA",
                    VisitCity = "Roosendaal",
                    InvoiceStreet = "Kade",
                    InvoiceHouseNumber = "4",
                    InvoicePostalCode = "4703 GA",
                    InvoiceCity = "Roosendaal"
                }
            );
        }
    }
}