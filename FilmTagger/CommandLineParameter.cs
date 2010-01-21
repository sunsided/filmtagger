using System;
using System.Collections.Generic;
using System.Text;

namespace FilmTagger
{
    /// <summary>
    /// A command line parameter
    /// </summary>
    public struct CommandLineParameter: IComparable<CommandLineParameter>, IEquatable<CommandLineParameter>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineParameter"/> struct.
        /// </summary>
        /// <param name="name">The name.</param>
        public CommandLineParameter(string name)
        {
            if (String.IsNullOrEmpty(name)) throw new ArgumentNullException("name");

            _parameterName = name;
            _parameterValue = null;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommandLineParameter"/> struct.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="value">The value.</param>
        public CommandLineParameter(string name, string value)
        {
            if(String.IsNullOrEmpty(name)) throw new ArgumentNullException("name");

            _parameterName = name;
            _parameterValue = value;
        }

        /// <summary>
        /// The name of the parameter
        /// </summary>
        private readonly string _parameterName;
        
        /// <summary>
        /// The parameter value or null, if this parameter is a flag
        /// </summary>
        private readonly string _parameterValue;

        /// <summary>
        /// The name of the parameter
        /// </summary>
        public string Name { get { return _parameterName; } }

        /// <summary>
        /// The parameter value or null, if this parameter is a flag
        /// </summary>
        public string Value { get { return _parameterValue; } }

        /// <summary>
        /// Gets a value indicating whether this instance has value.
        /// </summary>
        /// <value><c>true</c> if this instance has value; otherwise, <c>false</c>.</value>
        public bool HasValue
        {
            get { return _parameterValue != null; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is a flag.
        /// </summary>
        /// <value><c>true</c> if this instance is a flag; otherwise, <c>false</c>.</value>
        public bool IsFlag
        {
            get { return _parameterValue == null; }
        }

        /// <summary>
        /// Flattens this instance to a command line parameter string.
        /// </summary>
        /// <returns></returns>
        public string GetSafeRendering(string splitter)
        {
            if (String.IsNullOrEmpty(splitter)) splitter = "=";
            bool isShortParameter = (_parameterName.Length == 1);
            string parameter = (isShortParameter ? "-" : "--") + _parameterName;
            if (IsFlag) return parameter;
            string value = _parameterValue.Replace("\"", "\\\"");
            return string.Format("{0}{2}\"{1}\"", parameter, value, splitter);
        }

        /// <summary>
        /// Flattens this instance to a command line parameter string.
        /// </summary>
        /// <returns></returns>
        public string GetSafeRendering()
        {
            return GetSafeRendering("=");
        }

        #region General overrides

        /// <summary>
        /// Returns a hash code for this instance.
        /// </summary>
        /// <returns>
        /// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
        /// </returns>
        public override int GetHashCode()
        {
            return _parameterName.GetHashCode();
        }

        /// <summary>
        /// Returns a <see cref="System.String"/> that represents this instance.
        /// </summary>
        /// <returns>
        /// A <see cref="System.String"/> that represents this instance.
        /// </returns>
        public override string ToString()
        {
            if(HasValue) return String.Format("{0}: {1}", _parameterName, _parameterValue);
            return String.Format("{0} (flag)", _parameterName);
        }

        /// <summary>
        /// Determines whether the specified <see cref="System.Object"/> is equal to this instance.
        /// </summary>
        /// <param name="obj">The <see cref="System.Object"/> to compare with this instance.</param>
        /// <returns>
        /// 	<c>true</c> if the specified <see cref="System.Object"/> is equal to this instance; otherwise, <c>false</c>.
        /// </returns>
        public override bool Equals(object obj)
        {
            if (obj is CommandLineParameter) return Equals((CommandLineParameter)obj);
            if (obj is string) return String.Equals(_parameterValue, (string) obj);
            return base.Equals(obj);
        }

        #endregion

        #region Implementation of IComparable<CommandLineParameter>

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>
        /// A 32-bit signed integer that indicates the relative order of the objects being compared. The return value has the following meanings:
        /// Value
        /// Meaning
        /// Less than zero
        /// This object is less than the <paramref name="other"/> parameter.
        /// Zero
        /// This object is equal to <paramref name="other"/>.
        /// Greater than zero
        /// This object is greater than <paramref name="other"/>.
        /// </returns>
        public int CompareTo(CommandLineParameter other)
        {
            return _parameterName.CompareTo(other._parameterName);
        }

        #endregion

        #region Implementation of IEquatable<CommandLineParameter>

        /// <summary>
        /// Indicates whether the current object is equal to another object of the same type.
        /// </summary>
        /// <param name="other">An object to compare with this object.</param>
        /// <returns>
        /// true if the current object is equal to the <paramref name="other"/> parameter; otherwise, false.
        /// </returns>
        public bool Equals(CommandLineParameter other)
        {
            return String.Equals(_parameterName, other._parameterName);
        }

        #endregion
    }
}
