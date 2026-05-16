namespace UpSkill.Web.Services
{
    public interface IFileService
    {
        Task<string> SaveFile(IFormFile file, string folderName);
        public void DeleteFile(string fileUrl);
    }
}