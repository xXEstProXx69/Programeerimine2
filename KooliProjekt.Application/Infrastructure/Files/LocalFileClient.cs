
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _filesRoot;

        public LocalFileClient(string filesRoot)
        {
            _filesRoot = filesRoot;
        }

        public async Task Save(string fileName, string fileStore, Stream inputStream)
        {
            var folderPath = GetFolderPath(fileStore);
            var filePath = GetFilePath(fileName, fileStore);

            Directory.CreateDirectory(folderPath);

            using var fileStream = new FileStream(filePath, FileMode.Create);
            await inputStream.CopyToAsync(fileStream);
        }

        public Task Delete(string fileName, string fileStore)
        {
            var filePath = GetFilePath(fileName, fileStore);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        public Task<Stream> Get(string fileName, string fileStore)
        {
            var filePath = GetFilePath(fileName, fileStore);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.", fileName);
            }

            Stream stream = File.OpenRead(filePath);

            return Task.FromResult(stream);
        }

        public Task<IList<string>> List(string fileStore)
        {
            var folderPath = GetFolderPath(fileStore);

            IList<string> files = Directory.Exists(folderPath)
                ? Directory.GetFiles(folderPath)
                    .Select(Path.GetFileName)
                    .ToList()
                : new List<string>();

            return Task.FromResult(files);
        }

        private string GetFolderPath(string fileStore)
        {
            var root = Path.GetFullPath(_filesRoot);
            var folder = Path.GetFullPath(Path.Combine(root, fileStore));

            if (!folder.StartsWith(
                root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                System.StringComparison.OrdinalIgnoreCase))
            {
                throw new System.ArgumentException("Invalid file store.");
            }

            return folder;
        }

        private string GetFilePath(string fileName, string fileStore)
        {
            if (string.IsNullOrWhiteSpace(fileName) ||
                fileName != Path.GetFileName(fileName))
            {
                throw new System.ArgumentException("Invalid file name.");
            }

            return Path.Combine(GetFolderPath(fileStore), fileName);
        }
    }
}
