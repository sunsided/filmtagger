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
    internal sealed class IdManager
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
            internal ElementIdEventArgs(uint id, ElementWithTags element)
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
            public ElementWithTags Element { get; private set; }
        }

        #endregion

        #region Properties

        /// <summary>
        /// The internal dictionary that maps IDs to elements
        /// </summary>
        private readonly IDictionary<uint, ElementWithTags> _idElementMap = new Dictionary<uint, ElementWithTags>();

        /// <summary>
        /// The internal dictionary that maps IDs to elements
        /// </summary>
        private readonly IDictionary<ElementWithTags, uint> _elementIdMap = new Dictionary<ElementWithTags, uint>();

        /// <summary>
        /// A sorted list of available IDs (smallest number first)
        /// </summary>
        private readonly List<uint> _freeIdList = new List<uint>();

        /// <summary>
        /// Object used for thread synchronization
        /// </summary>
        private readonly object _lockObject = new object();

        /// <summary>
        /// The largest known ID
        /// </summary>
        private uint _largestKnownId;

        #endregion

        #region Events

        /// <summary>
        /// Occurs when an element was unregistered
        /// </summary>
        public event EventHandler<ElementIdEventArgs> ElementUnregistered;

        /// <summary>
        /// Invokes the element unregistered event
        /// </summary>
        /// <param name="id">The id</param>
        /// <param name="element">The element</param>
        private void InvokeElementUnregistered(uint id, ElementWithTags element)
        {
            EventHandler<ElementIdEventArgs> unregistered = ElementUnregistered;
            if (unregistered != null) unregistered(null, new ElementIdEventArgs(id, element));
        }

        /// <summary>
        /// Occurs when an element was registered
        /// </summary>
        public  event EventHandler<ElementIdEventArgs> ElementRegistered;

        /// <summary>
        /// Invokes the element registered event
        /// </summary>
        /// <param name="id">The id</param>
        /// <param name="element">The element</param>
        private void InvokeElementRegistered(uint id, ElementWithTags element)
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
        public uint GetId(ElementWithTags element)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);

            lock(_lockObject)
            {
                if (!_elementIdMap.ContainsKey(element)) return 0;
                return _elementIdMap[element];
            }
        }

        /// <summary>
        /// Gets an id and creates a new entry if the element was unknown.
        /// </summary>
        /// <param name="element">The element.</param>
        /// <exception cref="ArgumentNullException">Thrown if the element was null</exception>
        /// <returns>The ID.</returns>
        public uint GetOrCreateId(ElementWithTags element)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);
            uint newId = 0;

            try
            {
                lock (_lockObject)
                {
                    // If the element is known, return it's ID
                    if (_elementIdMap.ContainsKey(element)) return _elementIdMap[element];

                    // If there is an old ID available in the list, use that
                    uint id;
                    if (_freeIdList.Count > 0)
                    {
                        id = _freeIdList[0];
                        _freeIdList.RemoveAt(0);
                    }
                    else // increase the largest known ID number and use it as the new ID
                    {
                        id = ++_largestKnownId;
                    }
                    Debug.Assert(id > 0, "ID out of range. Expected value greater than zero, but got: " + id);

                    // Add entries
                    _elementIdMap.Add(element, id);
                    _idElementMap.Add(id, element);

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
        public RegistrationResult RegisterKnownId(ElementWithTags element, uint id)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);
            if (id == 0) throw new ArgumentOutOfRangeException("id", id, Resources.ExceptionIdMustNotBeZero);

            bool registered = false;

            try
            {
                lock (_lockObject)
                {
                    if (_elementIdMap.ContainsKey(element)) return RegistrationResult.ElementAlreadyKnown;
                    else if (_idElementMap.ContainsKey(id)) return RegistrationResult.IdAlreadyKnown;

                    // Add entry
                    _elementIdMap.Add(element, id);
                    _idElementMap.Add(id, element);

                    // Set ID
                    if(_freeIdList.Contains(id))
                    {
                        _freeIdList.Remove(id);
                    }
                    else
                    {
                        Trace.Assert(id > _largestKnownId, "ID for registration is smaller or equal to largest known ID");

                        // Add missing IDs to the free ID list
                        uint startIndex = _largestKnownId + 1;
                        _largestKnownId = id;

                        for(uint i=startIndex; i<id; ++i)
                        {
                            _freeIdList.Add(i);
                        }
                        _freeIdList.Sort();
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
        public ElementWithTags GetElement(uint id)
        {
            if (id == 0) throw new ArgumentOutOfRangeException("id", id, Resources.ExceptionIdMustNotBeZero);

            lock(_lockObject)
            {
                if(!_idElementMap.ContainsKey(id)) return null;
                return _idElementMap[id];
            }
        }

        /// <summary>
        /// Frees an id (unregisteres an element)
        /// </summary>
        /// <param name="id">The id.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the id was 0</exception>
        /// <returns><c>true</c> if the element was removed successfully; <c>false</c> otherwise</returns>
        public bool FreeId(uint id)
        {
            if (id == 0) throw new ArgumentOutOfRangeException("id", id, Resources.ExceptionIdMustNotBeZero);

            ElementWithTags removedElement = null;

            try
            {
                lock (_lockObject)
                {
                    // Sanity check
                    if (!_idElementMap.ContainsKey(id)) return false;

                    // Remove the element
                    ElementWithTags element = _idElementMap[id];
                    _idElementMap.Remove(id);
                    _elementIdMap.Remove(element);

                    // Mark ID as free
                    if (id == _largestKnownId)
                    {
                        --_largestKnownId;
                    }
                    else
                    {
                        _freeIdList.Add(id);
                        _freeIdList.Sort();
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
        public bool FreeId(ElementWithTags element)
        {
            if (element == null) throw new ArgumentNullException("element", Resources.ExceptionElementReferenceMustNotBeNull);
            uint removedId = 0;

            try
            {
                lock (_lockObject)
                {
                    // Get the ID
                    uint id = GetId(element);
                    if (id == 0) return false;

                    // Remove entries
                    _elementIdMap.Remove(element);
                    _idElementMap.Remove(id);

                    // Mark ID as free
                    if (id == _largestKnownId)
                    {
                        --_largestKnownId;
                    }
                    else
                    {
                        _freeIdList.Add(id);
                        _freeIdList.Sort();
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
        internal int KnownElements
        {
            get { return _elementIdMap.Count; }
        }

        /// <summary>
        /// Removes all IDs
        /// </summary>
        internal void Purge()
        {
            lock (_lockObject)
            {
                _elementIdMap.Clear();
                _idElementMap.Clear();
                _freeIdList.Clear();
            }
        }
    }
}
