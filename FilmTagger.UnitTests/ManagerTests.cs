using System.Collections.Generic;
using System.Collections.ObjectModel;
using FilmTagger.elements;
using FilmTagger.managers;
using NUnit.Framework;

namespace FilmTagger.UnitTests
{
    /// <summary>
    /// Tests the methods of <see cref="Manager{T}"/> and <see cref="IdManager"/>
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
        /// Tests if adding or removing an element to/from a <see cref="Manager{T}"/> also creates or frees an ID in the <see cref="IdManager"/>
        /// </summary>
        [Test]
        public void TestInternalIdCreation()
        {
            IdManager manager = new IdManager();
            Camera camera = new Camera("Test Camera #1");

            // should have no id
            Assert.AreEqual(0, manager.GetId(camera));

            // adding should implicitely create an id
            uint id = manager.GetOrCreateId(camera);
            Assert.AreNotEqual(0, id);
            Assert.AreEqual(1, manager.GetId(camera));
            Assert.AreEqual(id, manager.GetId(camera));

            // removing should implicitely remove the id
            manager.FreeId(id);
            Assert.AreEqual(0, manager.GetId(camera));

            // test if freed id will be used
            manager.GetOrCreateId(camera);
            Assert.AreEqual(1, manager.GetId(camera));
        }
        
        /// <summary>
        /// Tests if the <see cref="IdManager"/> correctly triggers the events.
        /// Also tests if the internal <see cref="IdManager.Purge"/> method works.
        /// </summary>
        [Test]
        public void TestInternalIdManagerInvokesEvents()
        {
            IdManager manager = new IdManager();

            bool elementRegistered = false;
            bool elementUnregistered = false;

            // Remove all IDs
            manager.Purge();
            Assert.AreEqual(0, manager.KnownElements, "Test that no items are registered in the internal ID manager");

            // Hook events
            manager.ElementRegistered += (a, b) => elementRegistered = true;
            manager.ElementUnregistered += (a, b) => elementUnregistered = true;

            // Trigger events
            Camera camera = new Camera("Test camera");

            // 1. Add element
            Assert.AreEqual(false, elementRegistered);
            manager.GetOrCreateId(camera);
            Assert.AreEqual(true, elementRegistered);

            // 2. Remove element
            Assert.AreEqual(false, elementUnregistered);
            manager.FreeId(camera);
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
