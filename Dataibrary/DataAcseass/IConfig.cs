namespace Dataibrary.DataAcseass
{
    public interface IConfig
    {
        Task<List<T>> LoadData<T, U>(string storedP, U par, string connStr);
        Task SaveData<T>(string storedP, T par, string connStr);
    }
}