using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200022A RID: 554
	[Serializable]
	public class MaxiBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00008D14 File Offset: 0x00008114
		public override string FriendlyName
		{
			get
			{
				return "Maxi";
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00008D28 File Offset: 0x00008128
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.Maxi
			};
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00014050 File Offset: 0x00013450
		public override object Clone()
		{
			MaxiBarcodeWriteOptions maxiBarcodeWriteOptions = new MaxiBarcodeWriteOptions();
			this.CopyTo(maxiBarcodeWriteOptions);
			return maxiBarcodeWriteOptions;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001406C File Offset: 0x0001346C
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			MaxiBarcodeWriteOptions maxiBarcodeWriteOptions = options as MaxiBarcodeWriteOptions;
			if (maxiBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			maxiBarcodeWriteOptions._symbolModel = this._symbolModel;
			maxiBarcodeWriteOptions._Resolution = this._Resolution;
			maxiBarcodeWriteOptions._CountryCode = this._CountryCode;
			maxiBarcodeWriteOptions._ServiceClass = this._ServiceClass;
			maxiBarcodeWriteOptions._PostalCodeNum = this._PostalCodeNum;
			maxiBarcodeWriteOptions._PostalCodeChar = this._PostalCodeChar;
			maxiBarcodeWriteOptions._OpenSystemStandard = this._OpenSystemStandard;
			maxiBarcodeWriteOptions._Year = this._Year;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00014104 File Offset: 0x00013504
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			MaxiBarcodeSymbolModel symbolModel = this._symbolModel;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SymbolModel", StringHelper.FromEnum(symbolModel)));
			int resolution = this._Resolution;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "Resolution", StringHelper.FromInt32(resolution)));
			int countryCode = this._CountryCode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "CountryCode", StringHelper.FromInt32(countryCode)));
			int serviceClass = this._ServiceClass;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "ServiceClass", StringHelper.FromInt32(serviceClass)));
			int postalCodeNum = this._PostalCodeNum;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "PostalCodeNum", StringHelper.FromInt32(postalCodeNum)));
			string postalCodeChar = this._PostalCodeChar;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "PostalCodeChar", StringHelper.FromString(postalCodeChar)));
			bool openSystemStandard = this._OpenSystemStandard;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "OpenSystemStandard", StringHelper.FromBoolean(openSystemStandard)));
			int year = this._Year;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "Year", StringHelper.FromInt32(year)));
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00014240 File Offset: 0x00013640
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SymbolModel")
				{
					MaxiBarcodeSymbolModel symbolModel = StringHelper.ToEnum<MaxiBarcodeSymbolModel>(keyValuePair.Value);
					this._symbolModel = symbolModel;
				}
				else if (keyValuePair.Key == "Resolution")
				{
					this.Resolution = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "CountryCode")
				{
					this.CountryCode = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "ServiceClass")
				{
					this.ServiceClass = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "PostalCodeNum")
				{
					this.PostalCodeNum = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "PostalCodeChar")
				{
					this.PostalCodeChar = StringHelper.ToString(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "OpenSystemStandard")
				{
					bool openSystemStandard = StringHelper.ToBoolean(keyValuePair.Value);
					this._OpenSystemStandard = openSystemStandard;
				}
				else if (keyValuePair.Key == "Year")
				{
					this.Year = StringHelper.ToInt32(keyValuePair.Value);
				}
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00008D44 File Offset: 0x00008144
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00008D58 File Offset: 0x00008158
		[DisplayName("\t\t\tSymbol model")]
		[Description("Maxi symbol model")]
		[DefaultValue(MaxiBarcodeSymbolModel.MaxiCodeMode4)]
		[LEADPropertyOrder(2)]
		[Category("\t\tData")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		public MaxiBarcodeSymbolModel SymbolModel
		{
			get
			{
				return this._symbolModel;
			}
			set
			{
				this._symbolModel = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00008D6C File Offset: 0x0000816C
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00008D80 File Offset: 0x00008180
		[DefaultValue(300)]
		[Description("Resolution of the barcode. If the value is too small, a minimum of 194 pixels will be used. Must be a value greater than or equal to 194 and less than or equal to 1000")]
		[DisplayName("Resolution")]
		[Category("\tSize")]
		public int Resolution
		{
			get
			{
				return this._Resolution;
			}
			set
			{
				if (value - 194 <= 1006)
				{
					this._Resolution = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 194 and less than or equal to 1200");
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00008DBC File Offset: 0x000081BC
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00008DD0 File Offset: 0x000081D0
		[DisplayName("Country Code")]
		[Description("Country Code, Mode 2 and Mode 3")]
		[Category("\tMode2,3 Options")]
		[DefaultValue(123)]
		public int CountryCode
		{
			get
			{
				return this._CountryCode;
			}
			set
			{
				if (value <= 999)
				{
					this._CountryCode = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 999");
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00008E04 File Offset: 0x00008204
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00008E18 File Offset: 0x00008218
		[DefaultValue(123)]
		[DisplayName("Service Class")]
		[Category("\tMode2,3 Options")]
		[Description("Service Class, Mode 2 and Mode 3")]
		public int ServiceClass
		{
			get
			{
				return this._ServiceClass;
			}
			set
			{
				if (value <= 999)
				{
					this._ServiceClass = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 999");
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00008E4C File Offset: 0x0000824C
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00008E60 File Offset: 0x00008260
		[DefaultValue(123456789)]
		[DisplayName("Postal Code")]
		[Description("Postal Code Characters, Mode 2")]
		[Category("\tMode2 Options")]
		public int PostalCodeNum
		{
			get
			{
				return this._PostalCodeNum;
			}
			set
			{
				if (value <= 999999999)
				{
					this._PostalCodeNum = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 999999999");
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00008E94 File Offset: 0x00008294
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00008EA8 File Offset: 0x000082A8
		[DefaultValue("ABCDEF")]
		[Description("Postal Code Characters, Mode 3")]
		[DisplayName("Postal Code")]
		[Category("\tMode3 Options")]
		public string PostalCodeChar
		{
			get
			{
				return this._PostalCodeChar;
			}
			set
			{
				if (value.Length > 6)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be 6 characters only");
				}
				this._PostalCodeChar = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00008ED8 File Offset: 0x000082D8
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x00008EEC File Offset: 0x000082EC
		[Description("Postal Code, Mode 2 and Mode 3")]
		[DefaultValue(false)]
		[DisplayName("Open System Standard")]
		[Category("\tMode2,3 Options")]
		public bool OpenSystemStandard
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._OpenSystemStandard;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._OpenSystemStandard = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00008F00 File Offset: 0x00008300
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00008F14 File Offset: 0x00008314
		[Category("\tMode2,3 Options")]
		[DefaultValue(99)]
		[Description("Year, Mode 2 and Mode 3")]
		[DisplayName("Year")]
		public int Year
		{
			get
			{
				return this._Year;
			}
			set
			{
				if (value <= 99)
				{
					this._Year = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 99");
			}
		}

		// Token: 0x040006A1 RID: 1697
		private MaxiBarcodeSymbolModel _symbolModel = MaxiBarcodeSymbolModel.MaxiCodeMode4;

		// Token: 0x040006A2 RID: 1698
		private int _Resolution = 300;

		// Token: 0x040006A3 RID: 1699
		private int _CountryCode = 123;

		// Token: 0x040006A4 RID: 1700
		private int _ServiceClass = 123;

		// Token: 0x040006A5 RID: 1701
		private int _PostalCodeNum = 123456789;

		// Token: 0x040006A6 RID: 1702
		private string _PostalCodeChar = "ABCDEF";

		// Token: 0x040006A7 RID: 1703
		private bool _OpenSystemStandard = false;

		// Token: 0x040006A8 RID: 1704
		private int _Year = 99;
	}
}
