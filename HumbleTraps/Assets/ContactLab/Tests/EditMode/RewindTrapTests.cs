using NUnit.Framework;
using UnityEngine;

namespace ContactLab.Tests
{
    public class RewindTrapTests
    {
        private GameObject trapObject;
        private GameObject playerObject;

        [Test]
        public void RewindReturnsPlayerToStartWithHealthAndControlsIntact()
        {
            trapObject = new GameObject("Back");
            var trap = trapObject.AddComponent<RewindTrap>();
            trap.startMark = new GameObject("Start").transform;
            trap.startMark.SetParent(trap.transform);
            trap.startMark.position = new Vector3(-4f, 1f, 0f);
            playerObject = new GameObject("Player");
            var controller = playerObject.AddComponent<CharacterController>();
            var health = playerObject.AddComponent<PlayerHealth>();
            health.TakeDamage(25);

            trap.ReturnPlayer(controller);

            Assert.That(playerObject.transform.position, Is.EqualTo(trap.startMark.position));
            Assert.That(controller.enabled, Is.True);
            Assert.That(health.Current, Is.EqualTo(75));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(playerObject);
            Object.DestroyImmediate(trapObject);
        }
    }
}
