using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Get Derectories in special path
/// </summary>

namespace P.Models
{
    public class Dir
    {
        public int Id { get; set; }
        public string DirName { get; set; }
        public string Path { get; set; }
        public DateTime DirAccessed { get; set; }
        public bool isDeleted { get; set; }
    }

    public class FileModel
    {
        public string FileName { get; set; }
        public string FileSizeText { get; set; }
        public string Path { get; set; }
        public string CategoryPath { get; set; }
        public DateTime FileAccessed { get; set; }
    }

    public class ExplorerModel
    {
        public List<Dir> dirModelList;
        public List<FileModel> fileModelList;
        public List<Breadcrumbs> Bredcrumbs { get; set; }
        public ExplorerModel(List<Dir> _dirModelList, List<FileModel> _fileModelList)
        {
            dirModelList = _dirModelList;
            fileModelList = _fileModelList;
        }
    }

    public class Breadcrumbs
    {
        public string Url { get; set; }
        public string Name { get; set; }
    }

}