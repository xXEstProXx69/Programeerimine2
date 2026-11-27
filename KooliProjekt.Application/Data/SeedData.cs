using System;
using System.Collections.Generic;
using System.Linq;
using KooliProjekt.Application.Authentication;

namespace KooliProjekt.Application.Data
{
    public static class SeedData
    {


        public static void Generate(ApplicationDbContext context)
        {
            if (!context.Customers.Any())
            {
                SeedCustomers(context);
                SeedProjects(context);
                SeedTasks(context);
                SeedWorklogs(context);
            }

            var admin = context.Customers
                .FirstOrDefault(c => c.CustomerName == "JaanTamm");

            if (admin != null)
            {
                admin.PasswordHash = PasswordHelper.Hash("Admin123!");
                admin.IsAdmin = true;
            }

            var regularUser = context.Customers
                .FirstOrDefault(c => c.CustomerName == "KatiKask");

            if (regularUser != null)
            {
                regularUser.PasswordHash = PasswordHelper.Hash("User123!");
                regularUser.IsAdmin = false;
            }

            context.SaveChanges();
        }



        private static void SeedCustomers(ApplicationDbContext context)
        {

            var customers = new List<Customer>()
            {

new Customer
{
    CustomerName = "AlarKaris",
    PasswordHash = PasswordHelper.Hash("Admin123!"),
    IsAdmin = true
},
new Customer
{
    CustomerName = "AllarJüri",
    PasswordHash = PasswordHelper.Hash("User123!"),
    IsAdmin = false
},
                new Customer { CustomerName = "MariTamm", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "JaanTamm", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "KatiKask", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "MartinSaar", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "LiisPärn", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "KarlMets", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "AnnaSepp", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "PeeterKukk", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "LauraIlves", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "RasmusRebane", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "HelenOja", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "MarkoPõder", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "EleriKuusk", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "AndresLepp", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "KristiMägi", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "SiimVaher", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "GreteAas", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "TaaviLill", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "PiretKivi", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "MartenHallik", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "EevaRand", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "TanelAru", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "SanderKaru", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "MerleSild", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "RobinPaju", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "KadriTeder", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "HenriKoppel", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "BirgitSalu", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "ErikPõld", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "SandraKoit", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "MihkelNurme", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "AnuKalda", PasswordHash = PasswordHelper.Hash("User123!") },
                new Customer { CustomerName = "RaulAas", PasswordHash = PasswordHelper.Hash("User123!") }

            };
            context.Customers.AddRange(customers);
            context.SaveChanges();


        }


        private static void SeedProjects(ApplicationDbContext context)
        {
            var projects = new List<Projekt>()
            {
                    new Projekt { Name = "Veebilehe arendus", CustomerId = 1 },
                    new Projekt { Name = "Mobiilirakendus", CustomerId = 2 },
                    new Projekt { Name = "Andmebaasi loomine", CustomerId = 3 },
                    new Projekt { Name = "Kodulehe uuendus", CustomerId = 4 },
                    new Projekt { Name = "E-poe arendus", CustomerId = 5 },
                    new Projekt { Name = "Kooli infosüsteem", CustomerId = 6 },
                    new Projekt { Name = "Projektihaldus", CustomerId = 7 },
                    new Projekt { Name = "Raamatukogu süsteem", CustomerId = 8 },
                    new Projekt { Name = "Õpilaste register", CustomerId = 9 },
                    new Projekt { Name = "Laohaldus", CustomerId = 10 },
                    new Projekt { Name = "Müügisüsteem", CustomerId = 11 },
                    new Projekt { Name = "Personalihaldus", CustomerId = 12 },
                    new Projekt { Name = "Arvete süsteem", CustomerId = 13 },
                    new Projekt { Name = "Broneerimisrakendus", CustomerId = 14 },
                    new Projekt { Name = "Tööaja arvestus", CustomerId = 15 },
                    new Projekt { Name = "Kliendiportaal", CustomerId = 16 },
                    new Projekt { Name = "Maksekeskkond", CustomerId = 17 },
                    new Projekt { Name = "Uudisteportaal", CustomerId = 18 },
                    new Projekt { Name = "Spordiklubi süsteem", CustomerId = 19 },
                    new Projekt { Name = "Restorani veebileht", CustomerId = 20 },
                    new Projekt { Name = "Reklaamikampaania", CustomerId = 21 },
                    new Projekt { Name = "Andmete analüüs", CustomerId = 22 },
                    new Projekt { Name = "Turunduse rakendus", CustomerId = 23 },
                    new Projekt { Name = "Dokumendihaldus", CustomerId = 24 },
                    new Projekt { Name = "Laenutussüsteem", CustomerId = 25 },
                    new Projekt { Name = "Õppekeskkond", CustomerId = 26 },
                    new Projekt { Name = "Ürituste kalender", CustomerId = 27 },
                    new Projekt { Name = "Töötajate register", CustomerId = 28 },
                    new Projekt { Name = "Tellimuste haldus", CustomerId = 29 },
                    new Projekt { Name = "Finantsarvestus", CustomerId = 30 },
                    new Projekt { Name = "Klienditeenindus", CustomerId = 31 },
                    new Projekt { Name = "Mobiilimäng", CustomerId = 32 },
                    new Projekt { Name = "Veebipood", CustomerId = 33 },
                    new Projekt { Name = "Tööülesannete haldus", CustomerId = 34 },
                    new Projekt { Name = "Ettevõtte infosüsteem", CustomerId = 35 }

            };
            context.Projekts.AddRange(projects);
            context.SaveChanges();
        }

