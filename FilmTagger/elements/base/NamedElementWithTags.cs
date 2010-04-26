using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using FilmTagger.elements.commandline;
using FilmTagger.managers;
using FilmTagger.Properties;

namespace FilmTagger.elements.@base
{
    /// <summary>
    /// An element that has a name
    /// </summary>
    public abstract class NamedElementWithTags : ElementWithTags, IComparable<string>, IComparable<NamedElementWithTags>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NamedElementWithTags"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="name"/> was null</exception>
        protected NamedElementWithTags(string name)
        {
            if (String.IsNullOrEmpty(name)) throw new ArgumentException(Resources.ExceptionNameMustNotBeEmpty, "name");
            Name = name.Trim();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedElementWithTags"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="name"/> was null</exception>
        /// <param name="useAsTag">if set to <c>true</c>, the name will be used as a tag.</param>
        protected NamedElementWithTags(string name, bool useAsTag)
        {
            if (String.IsNullOrEmpty(name)) throw new ArgumentException(Resources.ExceptionNameMustNotBeEmpty, "name");
            Name = name.Trim();
            UseNameAsTag = useAsTag;
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        public string Name { get; protected set; }

        /// <summary>
        /// Gets or sets a value indicating whether the name should be used as a tag
        /// </summary>
        /// <value><c>true</c> if lens name should be used as a tag; otherwise, <c>false</c>.</value>
        public bool UseNameAsTag { get; set; }

        /// <summary>
        /// Gets the command line parameter.
        /// </summary>
        /// <returns></returns>
        public override IList<CommandLineParameter> GetCommandLineParameters()
        {
            List<CommandLineParameter> list = new List<CommandLineParameter>(base.GetCommandLineParameters());
            if (UseNameAsTag) list.Add(new CommandLineParameter("Keywords", Name));
            return list;
        }

        /// <summary>
        /// Compares to.
        /// </summary>
        /// <param name="obj">The obj.</param>
        /// <returns></returns>
        public override int CompareTo(object obj)
        {
            if(!(obj is NamedElementWithTags)) throw new ArgumentException();
            return Name.CompareTo(((NamedElementWithTags) obj).Name);
        }

        /// <summary>
        /// Compares the name of this element with the name of another element
        /// </summary>
        /// <param name="other">The name of another element.</param>
        /// <returns></returns>
        public virtual int CompareTo(string other)
        {
            return Name.CompareTo(other);
        }

        /// <summary>
        /// Compares the name of this element with the name of another element
        /// </summary>
        /// <param name="other">The name of another element.</param>
        /// <returns></returns>
        public virtual int CompareTo(NamedElementWithTags other)
        {
            return CompareTo(other.Name);
        }

        /// <summary>
        /// Compares the name of this element with the name of another element
        /// </summary>
        /// <param name="element">The element.</param>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="element"/> was null</exception>
        /// <returns></returns>
        public bool NameEquals(NamedElementWithTags element)
        {
            if (element == null) throw new ArgumentNullException("element");
            return Name.Equals(element.Name);
        }

        /// <summary>
        /// Compares the name of this element with the name of another element
        /// </summary>
        /// <param name="name">The element.</param>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="name"/> was null</exception>
        /// <returns></returns>
        public bool NameEquals(string name)
        {
            if (name == null) throw new ArgumentNullException("name");
            return Name.Equals(name);
        }

        /// <summary>
        /// Compares the name of this element with the name of another element
        /// </summary>
        /// <param name="element">The element.</param>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="element"/> was null</exception>
        /// <returns></returns>
        public int CompareToName(NamedElementWithTags element)
        {
            if (element == null) throw new ArgumentNullException("element");
            return Name.CompareTo(element.Name);
        }

        /// <summary>
        /// Compares the name of this element with the name of another element
        /// </summary>
        /// <param name="name">The name.</param>
        /// <exception cref="ArgumentException">Thrown if the <paramref name="name"/> was null</exception>
        /// <returns></returns>
        public int CompareToName(string name)
        {
            if (name == null) throw new ArgumentNullException("name");
            return Name.CompareTo(name);
        }

        /// <summary>
        /// Regex to test if a name has a running number in it
        /// </summary>
        private static readonly Regex NameIsNumberedRegex = new Regex(Resources.NameSuggestionRegex, RegexOptions.Singleline | RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture);

        /// <summary>
        /// Suggesest a new name for the case that a name already exists.
        /// </summary>
        /// <remarks>
        /// This function performs no tests if the name really exists, it simply suggests a new one.
        /// This means that you have to run the test/suggest procedure until you find a name that is not taken.
        /// </remarks>
        /// <param name="oldName">The old name</param>
        /// <returns>The new name</returns>
        internal static string SuggestNewName(string oldName)
        {
            // Case 1:  New Camera
            //          New Camera (2)
            //
            // Case 2:  New Camera (2)
            //          New Camera (3)

            // Test if the name already has a number
            Match match = NameIsNumberedRegex.Match(oldName);
            if(match.Success)
            {
                // yes it has. (Case 2)
                int number = Int32.Parse(match.Groups["number"].Value, CultureInfo.InvariantCulture);
                return String.Format(Resources.NameSuggestionScheme, match.Groups["name"], (number + 1));
            }
            
            // no it has not. (Case 1)
            return String.Format(Resources.NameSuggestionScheme, oldName, 2);
        }

        /// <summary>
        /// Suggests a new name
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="manager"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string SuggestNewName<T>(Manager<T> manager, string name) where T: NamedElementWithTags
        {
            lock (manager.SyncRoot)
            {
                Trace.WriteLine("Trying to generate a new name for element '" + name + "' ...");
                try
                {
                    if (!manager.NameExists(name)) return name;
                    do
                    {
                        string newName = SuggestNewName(name);
                        if (!manager.NameExists(newName)) return newName;
                    } while (true);
                }
                finally
                {
                    Trace.WriteLine("Leaving name suggestion loop.");
                }
            }
        }

        /// <summary>
        /// Assigns the values from the given <paramref name="element"/> and assigns them to the current instance.
        /// </summary>
        /// <param name="element">The element to take values from</param>
        protected override void AssignValues(ElementWithTags element)
        {
            if (ReferenceEquals(null, element)) throw new ArgumentNullException("element");
            if (!(element is NamedElementWithTags)) throw new ArgumentException(Resources.ExceptionNamendElementWithTagsExpected, "element");

            base.AssignValues(element);
            NamedElementWithTags namedElement = (NamedElementWithTags)element;
            Name = namedElement.Name;
            UseNameAsTag = namedElement.UseNameAsTag;
        }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <returns></returns>
        public override string GetReadableName()
        {
            return Name;
        }
    }
}