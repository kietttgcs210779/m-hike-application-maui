using SQLite;
using mHikeApplication.Models;

namespace mHikeApplication.Services
{
	public class HikeDatabase
	{
        SQLiteAsyncConnection _database;

        async Task Init()
        {
            if (_database is not null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "MHikeData.db3");

            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<Hike>();
        }

        //Reading data
        public async Task<List<Hike>> GetHikesAsync()
        {
            await Init();
            return await _database.Table<Hike>().ToListAsync();
        }

        //Get data hike by id
        public async Task<Hike> GetHikeAsync(int id)
        {
            await Init();
            return await _database.Table<Hike>().Where(i => i.Id == id).FirstOrDefaultAsync();
        }

        //Save when create/edit the hike
        public async Task<int> SaveHikeAsync(Hike hike)
        {
            await Init();
            if (hike.Id != 0)
            {
                return await _database.UpdateAsync(hike);
            }
            else
            {
                return await _database.InsertAsync(hike);
            }
        }

        //Delete the hike
        public async Task<int> DeleteHikeAsync(Hike hike)
        {
            await Init();
            return await _database.DeleteAsync(hike);
        }
    }
}

