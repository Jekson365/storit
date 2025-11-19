
using Desktop.boredom.api.Enums;
using Desktop.boredom.api.Models;

namespace Desktop.boredom.api.Helper
{
    public static class FolderHelper
    {
        public static double CalculateFolderSize(List<int> FolderIds)
        {
            double size = 0;

            foreach (var folderId in FolderIds)
            {
                
                DirectoryInfo dirInfo = new DirectoryInfo(
                    Path.Combine(Directory.GetCurrentDirectory(),"wwwroot","uploads",folderId.ToString())
                    );
                FileInfo[] fileInfo = dirInfo.GetFiles();

                foreach (FileInfo fileInfo2 in fileInfo)
                {
                    size += fileInfo2.Length / (1024 * 1024);
                }

            }
            return size;
        }
        public static bool CheckUserLimit(double UserSpace,int PacketId)
        {
            return Limit.UserLimit(PacketId) < UserSpace; 
        }
    }
}