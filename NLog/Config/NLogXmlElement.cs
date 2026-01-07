using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace NLog.Config
{
	/// <summary>
	/// Represents simple XML element with case-insensitive attribute semantics.
	/// </summary>
	// Token: 0x02000037 RID: 55
	internal class NLogXmlElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.NLogXmlElement" /> class.
		/// </summary>
		/// <param name="inputUri">The input URI.</param>
		// Token: 0x06000176 RID: 374 RVA: 0x00005CB8 File Offset: 0x00003EB8
		public NLogXmlElement(string inputUri) : this()
		{
			using (XmlReader xmlReader = XmlReader.Create(inputUri))
			{
				xmlReader.MoveToContent();
				this.Parse(xmlReader);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.NLogXmlElement" /> class.
		/// </summary>
		/// <param name="reader">The reader to initialize element from.</param>
		// Token: 0x06000177 RID: 375 RVA: 0x00005CFC File Offset: 0x00003EFC
		public NLogXmlElement(XmlReader reader) : this()
		{
			this.Parse(reader);
		}

		/// <summary>
		/// Prevents a default instance of the <see cref="T:NLog.Config.NLogXmlElement" /> class from being created.
		/// </summary>
		// Token: 0x06000178 RID: 376 RVA: 0x00005D0B File Offset: 0x00003F0B
		private NLogXmlElement()
		{
			this.AttributeValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			this.Children = new List<NLogXmlElement>();
		}

		/// <summary>
		/// Gets the element name.
		/// </summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00005D2E File Offset: 0x00003F2E
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00005D36 File Offset: 0x00003F36
		public string LocalName { get; private set; }

		/// <summary>
		/// Gets the dictionary of attribute values.
		/// </summary>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00005D3F File Offset: 0x00003F3F
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00005D47 File Offset: 0x00003F47
		public Dictionary<string, string> AttributeValues { get; private set; }

		/// <summary>
		/// Gets the collection of child elements.
		/// </summary>
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00005D50 File Offset: 0x00003F50
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00005D58 File Offset: 0x00003F58
		public IList<NLogXmlElement> Children { get; private set; }

		/// <summary>
		/// Gets the value of the element.
		/// </summary>
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00005D61 File Offset: 0x00003F61
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00005D69 File Offset: 0x00003F69
		public string Value { get; private set; }

		/// <summary>
		/// Returns children elements with the specified element name.
		/// </summary>
		/// <param name="elementName">Name of the element.</param>
		/// <returns>Children elements with the specified element name.</returns>
		// Token: 0x06000181 RID: 385 RVA: 0x00005D74 File Offset: 0x00003F74
		public IEnumerable<NLogXmlElement> Elements(string elementName)
		{
			List<NLogXmlElement> list = new List<NLogXmlElement>();
			foreach (NLogXmlElement nlogXmlElement in this.Children)
			{
				if (nlogXmlElement.LocalName.Equals(elementName, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(nlogXmlElement);
				}
			}
			return list;
		}

		/// <summary>
		/// Gets the required attribute.
		/// </summary>
		/// <param name="attributeName">Name of the attribute.</param>
		/// <returns>Attribute value.</returns>
		/// <remarks>Throws if the attribute is not specified.</remarks>
		// Token: 0x06000182 RID: 386 RVA: 0x00005DD8 File Offset: 0x00003FD8
		public string GetRequiredAttribute(string attributeName)
		{
			string optionalAttribute = this.GetOptionalAttribute(attributeName, null);
			if (optionalAttribute == null)
			{
				throw new NLogConfigurationException(string.Concat(new string[]
				{
					"Expected ",
					attributeName,
					" on <",
					this.LocalName,
					" />"
				}));
			}
			return optionalAttribute;
		}

		/// <summary>
		/// Gets the optional boolean attribute value.
		/// </summary>
		/// <param name="attributeName">Name of the attribute.</param>
		/// <param name="defaultValue">Default value to return if the attribute is not found.</param>
		/// <returns>Boolean attribute value or default.</returns>
		// Token: 0x06000183 RID: 387 RVA: 0x00005E2C File Offset: 0x0000402C
		public bool GetOptionalBooleanAttribute(string attributeName, bool defaultValue)
		{
			string value;
			if (!this.AttributeValues.TryGetValue(attributeName, out value))
			{
				return defaultValue;
			}
			return Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Gets the optional attribute value.
		/// </summary>
		/// <param name="attributeName">Name of the attribute.</param>
		/// <param name="defaultValue">The default value.</param>
		/// <returns>Value of the attribute or default value.</returns>
		// Token: 0x06000184 RID: 388 RVA: 0x00005E58 File Offset: 0x00004058
		public string GetOptionalAttribute(string attributeName, string defaultValue)
		{
			string result;
			if (!this.AttributeValues.TryGetValue(attributeName, out result))
			{
				result = defaultValue;
			}
			return result;
		}

		/// <summary>
		/// Asserts that the name of the element is among specified element names.
		/// </summary>
		/// <param name="allowedNames">The allowed names.</param>
		// Token: 0x06000185 RID: 389 RVA: 0x00005E78 File Offset: 0x00004078
		public void AssertName(params string[] allowedNames)
		{
			foreach (string value in allowedNames)
			{
				if (this.LocalName.Equals(value, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			throw new InvalidOperationException(string.Concat(new string[]
			{
				"Assertion failed. Expected element name '",
				string.Join("|", allowedNames),
				"', actual: '",
				this.LocalName,
				"'."
			}));
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00005EEC File Offset: 0x000040EC
		private void Parse(XmlReader reader)
		{
			if (reader.MoveToFirstAttribute())
			{
				do
				{
					this.AttributeValues.Add(reader.LocalName, reader.Value);
				}
				while (reader.MoveToNextAttribute());
				reader.MoveToElement();
			}
			this.LocalName = reader.LocalName;
			if (!reader.IsEmptyElement)
			{
				while (reader.Read())
				{
					if (reader.NodeType == XmlNodeType.EndElement)
					{
						return;
					}
					if (reader.NodeType == XmlNodeType.CDATA || reader.NodeType == XmlNodeType.Text)
					{
						this.Value += reader.Value;
					}
					else if (reader.NodeType == XmlNodeType.Element)
					{
						this.Children.Add(new NLogXmlElement(reader));
					}
				}
			}
		}
	}
}
