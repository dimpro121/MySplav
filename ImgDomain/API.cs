
using Domain.PGModels;
using ImgDomain.Helpers;
using System.IO;

namespace ImgDomain
{
    public static class API
    {
        public static async Task<string> GetImgByIdRoute(int id, MySplavContext dc)
        {
            return await GetImgHelper.GetImgByIdRoute(id, dc);
        }

        public static async Task<string> SaveImgAsync(Stream content, string originalFileName, string directory)
        {
            return await SaveImgHelper.SaveImgAsync(content, originalFileName, directory);
        }
    }
}
