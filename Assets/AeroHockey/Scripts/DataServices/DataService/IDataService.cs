namespace AeroHockey.Data
{
    public interface IDataService
    {
        bool Save<T>(T data, string path);
        T Load<T>(string path);
    }
}
