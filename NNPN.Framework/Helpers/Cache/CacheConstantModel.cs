namespace NNPN.Framework.Helpers.Cache
{
    public class CacheConstantModel
    {
        public int CacheDB {  get; set; }
        public string Key { get; set; }
        public string? Shared { get; set; }
        public string? CacheType { get; set; }
        public string? CacheNameTemplate { get; set; }
        public int ExpireTime { get; set; }
    }
}
