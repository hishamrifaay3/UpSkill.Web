namespace UpSkill.Web.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;


        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveFile(IFormFile file, string folderName)
        {
            if (file == null) return null!;

            var rootPath = _env.WebRootPath;
            string directoryPath = Path.Combine(rootPath, "Uploads", folderName);

            // التأكد من وجود المجلد
            if (!Directory.Exists(directoryPath))
                Directory.CreateDirectory(directoryPath);

            // توليد اسم فريد للملف لمنع التكرار
            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            string filePath = Path.Combine(directoryPath, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return $"/Uploads/{folderName}/{fileName}";
        }

        public void DeleteFile(string fileUrl) 
        {
            if (string.IsNullOrEmpty(fileUrl)) return;

            string relativePath = fileUrl.TrimStart('/');

            var fullPath = Path.Combine(_env.WebRootPath, relativePath);

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }


    }
}