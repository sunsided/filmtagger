using System.Collections.Generic;
using System.Collections.ObjectModel;
using FilmTagger.elements;
using FilmTagger.managers;
using NUnit.Framework;

namespace FilmTagger.UnitTests
{
    /// <summary>
    /// Tests the methods of <see cref="Manager{T}"/> and <see cref="InternalIdManager"/>
    /// </summary>
    [TestFixture]
    public class ManagerTests
    {
        /// <summary>
        /// Tests if the <see cref="Manager{T}.Add"/> and <see cref="Manager{T}.Remove"/> methods work
        /// </summary>
        [Test]
        public void TestAddRemoveCount()
        {
            Manager<Camera> cameraManager = new Manager<Camera>();
            Camera camera = new Camera("Test Camera");

            // test initial state
            Assert.AreNotEqual(null, cameraManager.GetElements(), "Test that element list is not null");
            Assert.AreEqual(0, cameraManager.Count, "Count is not equal to zero after initialization");

            // test insert
            bool returnValue = cameraManager.Add(camera);
            Assert.AreNotEqual(null, cameraManager.GetElements(), "Test that element list is not null");
            Assert.AreEqual(1, cameraManager.Count, "Count is not equal to one after add");
            Assert.AreEqual(true, returnValue, "Return value is false, should be true.");

            returnValue = cameraManager.Add(camera);
            Assert.AreNotEqual(null, cameraManager.GetElements(), "Test that element list is not null");
            Assert.AreEqual(1, cameraManager.Count, "Count is not equal to one after add of same element");
            Assert.AreEqual(false, returnValue, "Return value is true, should be false.");

            // test remove
            returnValue = cameraManager.Remove(camera);
            Assert.AreNotEqual(null, cameraManager.GetElements(), "Test that element list is not null");
            Assert.AreEqual(0, cameraManager.Count, "Count is not equal to zero after remove");
            Assert.AreEqual(true, returnValue, "Return value is false, should be true.");

            returnValue = cameraManager.Remove(camera);
            Assert.AreNotEqual(null, cameraManager.GetElements(), "Test that element list is not null");
            Assert.AreEqual(0, cameraManager.Count, "Count is not equal to zero after remove of same element");
            Assert.AreEqual(false, returnValue, "Return value is true, should be false.");
        }

        /// <summary>
        /// Test if the <see cref="Manager{T}.GetElements"/> method works
        /// </summary>
        [Test]
        public void TestListItems()
        {
            Manager<Camera> cameraManager = new Manager<Camera>();
            ICollection<Camera> cameraCollection = new Collection<Camera>();
            
            // Create test cameras
            for (int i = 0; i < 10; ++i )
            {
                cameraCollection.Add(new Camera("Test Camera #" + i));
            }

            // Add cameras
            foreach(Camera camera in cameraCollection)
            {
                cameraManager.Add(camera);
            }

            // Test cameras
            Camera[] cameras = cameraManager.GetElements();
            Assert.AreEqual(cameraCollection.Count, cameras.Length, "Size of returned camera array.");
            for(int i = 0; i<cameras.Length; ++i)
            {
                Assert.IsTrue(cameraCollection.Contains(cameras[i]), "Test if camera collection contains camera");
                cameraCollection.Remove(cameras[i]);
            }
        }

        /// <summary>
        /// Tests if adding or removing an element to/from a <see cref="Manager{T}"/> also creates or frees an ID in the <see cref="InternalIdManager"/>
        /// </summary>
        [Test]
        public void TestInternalIdCreation()
        {
            Manager<Camera> cameraManager = new Manager<Camera>();
            Camera camera = new Camera("Test Camera #1");

            // should have no id
            Assert.AreEqual(0, InternalIdManager.GetId(camera), "Test if newly created item has an id before adding to manager");

            // adding should implicitely create an id
            cameraManager.Add(camera);
            Assert.AreEqual(1, InternalIdManager.GetId(camera), "Test if newly created item has an id after adding to manager");

            // removing should implicitely remove the id
            cameraManager.Remove(camera);
            Assert.AreEqual(0, InternalIdManager.GetId(camera), "Test if newly created item has an id after removing from manager");
        }

        /// <summary>
        /// Tests that a call to <see cref="Manager{T}.Clear"/> also frees the IDs in the <see cref="InternalIdManager"/>
        /// </summary>
        [Test]
        public void TestListClearRemovesInternalIds()
        {
            Manager<Camera> cameraManager = new Manager<Camera>();
            ICollection<Camera> cameraCollection = new Collection<Camera>();

            // Create test cameras
            for (int i = 0; i < 10; ++i)
            {
                cameraCollection.Add(new Camera("Test Camera #" + i));
            }

            // Add cameras
            foreach (Camera camera in cameraCollection)
            {
                cameraManager.Add(camera);
                Assert.AreNotEqual(0, InternalIdManager.GetId(camera), "Test if added element has an id");
            }

            // Clear the list
            cameraManager.Clear();

            // Test that all cameras have NO id now
            foreach (Camera camera in cameraCollection)
            {
                Assert.AreEqual(0, InternalIdManager.GetId(camera), "Test if removed element has no id");
            }
        }

        /// <summary>
        /// Tests if the <see cref="InternalIdManager"/> correctly triggers the events.
        /// Also tests if the internal <see cref="InternalIdManager.Purge"/> method works.
        /// </summary>
        [Test]
        public void TestInternalIdManagerInvokesEvents()
        {
            bool elementRegistered = false;
            bool elementUnregistered = false;

            // Remove all IDs
            InternalIdManager.Purge();
            Assert.AreEqual(0, InternalIdManager.KnownElements, "Test that no items are registered in the internal ID manager");

            // Hook events
            InternalIdManager.ElementRegistered += (a, b) => elementRegistered = true;
            InternalIdManager.ElementUnregistered += (a, b) => elementUnregistered = true;

            // Trigger events
            Camera camera = new Camera("Test camera");

            // 1. Add element
            Assert.AreEqual(false, elementRegistered);
            InternalIdManager.GetOrCreateId(camera);
            Assert.AreEqual(true, elementRegistered);

            // 2. Remove element
            Assert.AreEqual(false, elementUnregistered);
            InternalIdManager.FreeId(camera);
            Assert.AreEqual(true, elementUnregistered);
        }

        /// <summary>
        /// Tests the name functions
        /// </summary>
        [Test]
        public void TestNameEquals()
        {
            const string name = "Test Camera #1";
            Camera camera = new Camera(name);

            Manager<Camera> manager = new Manager<Camera>();
            Assert.IsFalse(manager.NameExists(name), "Test if name exists before adding an element");

            manager.Add(camera);
            Assert.IsTrue(manager.NameExists(name), "Test if name exists after adding an element");

            manager.Remove(camera);
            Assert.IsFalse(manager.NameExists(name), "Test if name exists after removing an element");
        }
    }
}
