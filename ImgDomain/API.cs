
using Domain.PGModels;
using ImgDomain.Helpers;

namespace ImgDomain
{
    public static class API
    {
        public static async Task<string> GetImgByIdRoute(int id, MySplavContext dc)
        {
            return await GetImgHelper.GetImgByIdRoute(id, dc);
        }
    }
}
