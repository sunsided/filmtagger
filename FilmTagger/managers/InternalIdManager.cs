using System;
using System.Collections.Generic;
using System.Diagnostics;
using FilmTagger.elements.@base;
using FilmTagger.Properties;

namespace FilmTagger.managers
{
    /// <summary>
    /// Management class for internal element IDs.
    /// These IDs are used primarily when it comes to import elements from a file, since they need to cross-reference each other.
    /// The manager should not be used directly. Instead, it will be triggered from within the <see cref="Manager{T}"/> classes.
    /// </summary>
    internal static class InternalIdManager
    {

        /// <summary>
        /// The result of an operation
        /// </summary>
        public enum RegistrationResult
        {
            /// <summary>
            /// Operation was successful
            /// </summary>
            Success = 0,

            /// <summary>
            /// The id was already known
            /// </summary>
            IdAlreadyKnown,

            /// <summary>
            /// The element was already known
            /// </summary>
            ElementAlreadyKnown
        }

        #region ElementIdEventArgs class

        /// <summary>
        /// Event arguments for Element/ID based events
        /// </summary>
        public sealed class ElementIdEventArgs : EventArgs
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ElementIdEventArgs"/> class.
            /// </summary>
            /// <param name="id">The id.</param>
            /// <param name="element">The element.</param>
            internal ElementIdEventArgs(uint id, ElementWithId element)
            {
                Id = id;
                Element = element;
            }

            /// <summary>
            /// Gets the id.
            /// </summary>
            /// <value>The id.</value>
            public uint Id { get; private set; }

            /// <summary>
            /// Gets the element.
            /// </summary>
            /// <value>The element.</value>
            public ElementWithId Element { get; private set; }
        }

        #endregion

        #region Properties

        /// <summary>
        /// The internal dictionary that maps IDs to elements
        /// </summary>
        private static readonly IDictionary<uint, ElementWithId> IdElementMap = new Dictionary<uint, ElementWithId>();

        /// <summary>
        /// The internal dictionary that maps IDs to elements
        /// </summary>
        private static readonly IDictionary<ElementWithId, uint> ElementIdMap = new Dictionary<ElementWithId, uint>();

        /// <summary>
        /// A sorted list of available IDs (smallest number first)
        /// </summary>
        private static readonly List<uint> FreeIdList = new List<uint>();

        /// <summary>
        /// Object used for thread synchronization
        /// </summary>
        private static readonly object LockObject = new object();

        /// <summary>
        /// The largest known ID
        /// </summary>
        private static uint _largestKnownId;

        #endregion

        #region Events

        /// <summary>
        /// Occurs when an element was unregistered
        /// </summary>
        public static event EventHandler<ElementIdEventArgs> ElementUnregistered;

        /// <summary>
        /// Invokes the element unregistered event
        /// </summary>
        /// <param name="id">The id</param>
        /// <param name="element">The element</param>
        private static void InvokeElementUnregistered(uint id, ElementWithId element)
        {
            EventHandler<ElementIdEventArgs> unregistered = ElementUnregistered;
            if (unregistered != null) unregistered(null, new ElementIdEventArgs(id, element));
        }

        /// <summary>
        /// Occurs when an element was registered
        /// </summary>
        public static event EventHandler<ElementIdEventArgs> ElementRegistered;

        /// <summary>
        /// Invokes the element registered event
        /// </summary>
        /// <param name="id">The id</param>
        /// <param name="element">The element</param>
        private static void InvokeElementRegistered(uint id, ElementWithId element)
        {
            EventHandler<ElementIdEventArgs> registered = ElementRegistered;
            if (registered != null) registered(null, new ElementIdEventArgs(id, element));
        }

        #endregion

