namespace FilmTagger.elements.@base
{
    /// <summary>
    /// Interface for elements that can copy values from another instance
    /// </summary>
    /// <typeparam name="T">The type of the element</typeparam>
	interface IAssignValues<in T> where T: ElementWithTags
	{
        /// <summary>
        /// Assigns the values from another instance
        /// </summary>
        /// <param name="other">The other instance</param>
	    void AssignValues(T other);
	}
}
