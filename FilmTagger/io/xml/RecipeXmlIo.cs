using System;
using System.Globalization;
using System.Xml;
using FilmTagger.elements;
using FilmTagger.elements.@base;
using FilmTagger.elements.enums;

namespace FilmTagger.io.xml
{
    /// <summary>
    /// I/O for lens data
    /// </summary>
    public sealed class RecipeXmlIo : IXmlIo<DevelopmentRecipe>
    {
        /// <summary>
        /// The XML tag of this element
        /// </summary>
        public string XmlTag
        {
            get { return "Recipe"; }
        }

        /// <summary>
        /// Loads a new instance from an XML reader
        /// </summary>
        /// <param name="reader">The reader to use</param>
        /// <returns>The loaded instance</returns>
        public DevelopmentRecipe LoadFromXml(XmlReader reader)
        {
            // Skip file start
            if (reader.NodeType == XmlNodeType.None) reader.Read();
            if (reader.NodeType == XmlNodeType.XmlDeclaration) reader.Read();

            // Check for correct node type and name
            if (reader.NodeType != XmlNodeType.Element) throw new ApplicationException("Cannot read DevelopmentRecipe entity from the given XML position. Node type: " + reader.NodeType);
            if (!String.Equals(XmlTag, reader.Name, StringComparison.InvariantCultureIgnoreCase)) throw new ApplicationException("Cannot read DevelopmentRecipe entity from the given XML position. Node name: " + reader.Name);

            // Read ID
            uint id; if (!UInt32.TryParse(reader["id"], out id)) id = 0;

            // Values to read
            Film film = null;
            Developer developer = null;
            int targetSensitivity = 0, filmDevRecipe = 0;
            string dilutionEx = null;
            int dilutionValue = -1;
            bool standDevelopment = false;
            TimeSpan developmentTime = TimeSpan.Zero;
            float temperature = 0.0F;
            TemperatureUnit tempUnit = TemperatureUnit.Unknown;

            // Tag reader
            ElementWithTags tags = null;
            TagXmlIo tagXmlIo = new TagXmlIo();

            // Loop contents
            bool canSkip = false;
            while (canSkip || reader.Read())
            {
                canSkip = false;
                switch(reader.Name.ToUpperInvariant())
                {
                    case "FILMREF":
                        {
                            uint filmId;
                            if (!UInt32.TryParse(reader["id"], NumberStyles.Any, CultureInfo.InvariantCulture, out filmId)) filmId = 0;
                            film = (Film)InternalIdManager.GetElement(filmId);
                            break;
                        }
                    case "DEVELOPERREF":
                        {
                            uint developerId;
                            if (!UInt32.TryParse(reader["id"], NumberStyles.Any, CultureInfo.InvariantCulture, out developerId)) developerId = 0;
                            developer = (Developer)InternalIdManager.GetElement(developerId);
                            break;
                        }
                    case "TARGETSENSITIVITY":
                        {
                            if (!Int32.TryParse(reader["value"], NumberStyles.Any, CultureInfo.InvariantCulture, out targetSensitivity)) targetSensitivity = 0;
                            break;
                        }
                    case "FILMDEVRECIPE":
                        {
                            if (!Int32.TryParse(reader["number"], NumberStyles.Any, CultureInfo.InvariantCulture, out filmDevRecipe)) filmDevRecipe = 0;
                            break;
                        }
                    case "DILUTION":
                        {
                            bool isStock;
                            if (Boolean.TryParse(reader["stock"], out isStock) && isStock)
                            {
                                dilutionValue = 0;
                            }
                            else
                            {
                                bool isExtended;
                                if(Boolean.TryParse(reader["extended"], out isExtended) && isExtended)
                                {
                                    // extended
                                    dilutionEx = reader.ReadElementContentAsString();
                                    canSkip = true;
                                }
                                else
                                {
                                    // simple
                                    dilutionValue = reader.ReadElementContentAsInt();
                                    canSkip = true;
                                }
                            }
                            break;
                        }
                    case "DEVELOPMENTTIME":
                        {
                            if (!Boolean.TryParse(reader["standDevelopment"], out standDevelopment)) standDevelopment = false;
                            string value = reader.ReadElementContentAsString();
                            if (!TimeSpan.TryParse(value, out developmentTime)) developmentTime = TimeSpan.Zero;
                            canSkip = true;
                            break;
                        }
                    case "TEMPERATURE":
                        {
                            if (!Single.TryParse(reader["value"], NumberStyles.Any, CultureInfo.InvariantCulture, out temperature)) temperature = 0.0F;
                            
                            int unit;
                            if (!Int32.TryParse(reader["unit"], NumberStyles.Any, CultureInfo.InvariantCulture, out unit)) unit = -1;

                            // Get unit
                            if (Enum.IsDefined(typeof(TemperatureUnit), unit))
                            {
                                tempUnit = (TemperatureUnit)unit;
                            }
                            else
                            {
                                tempUnit = TemperatureUnit.Unknown;
                            }
                            break;
                        }
                    case TagXmlIo.XmlTagUpperInvariant:
                        {
                            XmlReader tagReader = reader.ReadSubtree();
                            tagReader.Read();
                            tags = tagXmlIo.LoadFromXml(tagReader);
                            tagReader.Close();
                            break;
                        }
                }
            } 

            // Create lens instance
            DevelopmentRecipe instance = new DevelopmentRecipe(film, developer);
            if (dilutionValue >= 0) instance.SetDilution(dilutionValue);
            if (!String.IsNullOrEmpty(dilutionEx)) instance.SetDilution(dilutionEx);
            if (temperature > 0.0F) instance.SetTemperature(temperature, tempUnit);
            if (filmDevRecipe > 0) instance.FilmDevRecipe = filmDevRecipe;
            if (targetSensitivity > 0) instance.TargetSensitivityASA = targetSensitivity;
            if (developmentTime != TimeSpan.Zero)
            {
                instance.DevelopmentTime = developmentTime;
                instance.IsStandDevelopment = standDevelopment;
            }
            instance.AddTags(tags);

            // Register element
            if (id > 0) InternalIdManager.RegisterKnownId(instance, id);
            else InternalIdManager.GetOrCreateId(instance);

            return instance;
        }

