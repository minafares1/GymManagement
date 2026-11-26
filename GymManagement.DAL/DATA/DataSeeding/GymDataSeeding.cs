using GymManagement.DAL.DATA.DbContext;
using GymManagement.DAL.DATA.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GymManagement.DAL.DATA.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext, string SeedFolderPath, ILogger logger, CancellationToken ct = default)
        {
			try
			{
				if( !await dbContext.Plans.AnyAsync(ct))
                {

                   var plans=  LoadDataFromJsonFile<Plan>(SeedFolderPath, "Plans.json");
                    if(plans.Any())
                        dbContext.Plans.AddRange(plans);

                    var res = await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation($"Plans Seeded Successfully. Total Plans Seeded: {res}");

                }
                //or
                //if (dbContext.ChangeTracker.HasChanges())
                //    await dbContext.SaveChangesAsync(ct);


           

            }
			catch (Exception)
			{
                logger.LogError($"Gym Data Seeding Failed.");
                throw;
			}
        }

        private static List<T> LoadDataFromJsonFile<T>(string SeedFolderPath, string fileName)
        {
            var filePath = Path.Combine(SeedFolderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed Data File not found: {filePath}");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

           return JsonSerializer.Deserialize<List<T>>(data) ?? [];
           
        }
    }
}
