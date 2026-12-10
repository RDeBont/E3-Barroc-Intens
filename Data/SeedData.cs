using System;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace E3_Barroc_Intens.Data
{

    // Test data. Password for all accounts: Welkom123! (BCrypt)
    public static class SeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            SeedUsers(modelBuilder);
            SeedProducts(modelBuilder);
            SeedCustomers(modelBuilder);
            SeedContracts(modelBuilder);
            SeedContractLines(modelBuilder);
        }

        private static void SeedUsers(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Beheerder", Username = "admin", Role = Role.Admin, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
               
                new User { Id = 2, Name = "Joris Pulles", Username = "joris", Role = Role.Sales, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 3, Name = "Maarten Pulles", Username = "maarten", Role = Role.Finance, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 4, Name = "John Vrees", Username = "john", Role = Role.Purchasing, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 5, Name = "Simon Nagelkerke", Username = "simon", Role = Role.Planner,  PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 6, Name = "Guillaume de Randamie", Username = "guillaume", Role = Role.Sales, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 7, Name = "Annemie Meijaard", Username = "annemie", Role = Role.Sales, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 8, Name = "Ingeborg van Lier", Username = "ingeborg", Role = Role.Finance, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 9, Name = "Ashley van de Sluis", Username = "ashley", Role = Role.Finance, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 10, Name = "Evelien Rosse", Username = "evelien", Role = Role.Purchasing, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 11, Name = "Max Roerdomp", Username = "max", Role = Role.Purchasing, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 12, Name = "Jimmy Choi", Username = "jimmy", Role = Role.Planner, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 13, Name = "Muhammad Demir", Username = "muhammad", Role = Role.Technician, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 14, Name = "Paul Machielsen", Username = "paul", Role = Role.Technician, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 15, Name = "Cindy Passier", Username = "cindy", Role = Role.Technician, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                new User { Id = 16, Name = "Piotr Loszarowski", Username = "piotr", Role = Role.Technician, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!") },
                // Inactief account om het inloggen mee te testen
                new User { Id = 17, Name = "Henk Oud", Username = "henk", Role = Role.Sales, PasswordHash = BCrypt.Net.BCrypt.HashPassword("Welkom123!"), IsActive = false }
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

        // Offertes. De Id's beginnen bij 1001, zodat ze niet botsen met offertes die je zelf al hebt gemaakt.
        private static void SeedContracts(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contract>().HasData(
                // Concept
                new Contract { Id = 1001, CustomerId = 3, UserId = 2, QuoteDate = new DateTime(2026, 12, 8), Status = QuoteStatus.Draft },
                new Contract { Id = 1002, CustomerId = 1, UserId = 6, QuoteDate = new DateTime(2026, 12, 4), Status = QuoteStatus.Draft },

                // Verstuurd
                new Contract { Id = 1003, CustomerId = 4, UserId = 6, QuoteDate = new DateTime(2026, 12, 1), Status = QuoteStatus.Sent },
                new Contract { Id = 1004, CustomerId = 2, UserId = 7, QuoteDate = new DateTime(2026, 11, 24), Status = QuoteStatus.Sent },

                // Geaccepteerd
                new Contract { Id = 1005, CustomerId = 1, UserId = 7, QuoteDate = new DateTime(2026, 11, 13), Status = QuoteStatus.Accepted },

                // Afgewezen
                new Contract { Id = 1006, CustomerId = 2, UserId = 2, QuoteDate = new DateTime(2026, 10, 29), Status = QuoteStatus.Rejected }
            );
        }

        // Offerteregels. De machines hebben een prijs per maand én eenmalige installatiekosten, de koffiebonen alleen een prijs.
        private static void SeedContractLines(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ContractLine>().HasData(
                // Offerte 1001: € 1.806,00 per maand, € 750,00 eenmalig
                new ContractLine { Id = 1001, ContractId = 1001, ProductId = 3, Quantity = 2, AgreedPrice = 799m },
                new ContractLine { Id = 1002, ContractId = 1001, ProductId = 7, Quantity = 10, AgreedPrice = 20.80m },

                // Offerte 1002: alleen koffiebonen, dus geen eenmalige kosten
                new ContractLine { Id = 1003, ContractId = 1002, ProductId = 5, Quantity = 6, AgreedPrice = 21.60m },
                new ContractLine { Id = 1004, ContractId = 1002, ProductId = 8, Quantity = 4, AgreedPrice = 27.80m },

                // Offerte 1003: € 607,00 per maand, € 289,00 eenmalig
                new ContractLine { Id = 1005, ContractId = 1003, ProductId = 1, Quantity = 1, AgreedPrice = 499m },
                new ContractLine { Id = 1006, ContractId = 1003, ProductId = 5, Quantity = 5, AgreedPrice = 21.60m },

                // Offerte 1004: drie regels
                new ContractLine { Id = 1007, ContractId = 1004, ProductId = 2, Quantity = 1, AgreedPrice = 599m },
                new ContractLine { Id = 1008, ContractId = 1004, ProductId = 6, Quantity = 3, AgreedPrice = 23.20m },
                new ContractLine { Id = 1009, ContractId = 1004, ProductId = 7, Quantity = 4, AgreedPrice = 20.80m },

                // Offerte 1005: de machine heeft een lagere, afgesproken prijs (normaal € 999,00)
                new ContractLine { Id = 1010, ContractId = 1005, ProductId = 4, Quantity = 1, AgreedPrice = 949m },
                new ContractLine { Id = 1011, ContractId = 1005, ProductId = 8, Quantity = 8, AgreedPrice = 27.80m },
                new ContractLine { Id = 1012, ContractId = 1005, ProductId = 6, Quantity = 4, AgreedPrice = 23.20m },

                // Offerte 1006: twee machines
                new ContractLine { Id = 1013, ContractId = 1006, ProductId = 2, Quantity = 2, AgreedPrice = 599m },
                new ContractLine { Id = 1014, ContractId = 1006, ProductId = 1, Quantity = 1, AgreedPrice = 499m }
            );
        }
    }
}