        private static void SeedTasks(ApplicationDbContext context)
        {
            var tasks = new List<Task>()
            {

                new Task { Title = "Kujunduse loomine", Worker = "Jaan Tamme", ProjektId = 1},
                new Task { Title = "Andmebaasi seadistamine", Worker = "Vidrik Eler", ProjektId = 2},
                new Task { Title = "Veebilehe arendus", Worker = "Mari Tamm", ProjektId = 3},
                new Task { Title = "Rakenduse testimine", Worker = "Karl Mets", ProjektId = 4},
                new Task { Title = "Dokumentatsiooni koostamine", Worker = "Anna Sepp", ProjektId = 5},
                new Task { Title = "Kasutajaliidese loomine", Worker = "Martin Saar", ProjektId = 6},
                new Task { Title = "Sisselogimise arendus", Worker = "Liis Pärn", ProjektId = 7},
                new Task { Title = "Andmete sisestamine", Worker = "Peeter Kukk", ProjektId = 8},
                new Task { Title = "Vigade parandamine", Worker = "Laura Ilves", ProjektId = 9},
                new Task { Title = "API loomine", Worker = "Rasmus Rebane", ProjektId = 10},
                new Task { Title = "Andmebaasi testimine", Worker = "Helen Oja", ProjektId = 11},
                new Task { Title = "Avalehe kujundamine", Worker = "Marko Põder", ProjektId = 12},
                new Task { Title = "Turvalisuse kontroll", Worker = "Eleri Kuusk", ProjektId = 13},
                new Task { Title = "Koodi ülevaatus", Worker = "Andres Lepp", ProjektId = 14},
                new Task { Title = "Raportite loomine", Worker = "Kristi Mägi", ProjektId = 15},
                new Task { Title = "Projektiplaani koostamine", Worker = "Siim Vaher", ProjektId = 16},
                new Task { Title = "Piltide lisamine", Worker = "Grete Aas", ProjektId = 17},
                new Task { Title = "Menüü arendamine", Worker = "Taavi Lill", ProjektId = 18},
                new Task { Title = "Otsingufunktsiooni loomine", Worker = "Piret Kivi", ProjektId = 19},
                new Task { Title = "Kasutajate haldus", Worker = "Marten Hallik", ProjektId = 20},
                new Task { Title = "Vormide valideerimine", Worker = "Eeva Rand", ProjektId = 21},
                new Task { Title = "Lehe kiiruse parandamine", Worker = "Tanel Aru", ProjektId = 22},
                new Task { Title = "Mobiilivaate loomine", Worker = "Sander Karu", ProjektId = 23},
                new Task { Title = "Andmete eksportimine", Worker = "Merle Sild", ProjektId = 24},
                new Task { Title = "Failide üleslaadimine", Worker = "Robin Paju", ProjektId = 25},
                new Task { Title = "Kasutajate registreerimine", Worker = "Kadri Teder", ProjektId = 26},
                new Task { Title = "Teavituste süsteem", Worker = "Henri Koppel", ProjektId = 27},
                new Task { Title = "Arvete genereerimine", Worker = "Birgit Salu", ProjektId = 28},
                new Task { Title = "Tellimuste haldus", Worker = "Erik Põld", ProjektId = 29},
                new Task { Title = "Veebilehe uuendamine", Worker = "Sandra Koit", ProjektId = 30},
                new Task { Title = "Süsteemi dokumenteerimine", Worker = "Mihkel Nurme", ProjektId = 31},
                new Task { Title = "Kujunduse parandamine", Worker = "Anu Kalda", ProjektId = 32},
                new Task { Title = "Andmete kontrollimine", Worker = "Raul Aas", ProjektId = 33},
                new Task { Title = "Funktsioonide lisamine", Worker = "Jaan Tamme", ProjektId = 34},
                new Task { Title = "Lõplik testimine", Worker = "Vidrik Eler", ProjektId = 35}
            };
            context.Tasks.AddRange(tasks);
            context.SaveChanges();
        }
        private static void SeedWorklogs(ApplicationDbContext context)
        {

            var Worklogs = new List<WorkLog>()
            {
            new WorkLog { Date = DateTime.Now, Worker = "Jaan Tamme", TaskId = 1 },
            new WorkLog { Date = DateTime.Now.AddDays(-1), Worker = "Vidrik Eler", TaskId = 2 },
            new WorkLog { Date = DateTime.Now.AddDays(-2), Worker = "Mari Tamm", TaskId = 3 },
            new WorkLog { Date = DateTime.Now.AddDays(-3), Worker = "Karl Mets", TaskId = 4 },
            new WorkLog { Date = DateTime.Now.AddDays(-4), Worker = "Anna Sepp", TaskId = 5 },
            new WorkLog { Date = DateTime.Now.AddDays(-5), Worker = "Martin Saar", TaskId = 6 },
            new WorkLog { Date = DateTime.Now.AddDays(-6), Worker = "Liis Pärn", TaskId = 7 },
            new WorkLog { Date = DateTime.Now.AddDays(-7), Worker = "Peeter Kukk", TaskId = 8 },
            new WorkLog { Date = DateTime.Now.AddDays(-8), Worker = "Laura Ilves", TaskId = 9 },
            new WorkLog { Date = DateTime.Now.AddDays(-9), Worker = "Rasmus Rebane", TaskId = 10 },
            new WorkLog { Date = DateTime.Now.AddDays(-10), Worker = "Helen Oja", TaskId = 11 },
            new WorkLog { Date = DateTime.Now.AddDays(-11), Worker = "Marko Põder", TaskId = 12 },
            new WorkLog { Date = DateTime.Now.AddDays(-12), Worker = "Eleri Kuusk", TaskId = 13 },
            new WorkLog { Date = DateTime.Now.AddDays(-13), Worker = "Andres Lepp", TaskId = 14 },
            new WorkLog { Date = DateTime.Now.AddDays(-14), Worker = "Kristi Mägi", TaskId = 15 },
            new WorkLog { Date = DateTime.Now.AddDays(-15), Worker = "Siim Vaher", TaskId = 16 },
            new WorkLog { Date = DateTime.Now.AddDays(-16), Worker = "Grete Aas", TaskId = 17 },
            new WorkLog { Date = DateTime.Now.AddDays(-17), Worker = "Taavi Lill", TaskId = 18 },
            new WorkLog { Date = DateTime.Now.AddDays(-18), Worker = "Piret Kivi", TaskId = 19 },
            new WorkLog { Date = DateTime.Now.AddDays(-19), Worker = "Marten Hallik", TaskId = 20 },
            new WorkLog { Date = DateTime.Now.AddDays(-20), Worker = "Eeva Rand", TaskId = 21 },
            new WorkLog { Date = DateTime.Now.AddDays(-21), Worker = "Tanel Aru", TaskId = 22 },
            new WorkLog { Date = DateTime.Now.AddDays(-22), Worker = "Sander Karu", TaskId = 23 },
            new WorkLog { Date = DateTime.Now.AddDays(-23), Worker = "Merle Sild", TaskId = 24 },
            new WorkLog { Date = DateTime.Now.AddDays(-24), Worker = "Robin Paju", TaskId = 25 },
            new WorkLog { Date = DateTime.Now.AddDays(-25), Worker = "Kadri Teder", TaskId = 26 },
            new WorkLog { Date = DateTime.Now.AddDays(-26), Worker = "Henri Koppel", TaskId = 27 },
            new WorkLog { Date = DateTime.Now.AddDays(-27), Worker = "Birgit Salu", TaskId = 28 },
            new WorkLog { Date = DateTime.Now.AddDays(-28), Worker = "Erik Põld", TaskId = 29 },
            new WorkLog { Date = DateTime.Now.AddDays(-29), Worker = "Sandra Koit", TaskId = 30 },
            new WorkLog { Date = DateTime.Now.AddDays(-30), Worker = "Mihkel Nurme", TaskId = 31 },
            new WorkLog { Date = DateTime.Now.AddDays(-31), Worker = "Anu Kalda", TaskId = 32 },
            new WorkLog { Date = DateTime.Now.AddDays(-32), Worker = "Raul Aas", TaskId = 33 },
            new WorkLog { Date = DateTime.Now.AddDays(-33), Worker = "Jaan Tamme", TaskId = 34 },
            new WorkLog { Date = DateTime.Now.AddDays(-34), Worker = "Vidrik Eler", TaskId = 35 }


                };
            context.WorkLogs.AddRange(Worklogs);
            context.SaveChanges();
                        
        }
    }
}
