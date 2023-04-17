namespace TestPGWTruckload
{
    /// <summary>
    /// This can be any type of implementation, it doesn't even have to have a context, it could statically serve up data
    /// For this unit test example though we simply copy-pasted to save time since the data was already generated fake in memory
    /// </summary>
    //public class MockWeatherDb : IWeatherRepository
    //{
    //    // TODO: Remove this sample Mock DB class

    //    private readonly WeatherModelContext dbContext;

    //    #region CTOR
    //    public MockWeatherDb(WeatherModelContext context)
    //    {
    //        this.dbContext = context;
    //    }
    //    #endregion

    //    /// <summary>
    //    /// Get a forecast by ID
    //    /// </summary>
    //    /// <param name="id"></param>
    //    /// <returns></returns>
    //    public async Task<WeatherForecast> GetForecast(int id)
    //    {
    //        return await dbContext.Forecasts.FirstOrDefaultAsync(t => t.Id == id);
    //    }

    //    /// <summary>
    //    /// Get all forecasts in date range
    //    /// </summary>
    //    /// <param name="start"></param>
    //    /// <param name="end"></param>
    //    /// <returns></returns>
    //    public async Task<IList<WeatherForecast>> GetWeatherForecasts(DateTime start, DateTime end)
    //    {
    //        return await dbContext.Forecasts.Where(t => t.Date >= start && t.Date <= end).ToListAsync();
    //    }

    //    /// <summary>
    //    /// Save a new forecast
    //    /// </summary>
    //    /// <param name="entry"></param>
    //    /// <returns></returns>
    //    public async Task<WeatherForecast> SaveForecast(WeatherForecast entry)
    //    {
    //        if (entry.Id != 0)
    //        {
    //            // attempt to update existing entry
    //            var dbEntry = await dbContext.Forecasts.FirstAsync(t => t.Id == entry.Id);
    //            if (dbEntry == null)
    //                return null;
    //            dbEntry.Summary = entry.Summary;
    //            dbEntry.Date = entry.Date;
    //            dbEntry.TemperatureC = entry.TemperatureC;
    //            dbEntry.TemperatureF = entry.TemperatureF;
    //            dbContext.Forecasts.Update(dbEntry);
    //            await dbContext.SaveChangesAsync();
    //            return dbEntry;
    //        }

    //        // sample add process
    //        if ((await dbContext.Forecasts.AnyAsync()))
    //        {
    //            entry.Id = (await dbContext.Forecasts.MaxAsync(t => t.Id)) + 1;
    //            // see if we can find the same date entry
    //            var existing = await dbContext.Forecasts.FirstOrDefaultAsync(t => t.Date.Date == entry.Date.Date);
    //            if (existing != null)
    //            {
    //                existing.Summary = entry.Summary;
    //                existing.TemperatureF = entry.TemperatureF;
    //                existing.TemperatureC = entry.TemperatureC;
    //                dbContext.Forecasts.Update(existing);
    //                await dbContext.SaveChangesAsync();
    //                return existing;
    //            }
    //        }
    //        else
    //        {
    //            entry.Id = 1;
    //        }

    //        var newEntry = await dbContext.Forecasts.AddAsync(entry);
    //        await dbContext.SaveChangesAsync();
    //        return newEntry.Entity;
    //    }
    //}
}
