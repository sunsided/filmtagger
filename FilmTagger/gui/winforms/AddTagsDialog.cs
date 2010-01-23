using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;

namespace FilmTagger.gui.winforms
{
    /// <summary>
    /// Dialog to add tags
    /// </summary>
    public sealed partial class AddTagsDialog : Form
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AddTagsDialog"/> class.
        /// </summary>
        public AddTagsDialog()
        {
            InitializeComponent();
            ParseKeywords(null);
        }

        /// <summary>
        /// The keyword list
        /// </summary>
        private readonly IList<string> _keywords = new List<string>();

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

            // Show count
            int count = _keywords.Count;
            labelKeywordCount.Text = count == 1 ? "1 Keyword" : (count + " Keywords");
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
            for(int i=0; i<text.Length; ++i)
            {
                char c = text[i];
                if(!keep && c == '\\')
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

            for(int i=startIndex; i<text.Length; ++i)
            {
                char c = text[i];
                
                // Check for escape character
                if( c=='\\')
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

        /// <summary>
        /// Handles the TextChanged event of the textBoxTags control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void textBoxTags_TextChanged(object sender, EventArgs e)
        {
            ParseKeywords(textBoxTags.Text);
        }

        /// <summary>
        /// Handles the Click event of the labelKeywordCount control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void labelKeywordCount_Click(object sender, EventArgs e)
        {
            for(int i=0; i<_keywords.Count; ++i)
            {
                Debug.WriteLine(_keywords[i]);
            }
        }

        /// <summary>
        /// Handles the Click event of the buttonOK control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void buttonOK_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Handles the Click event of the buttonCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
