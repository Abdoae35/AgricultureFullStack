namespace Agriculture.DAL.Repository.AfforestationAgricultureAchievementRepo;

public interface IAfforestationAgricultureAchievementRepo
{
    public IQueryable<AfforestationAgricultureAchievement?> GetAll();
    public Task<AfforestationAgricultureAchievement?> GetByIdAsync(int id);
    public Task Insert(AfforestationAgricultureAchievement? entity);
    public void Update(AfforestationAgricultureAchievement? entity);
    public Task DeleteAsync(AfforestationAgricultureAchievement? entity);
}