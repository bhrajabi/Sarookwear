using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace Plugins.P.Utility
{
    public static class CheckExtention
    {
        public static string GetFileType(this string filename, string isImage)
        {
            var ext = Path.GetExtension(filename);

            if (ext == ".jpg" || ext == ".png" || ext == ".gif")
            {
                return isImage;
            }
            else
            {
                var result = ext.Remove(0, 1);

                if (File.Exists(HttpContext.Current.Server.MapPath("~") + "Areas/FManager/Content/ext/" + result + ".png"))
                {
                    return "/Areas/FManager/Content/ext/" + result + ".png";
                }
                else
                {
                    return "/Areas/FManager/Content/ext/File.png";
                }

            }

        }
        public static string ToGuidFileName(this string filename)
        {
            string iden = Guid.NewGuid().ToString();
            string fileExtention = Path.GetExtension(filename);
            string fileName = iden + fileExtention;

            return fileName;

        }
    }
}