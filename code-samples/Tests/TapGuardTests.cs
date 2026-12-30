using JuraganBaju.Core;
using JuraganBaju.Data;
using NUnit.Framework;

namespace JuraganBaju.Tests.EditMode
{
    /// <summary>A double tap must not press a button on the card that just appeared.</summary>
    public class TapGuardTests
    {
        private const float Short = GameBalance.StoryTapGuardSeconds / 2f;
        private const float Enough = GameBalance.StoryTapGuardSeconds + 0.01f;

        [Test]
        public void ANewCardIgnoresTapsForAMoment()
        {
            TapGuard guard = new TapGuard();
            guard.Show(7, 10f);
            Assert.IsFalse(guard.Allows(10f));
            Assert.IsFalse(guard.Allows(10f + Short));
            Assert.IsTrue(guard.Allows(10f + Enough));
        }

        [Test]
        public void RedrawingTheSameCardDoesNotStartTheWaitAgain()
        {
            TapGuard guard = new TapGuard();
            guard.Show(7, 10f);
            guard.Show(7, 10f + Enough);   // a cost chip was tapped
            Assert.IsTrue(guard.Allows(10f + Enough));
        }

        [Test]
        public void TheNextCardStartsItsOwnWait()
        {
            TapGuard guard = new TapGuard();
            guard.Show(7, 10f);
            guard.Show(8, 20f);
            Assert.IsFalse(guard.Allows(20f + Short));
        }

        [Test]
        public void NothingIsAllowedBeforeACardIsShownOrAfterAReset()
        {
            TapGuard guard = new TapGuard();
            Assert.IsFalse(guard.Allows(100f));
            guard.Show(1, 100f);
            guard.Reset();
            Assert.IsFalse(guard.Allows(200f));
        }
    }
}
