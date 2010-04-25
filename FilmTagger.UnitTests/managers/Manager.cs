using System.Collections.Generic;
using System.Collections.ObjectModel;
using FilmTagger.elements;
using NUnit.Framework;

namespace FilmTagger.UnitTests.managers
{
    [TestFixture]
    public class Manager
    {
        [Test]
        public void TestAddRemoveCount()
        {
            Manager<Camera> cameraManager = new Manager<Camera>();
            Camera camera = new Camera("Test Camera");

            // test initial state
            Assert.AreEqual(0, cameraManager.Count, "Count is not equal to zero after initialization");

            // test insert
            bool returnValue = cameraManager.Add(camera);
            Assert.AreEqual(1, cameraManager.Count, "Count is not equal to one after add");
            Assert.AreEqual(true, returnValue, "Return value is false, should be true.");

            returnValue = cameraManager.Add(camera);
            Assert.AreEqual(1, cameraManager.Count, "Count is not equal to one after add of same element");
            Assert.AreEqual(false, returnValue, "Return value is true, should be false.");

            // test remove
            returnValue = cameraManager.Remove(camera);
            Assert.AreEqual(0, cameraManager.Count, "Count is not equal to zero after remove");
            Assert.AreEqual(true, returnValue, "Return value is false, should be true.");

            returnValue = cameraManager.Remove(camera);
            Assert.AreEqual(0, cameraManager.Count, "Count is not equal to zero after remove of same element");
            Assert.AreEqual(false, returnValue, "Return value is true, should be false.");
        }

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
    }
}
