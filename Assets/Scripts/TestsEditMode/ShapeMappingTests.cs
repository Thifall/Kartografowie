using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Kartografowie.TestsEditorMode
{
    // Keep source names and stable destination IDs independent of the retired prefabs.
    public class ShapeMappingTests
    {
        internal static readonly Dictionary<string, string> Ids = new()
        {
            ["Shape_Clump"] = "ddaf013285565ca09104edbe6ff0d902",
            ["Shape_Cross"] = "ff1dea273ed65d0db0518e125ea9d714",
            ["Shape_double_two_stack_split"] = "a599d04a092456d3b3f680a093144bae",
            ["Shape_Four_Stack"] = "5a8911d1a4b05d2eb8e273b6b17ccd35",
            ["Shape_L"] = "dab3e70dab0f56c597f66a75f0161c6e",
            ["Shape_L_Extended"] = "0a86623c431d5cb4a0f6a41fb329725b",
            ["Shape_L_Small"] = "89409013e2e3593b9bfa5e4ffe2fd4f3",
            ["Shape_Single"] = "ea9ab39faa4f5c5c841611962201dedc",
            ["Shape_Squigly"] = "45a65fffe3905e2faa730f95071bad06",
            ["Shape_Three_Diagonal"] = "7521642095765573b479b65aab7c87c5",
            ["Shape_Three_Stack"] = "731ab6fc141f53da9a4273ade085617d",
            ["Shape_Threeway_Extended"] = "f393882b85ba567292b9737daa56a0e9",
            ["Shape_Threeway_Short"] = "620d8d6823fb57fe95a4ba9dfd605669",
            ["Shape_Threeway_Short_Enemy"] = "620d8d6823fb57fe95a4ba9dfd605669",
            ["Shape_Two_Diagonal"] = "8f304be62f45547882ecbb3b7d70e7eb",
            ["Shape_Two_Stack"] = "9926f1e023b25691a8a6a97402ded8ad",
            ["Shape_U"] = "f1d64fd2638d58d88d212bb75e6fa9b9",
            ["Shape_Z"] = "b5c835bcd24d5a1db70b818f4a530e87",
            ["Shape_Z_Extended"] = "4013c54ab5965d8db68c5d9cb30e8750",
        };

        [Test]
        public void ConversionOnlySharesIdenticallyOrderedOffsets()
        {
            CollectionAssert.AreEquivalent(ShapeBaseline.Sources.Keys, Ids.Keys);
            foreach (var a in Ids)
            foreach (var b in Ids)
                Assert.AreEqual(ShapeBaseline.Sources[a.Key].SequenceEqual(ShapeBaseline.Sources[b.Key]),
                    a.Value == b.Value, a.Key + " / " + b.Key);
        }
    }
}
