using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.elements.enums;
using FilmTagger.Properties;
using NUnit.Framework;

namespace FilmTagger.UnitTests
{
    [TestFixture]
    public class ElementTests
    {
        /// <summary>
        /// Tests the name suggestion mechanism
        /// </summary>
        [Test]
        public void TestNameSuggestion()
        {
            const string baseName = "Foo";

            // Test case 1, only one item with the same name exists
            const string testName1 = baseName;
            string expectedName1 = String.Format(Resources.NameSuggestionScheme, baseName, 2);
            Assert.AreEqual(expectedName1, NamedElementWithTags.SuggestNewName(testName1), "Suggest new name from first item");
            
            // Test case 2, more than one item with the same name exist (according to the numbers)
            string testName2 = String.Format(Resources.NameSuggestionScheme, baseName, 10);
            string expectedName2 = String.Format(Resources.NameSuggestionScheme, baseName, 11);
            Assert.AreEqual(expectedName2, NamedElementWithTags.SuggestNewName(testName2), "Suggest new name from existing item");
        }

        /// <summary>
        /// Adds some tags
        /// </summary>
        /// <param name="element"></param>
        private static void AddTags(ElementWithTags element)
        {
            element.AddTag("foo");
            element.AddTag("bar");
            TestTags(element);
        }

        /// <summary>
        /// Tests the tags added in <see cref="AddTags"/>
        /// </summary>
        /// <param name="element"></param>
        private static void TestTags(ElementWithTags element)
        {
            IList<string> tags = element.GetTags();
            Assert.AreEqual(2, tags.Count, "Test number of tags");
            Assert.IsTrue(tags.Contains("foo"), "Test tags");
            Assert.IsTrue(tags.Contains("bar"), "Test tags");
        }

        /// <summary>
        /// Tests if all public properties of two entities are identical
        /// </summary>
        /// <param name="expected"></param>
        /// <param name="other"></param>
        private static void TestPublicValues(ElementWithTags expected, ElementWithTags other)
        {
            Type type = expected.GetType();
            PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.GetProperty | BindingFlags.Instance |
                                   BindingFlags.FlattenHierarchy);
            for(int i=0; i<properties.Length; ++i)
            {
                Trace.WriteLine("Test public field of type " + type.Name + ": " + properties[i].Name);
                object expectedValue = properties[i].GetValue(expected, BindingFlags.Default, null, null, null);
                object otherValue = properties[i].GetValue(other, BindingFlags.Default, null, null, null);
                Assert.AreEqual(expectedValue, otherValue);
            }
            Trace.WriteLine("All public fields tested.");
        }

        /// <summary>
        /// Tests the <see cref="IAssignValues{T}.AssignValues"/> method on the <see cref="Camera"/> element
        /// </summary>
        [Test]
        public void TestAssignCamera()
        {
            // Create test camera
            Camera element = new Camera("Test Camera #1");
            AddTags(element);

            // Create new, empty camera
            Camera empty = new Camera("Foo");

            // Assign values
            empty.AssignValues(element);
            TestTags(empty);
            TestPublicValues(element, empty);
        }

        /// <summary>
        /// Tests the <see cref="IAssignValues{T}.AssignValues"/> method on the <see cref="Lens"/> element
        /// </summary>
        [Test]
        public void TestAssignLens()
        {
            // Create test camera
            Lens element = new Lens("Test Lens #1", 100, 200, 300, 400);
            AddTags(element);

            // Create new, empty camera
            Lens empty = new Lens("Foo", 1, 1, 1, 1);

            // Assign values
            empty.AssignValues(element);
            TestTags(empty);
            TestPublicValues(element, empty);
        }

        /// <summary>
        /// Tests the <see cref="IAssignValues{T}.AssignValues"/> method on the <see cref="Film"/> element
        /// </summary>
        [Test]
        public void TestAssignFilm()
        {
            // Create test camera
            Film element = new Film("Test Film #1", 1600, FilmType.Negative, FilmColorType.BlackWhite);
            AddTags(element);

            // Create new, empty camera
            Film empty = new Film("Foo", 100, FilmType.NotSet, FilmColorType.NotSet);

            // Assign values
            empty.AssignValues(element);
            TestTags(empty);
            TestPublicValues(element, empty);
        }

        /// <summary>
        /// Tests the <see cref="IAssignValues{T}.AssignValues"/> method on the <see cref="Developer"/> element
        /// </summary>
        [Test]
        public void TestAssignDeveloper()
        {
            // Create test camera
            Developer element = new Developer("Test Developer #1");
            AddTags(element);

            // Create new, empty camera
            Developer empty = new Developer("Foo");

            // Assign values
            empty.AssignValues(element);
            TestTags(empty);
            TestPublicValues(element, empty);
        }

        /// <summary>
        /// Tests the <see cref="IAssignValues{T}.AssignValues"/> method on the <see cref="DevelopmentRecipe"/> element
        /// </summary>
        [Test]
        public void TestAssignRecipe()
        {
            // Create referenced items
            Film film = new Film("Test Film #1", 1600, FilmType.Negative, FilmColorType.BlackWhite);
            Developer developer = new Developer("Test Developer #1");

            // Create test camera
            DevelopmentRecipe element = new DevelopmentRecipe(film, developer);
            element.DevelopmentTime = new TimeSpan(5, 0, 0);
            element.IsStandDevelopment = true;
            element.SetDilution("mix foo with bar");
            element.FilmDevRecipe = 1234;
            element.TargetSensitivityASA = 200;
            element.SetTemperature(21.5F, TemperatureUnit.Celsius);
            AddTags(element);

            // Create new, empty camera
            Film emptyFilm = new Film("Foopan", 100, FilmType.NotSet, FilmColorType.NotSet);
            Developer emptyDeveloper = new Developer("Fooveloper");
            DevelopmentRecipe empty = new DevelopmentRecipe(emptyFilm, emptyDeveloper);

            // Assign values
            empty.AssignValues(element);
            TestTags(empty);
            TestPublicValues(element, empty);
        }
    }
}
