using NSubstitute;
using NUnit.Framework;
using UnityEngine;

namespace ContactLab.Tests
{
    public class ContactTrapTests
    {
        private GameObject trapObject;

        [Test]
        public void TrapCallsTakeDamageOnceWith25()
        {
            trapObject = new GameObject("Trap");
            var trap = trapObject.AddComponent<ContactTrap>();
            var player = Substitute.For<IDamageable>();

            trap.ApplyContact(player);

            player.Received(1).TakeDamage(25);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(trapObject);
    }
}