        /// <summary>
        /// Writes an existing instance to an XML writer
        /// </summary>
        /// <param name="writer">The writer to use</param>
        /// <param name="instance">The instance to write</param>
        public void WriteToXml(XmlWriter writer, DevelopmentRecipe instance)
        {
            writer.WriteStartElement(XmlTag);
            uint id = InternalIdManager.GetId(instance);
            if (id > 0) writer.WriteAttributeString("id", id.ToString(CultureInfo.InvariantCulture));
            
            // Write film and developer
            writer.WriteStartElement("FilmRef");
            writer.WriteAttributeString("id", instance.Film.GetId().ToString(CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            writer.WriteStartElement("DeveloperRef");
            writer.WriteAttributeString("id", instance.Developer.GetId().ToString(CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            // Write Dilution
            if (instance.HasDilutionValue)
            {
                writer.WriteComment(instance.DilutionTag);
                writer.WriteStartElement("Dilution");
                if (instance.IsStockSolution)
                {
                    writer.WriteAttributeString("stock", Boolean.TrueString);
                }
                else
                {
                    writer.WriteAttributeString("extended", instance.HasExtendedDilutionValue ? Boolean.TrueString : Boolean.FalseString);
                    if (instance.HasExtendedDilutionValue)
                    {
                        writer.WriteCData(instance.DilutionEx);
                    }
                    else
                    {
                        writer.WriteValue(instance.Dilution);
                    }
                }
                writer.WriteEndElement();
            }

            // Target sensitivity
            writer.WriteStartElement("TargetSensitivity");
            writer.WriteAttributeString("value", instance.TargetSensitivityASA.ToString(CultureInfo.InvariantCulture));
            writer.WriteEndElement();

            // Development time
            if (instance.HasDevelopmentTime)
            {
                writer.WriteStartElement("DevelopmentTime");
                writer.WriteAttributeString("standDevelopment", instance.IsStandDevelopment ? Boolean.TrueString : Boolean.FalseString);
                writer.WriteValue(instance.DevelopmentTime.ToString());
                writer.WriteEndElement();
            }

            // Temperature
            if (instance.HasTemperature)
            {
                writer.WriteComment(instance.TemperatureWithUnit);
                writer.WriteStartElement("Temperature");
                writer.WriteAttributeString("value", instance.Temperature.ToString("0.00", CultureInfo.InvariantCulture));
                writer.WriteAttributeString("unit", ((int) instance.TemperatureUnit).ToString(CultureInfo.InvariantCulture));
                writer.WriteEndElement();
            }

            // FilmDev
            if (instance.HasFilmDevRecipe)
            {
                writer.WriteComment(instance.FilmDevURL);
                writer.WriteStartElement("FilmDevRecipe");
                writer.WriteAttributeString("number", instance.FilmDevRecipe.ToString(CultureInfo.InvariantCulture));
                writer.WriteEndElement();
            }

            // Write the tags
            TagXmlIo tags = new TagXmlIo();
            tags.WriteToXml(writer, instance);

            writer.WriteEndElement();
        }
    }
}