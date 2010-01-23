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
                // If there are no quotes, perform a simple split
                if (!text.Contains("\""))
                {
                    string[] tags = text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < tags.Length; ++i)
                    {
                        string tag = tags[i].Trim();
                        if (String.IsNullOrEmpty(tag)) continue;

                        // Check for duplicates
                        string tagComparison = tag.ToUpperInvariant();
                        if(internalKeywordList.Contains(tagComparison)) continue;
                        internalKeywordList.Add(tagComparison);

                        // Add keyword
                        _keywords.Add(tag);
                    }
                }
                else // So there are quotes. Let the games begin.
                {
                    int lastIndex = 0, index;
                    int textLength = text.Length;

                    do
                    {
                        index = FindNextComma(text, lastIndex);
                        string substring = index >= 0
                                              ? text.Substring(lastIndex, index - lastIndex)
                                              : text.Substring((lastIndex));
                        substring = substring.Trim();
                        if (substring != "\"" && !String.IsNullOrEmpty(substring))
                        {
                            substring = RemoveQuotes(substring);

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

            // Show count
            int count = _keywords.Count;
            labelKeywordCount.Text = count == 1 ? "1 Keyword" : (count + " Keywords");
        }

        /// <summary>
        /// Removes the quotes.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns></returns>
        private static string RemoveQuotes(string text)
        {
            int length = text.Length;
            bool keepChar = false;
            StringBuilder builder = new StringBuilder(length);
            for(int i=0; i<length; ++i)
            {
                char c = text[i];
                if (c == '\\') 
                {
                    keepChar = true;
                    continue;
                }
                if (keepChar || c != '"') builder.Append(c);
                keepChar = false;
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
            char[] fullSet = new [] {'"', ','};
            char[] reducedSet = new [] {'"'};
            char[] currentSet = fullSet;

            do
            {
                int index = text.IndexOfAny(currentSet, startIndex);
                if (index == -1) return -1;

                // If the character found is a comma, return immediately
                if (text[index] == ',') return index;

                // The found character was a quote, so check for the next quote
                if (index == 0 || text[index - 1] != '\\') // test for escape
                {
                    if (currentSet == reducedSet)
                    {
                        currentSet = fullSet;
                    }
                    else
                    {
                        currentSet = reducedSet;
                    }
                }
                startIndex = index + 1;
            } while (true);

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
    }
}
