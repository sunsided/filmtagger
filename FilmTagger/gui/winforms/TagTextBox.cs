using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Text Box with tagging support
    /// </summary>
    [Browsable(true), DesignTimeVisible(true)]
    public sealed partial class TagTextBox : TextBox
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TagTextBox"/> class.
        /// </summary>
        public TagTextBox()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Overrides the OnTextChanged behavior
        /// </summary>
        /// <param name="e">An <see cref="T:System.EventArgs"/> that contains the event data.</param>
        protected override void OnTextChanged(EventArgs e)
        {
            ParseKeywords(Text);
            base.OnTextChanged(e);
        }

        /// <summary>
        /// Sets the keywords.
        /// </summary>
        /// <param name="element">The element.</param>
        public void SetKeywords(ElementWithTags element)
        {
            IList<string> tags = element.GetTags();
            StringBuilder builder = new StringBuilder();
            for(int i =0; i<tags.Count; ++i)
            {
                if(i>0) builder.Append(", ");
                builder.Append(tags[i]);
            }
        }

        /// <summary>
        /// The keyword list
        /// </summary>
        private readonly List<string> _keywords = new List<string>();

        /// <summary>
        /// Gets the keywords.
        /// </summary>
        /// <value>The keywords.</value>
        public string[] Keywords
        {
            get
            {
                return _keywords.ToArray();
            }
        }

        #region Keyword parsing

        /// <summary>
        /// Parses the keywords.
        /// </summary>
        private void ParseKeywords(string text)
        {
            _keywords.Clear();
            List<string> internalKeywordList = new List<string>();

            // If there is no text, don't bother
            if (!String.IsNullOrEmpty(text))
            {
                int lastIndex = 0, index;
                int textLength = text.Length;

                do
                {
                    index = FindNextComma(text, lastIndex);
                    string substring = index >= 0
                                          ? text.Substring(lastIndex, index - lastIndex)
                                          : text.Substring((lastIndex));
                    substring = UnescapeString(substring.Trim());
                    if (substring != "\"" && !String.IsNullOrEmpty(substring))
                    {
                        // Check for duplicates
                        string tagComparison = substring.ToUpperInvariant();
                        if (!internalKeywordList.Contains(tagComparison))
                        {
                            internalKeywordList.Add(tagComparison);

                            // Add keyword
                            _keywords.Add(substring);
                        }
                    }
                    lastIndex = index + 1;
                } while (lastIndex < textLength && index > -1);
            }
        }

        /// <summary>
        /// Unescapes the string.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns></returns>
        private static string UnescapeString(string text)
        {
            StringBuilder builder = new StringBuilder(text.Length);
            bool keep = false;
            for (int i = 0; i < text.Length; ++i)
            {
                char c = text[i];
                if (!keep && c == '\\')
                {
                    keep = true;
                    continue;
                }
                builder.Append(c);
                keep = false;
            }
            return builder.ToString();
        }

        /// <summary>
        /// Finds the next comma.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <param name="startIndex">The start index.</param>
        /// <returns></returns>
        private static int FindNextComma(string text, int startIndex)
        {
            bool isInQuotes = false;
            bool isEscaped = false;

            for (int i = startIndex; i < text.Length; ++i)
            {
                char c = text[i];

                // Check for escape character
                if (c == '\\')
                {
                    isEscaped = true;
                    continue;
                }

                // If the character is not escaped
                if (!isEscaped)
                {
                    if (!isInQuotes && c == ',') return i;
                    if (!isInQuotes && c == '"')
                    {
                        isInQuotes = true;
                    }
                    else if (c == '"')
                    {
                        isInQuotes = false;
                    }
                }

                isEscaped = false;
            }
            return -1;
        }

        #endregion
    }
}
