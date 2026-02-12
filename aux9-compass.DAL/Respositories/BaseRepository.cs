using aux9_compass.DAL.Models;

namespace aux9_compass.DAL.Respositories
{
    public abstract class BaseRepository
    {
        protected readonly CompassDbContext context;

        protected BaseRepository(CompassDbContext context)
        {
            this.context = context;
        }
    }
}
