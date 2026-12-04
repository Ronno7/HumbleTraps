using NSubstitute;
using NUnit.Framework;
using UnityEngine;

namespace ContactLab.Tests
{
    public class PopTrapTests
    {
        private PopTrap trap;

        [SetUp]
        public void SetUp() => trap = new GameObject("Pop").AddComponent<PopTrap>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(trap.gameObject);

        [Test]
        public void FirstPlayerGets15DamageAndSecondPlayerIsSafe()
        {
            var first = Substitute.For<IDamageable>();
            var second = Substitute.For<IDamageable>();
            trap.ApplyContact(first);
            trap.ApplyContact(second);
            first.Received(1).TakeDamage(15);
            second.DidNotReceiveWithAnyArgs().TakeDamage(default);
        }

        [Test]
        public void SceneryCannotSpendTheTrap()
        {
            var player = Substitute.For<IDamageable>();
            trap.ApplyContact(null);
            trap.ApplyContact(player);
            player.Received(1).TakeDamage(15);
        }
    }
}
