
namespace Desktop.boredom.api.Enums
{
    public enum PacketType
    {
        Free = 1,
        Classic = 2,
        Expert = 3
    }
    public enum Limits
    {
        Free = 100,
        Classic = 3000,
        Expert = 15000

    }

    public static class Limit
    {
        public static double UserLimit(int packetId)
        {
            switch (packetId)
            {
                case 1: return (double)Limits.Free;
                case 2: return (double)Limits.Classic;
                case 3: return (double)Limits.Expert;
            }
            return 0;
        }
    }

}