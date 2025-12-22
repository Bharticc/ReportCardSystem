namespace ReportCardSystem.Services
{
    public interface IAdminService
    {
        bool CreateNewAdmin(string username, string email, string password);
    }
}
