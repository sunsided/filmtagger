using System;
using FilmTagger.elements.@base;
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
            Assert.AreEqual(expectedName1, NamedElementWithId.SuggestNewName(testName1), "Suggest new name from first item");
            
            // Test case 2, more than one item with the same name exist (according to the numbers)
            string testName2 = String.Format(Resources.NameSuggestionScheme, baseName, 10);
            string expectedName2 = String.Format(Resources.NameSuggestionScheme, baseName, 11);
            Assert.AreEqual(expectedName2, NamedElementWithId.SuggestNewName(testName2), "Suggest new name from existing item");
        }
    }
}