        /// <summary>
        /// Gets an id, but does not create a new entry if the element was unknown.
        /// </summary>
        /// <param name="element">The element.</param>
        /// <exception cref="ArgumentNullException">Thrown if the element was null</exception>
        /// <returns>The ID or <c>0</c> (zero), if the element was unknown.</returns>
        public static uint GetId(ElementWithId element)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);

            lock(LockObject)
            {
                if (!ElementIdMap.ContainsKey(element)) return 0;
                return ElementIdMap[element];
            }
        }

        /// <summary>
        /// Gets an id and creates a new entry if the element was unknown.
        /// </summary>
        /// <param name="element">The element.</param>
        /// <exception cref="ArgumentNullException">Thrown if the element was null</exception>
        /// <returns>The ID.</returns>
        public static uint GetOrCreateId(ElementWithId element)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);
            uint newId = 0;

            try
            {
                lock (LockObject)
                {
                    // If the element is known, return it's ID
                    if (ElementIdMap.ContainsKey(element)) return ElementIdMap[element];

                    // If there is an old ID available in the list, use that
                    uint id;
                    if (FreeIdList.Count > 0)
                    {
                        id = FreeIdList[0];
                        FreeIdList.RemoveAt(0);
                    }
                    else // increase the largest known ID number and use it as the new ID
                    {
                        id = ++_largestKnownId;
                    }
                    Debug.Assert(id > 0, "ID out of range. Expected value greater than zero, but got: " + id);

                    // Add entries
                    ElementIdMap.Add(element, id);
                    IdElementMap.Add(id, element);

                    // Mark ID for event invocation and return
                    newId = id;
                    return id;
                }
            }
            finally
            {
                // Invoke event if necessary
                if(newId > 0) InvokeElementRegistered(newId, element);
            }
        }

        /// <summary>
        /// Registers a known ID
        /// </summary>
        /// <param name="element">The element.</param>
        /// <param name="id">The id</param>
        /// <exception cref="ArgumentNullException">Thrown if the element was null</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the id was 0</exception>
        /// <returns><c>true</c> if the id was registered, <c>false</c> otherwise</returns>
        public static RegistrationResult RegisterKnownId(ElementWithId element, uint id)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);
            if (id == 0) throw new ArgumentOutOfRangeException("id", id, Resources.ExceptionIdMustNotBeZero);

            bool registered = false;

            try
            {
                lock (LockObject)
                {
                    if (ElementIdMap.ContainsKey(element)) return RegistrationResult.ElementAlreadyKnown;
                    else if (IdElementMap.ContainsKey(id)) return RegistrationResult.IdAlreadyKnown;

                    // Add entry
                    ElementIdMap.Add(element, id);
                    IdElementMap.Add(id, element);

                    // Set ID
                    if(FreeIdList.Contains(id))
                    {
                        FreeIdList.Remove(id);
                    }
                    else
                    {
                        Trace.Assert(id > _largestKnownId, "ID for registration is smaller or equal to largest known ID");

                        // Add missing IDs to the free ID list
                        uint startIndex = _largestKnownId + 1;
                        _largestKnownId = id;

                        for(uint i=startIndex; i<id; ++i)
                        {
                            FreeIdList.Add(i);
                        }
                        FreeIdList.Sort();
                    }

                    // Mark for event invocation and return
                    registered = true;
                    return RegistrationResult.Success;
                }
            }
            finally
            {
                // Invoke event if necessary
                if (registered) InvokeElementRegistered(id, element);
            }
        }

        /// <summary>
        /// Gets the element with the given ID.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the id was 0</exception>
        /// <returns>The element or <c>null</c> if the ID was unknown.</returns>
        public static ElementWithId GetElement(uint id)
        {
            if (id == 0) throw new ArgumentOutOfRangeException("id", id, Resources.ExceptionIdMustNotBeZero);

            lock(LockObject)
            {
                if(!IdElementMap.ContainsKey(id)) return null;
                return IdElementMap[id];
            }
        }

        /// <summary>
        /// Frees an id (unregisteres an element)
        /// </summary>
        /// <param name="id">The id.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the id was 0</exception>
        /// <returns><c>true</c> if the element was removed successfully; <c>false</c> otherwise</returns>
        public static bool FreeId(uint id)
        {
            if (id == 0) throw new ArgumentOutOfRangeException("id", id, Resources.ExceptionIdMustNotBeZero);

            ElementWithId removedElement = null;

            try
            {
                lock (LockObject)
                {
                    // Sanity check
                    if (!IdElementMap.ContainsKey(id)) return false;

                    // Remove the element
                    ElementWithId element = IdElementMap[id];
                    IdElementMap.Remove(id);
                    ElementIdMap.Remove(element);

                    // Mark ID as free
                    if (id == _largestKnownId)
                    {
                        --_largestKnownId;
                    }
                    else
                    {
                        FreeIdList.Add(id);
                        FreeIdList.Sort();
                    }

                    // Mark element for event invocation and return
                    removedElement = element;
                    return true;
                }
            }
            finally
            {
                // Invoke event if necessary
                if(removedElement != null) InvokeElementUnregistered(id, removedElement);
            }
        }

        /// <summary>
        /// Frees an id (unregisteres an element)
        /// </summary>
        /// <param name="element">The element.</param>
        /// <exception cref="ArgumentNullException">Thrown if the element was null</exception>
        /// <returns><c>true</c> if the element was removed successfully; <c>false</c> otherwise</returns>
        public static bool FreeId(ElementWithId element)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);
            uint removedId = 0;

            try
            {
                lock (LockObject)
                {
                    // Get the ID
                    uint id = GetId(element);
                    if (id == 0) return false;

                    // Remove entries
                    ElementIdMap.Remove(element);
                    IdElementMap.Remove(id);

                    // Mark ID as free
                    if (id == _largestKnownId)
                    {
                        --_largestKnownId;
                    }
                    else
                    {
                        FreeIdList.Add(id);
                        FreeIdList.Sort();
                    }

                    // Mark ID for event invocation and return
                    removedId = id;
                    return true;
                }
            }
            finally
            {
                // Invoke event if necessary
                if(removedId > 0) InvokeElementUnregistered(removedId, element);
            }
        }

        /// <summary>
        /// Gets the number of known elements
        /// </summary>
        internal static int KnownElements
        {
            get { return ElementIdMap.Count; }
        }

        /// <summary>
        /// Removes all IDs
        /// </summary>
        internal static void Purge()
        {
            lock (LockObject)
            {
                ElementIdMap.Clear();
                IdElementMap.Clear();
                FreeIdList.Clear();
            }
        }
    }
}
