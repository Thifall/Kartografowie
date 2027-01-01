using Kartografowie.General;
using NUnit.Framework;

namespace Kartografowie.TestsEditorMode
{
    public class SessionRandomTests
    {
        [TestCase(0), TestCase(37)]
        public void StateContinuesSequence(int offset)
        {
            var a = new SessionRandom(42);
            var b = new SessionRandom(42);
            for (int i = 0; i < offset; i++) Assert.AreEqual(a.Range(0, 20), b.Range(0, 20));
            var restored = new SessionRandom(a.State);
            for (int i = 0; i < 100; i++)
            {
                var value = a.Range(0, 20);
                Assert.That(value, Is.InRange(0, 19));
                Assert.AreEqual(value, b.Range(0, 20));
                Assert.AreEqual(value, restored.Range(0, 20));
            }
        }
    }
}
