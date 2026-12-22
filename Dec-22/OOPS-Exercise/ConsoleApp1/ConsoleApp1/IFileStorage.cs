using System;

namespace ConsoleApp1
{
    // 1. Creating an interface
    interface IFileStorage
    {
        void Save(string fileName);
        void Delete(string fileName);
    }

    // 2. Local File Storage
    class LocalFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in Local Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from Local Storage");
        }
    }

    // 3. Azure File Storage
    class AzureFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in Azure Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from Azure Storage");
        }
    }

    // 4. AWS File Storage
    class AwsFileStorage : IFileStorage
    {
        public void Save(string fileName)
        {
            Console.WriteLine(fileName + " saved in AWS Storage");
        }

        public void Delete(string fileName)
        {
            Console.WriteLine(fileName + " deleted from AWS Storage");
        }
    }

    // 5. File Manager
    class FileManager
    {
        // Upload single file
        public void Upload(IFileStorage storage, string fileName)
        {
            storage.Save(fileName);
        }

        // Upload multiple files
        public void Upload(IFileStorage storage, string[] fileNames)
        {
            foreach (string file in fileNames)
            {
                storage.Save(file);
            }
        }
    }
}