using NUnit.Framework;
using UnityEngine;

namespace ContactLab.Tests
{
    public class PlayerHealthTests
    {
        private GameObject playerObject;

        [Test]
        public void Taking25DamageLeaves75Health()
        {
            playerObject = new GameObject("Player");
            var health = playerObject.AddComponent<PlayerHealth>();

            health.TakeDamage(25);

            Assert.That(health.Current, Is.EqualTo(75));
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(playerObject);
    }
}
