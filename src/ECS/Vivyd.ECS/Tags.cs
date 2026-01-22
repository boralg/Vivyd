using System.Numerics;

namespace Vivyd.ECS;

internal static class Tags
{
    static int nextTagId = 0;
    static Dictionary<string, BigInteger> tagToBit = new();
    static List<string> idToTag = new();
    static Dictionary<BigInteger, Bag<string>> bitsToTags = new();

    internal static BigInteger GetBit(string tag)
    {
        if (tagToBit.TryGetValue(tag, out var bit))
            return bit;

        bit = (BigInteger)1 << nextTagId++;
        tagToBit.Add(tag, bit);
        idToTag.Add(tag);

        return bit;
    }

    internal static Bag<string> GetTags(BigInteger bits)
    {
        if (bitsToTags.TryGetValue(bits, out var tagsBag))
            return tagsBag;

        Bag<string> tags = new();

        int id = 0;
        var tempBits = bits;
        while (tempBits > 0)
        {
            if ((tempBits | 1) == 1) tags.Add(idToTag[id]);

            tempBits >>= 1;
            id++;
        }

        bitsToTags.Add(bits, tags);
        return tags;
    }
}