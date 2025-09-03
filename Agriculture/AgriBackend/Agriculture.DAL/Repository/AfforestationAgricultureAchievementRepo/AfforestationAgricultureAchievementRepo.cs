namespace Agriculture.DAL.Repository.AfforestationAgricultureAchievementRepo;

public class AfforestationAgricultureAchievementRepo : IAfforestationAgricultureAchievementRepo
{
    public readonly AgriContext _context;

    public AfforestationAgricultureAchievementRepo(AgriContext context)
    {
        _context = context;
    }


    public IQueryable<AfforestationAgricultureAchievement?> GetAll()
    {
       return _context.AfforestationAgricultureAchievements.AsNoTracking();
    }

    public async Task<AfforestationAgricultureAchievement?> GetByIdAsync(int id)
    {
        return await _context.AfforestationAgricultureAchievements
            .Include(a => a.LocationName)
            .Include(a => a.TreeName)
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id);
    }


    public async Task Insert(AfforestationAgricultureAchievement? entity)
    {
         await _context.AfforestationAgricultureAchievements.AddAsync(entity);
         await _context.SaveChangesAsync(); 
    }

    public void Update(AfforestationAgricultureAchievement? entity)
    {
        _context.AfforestationAgricultureAchievements.Update(entity);
        _context.SaveChanges(); 
    }

    public async Task DeleteAsync(AfforestationAgricultureAchievement? entity)
    {
        _context.AfforestationAgricultureAchievements.Remove(entity);
        await _context.SaveChangesAsync();
    }
}