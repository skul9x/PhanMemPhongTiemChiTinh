using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200021E RID: 542
	[Serializable]
	public class PostNetPlanetBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00008570 File Offset: 0x00007970
		public override string FriendlyName
		{
			get
			{
				return "POSTNET and Planet";
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00008584 File Offset: 0x00007984
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.PostNet,
				BarcodeSymbology.Planet
			};
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000135BC File Offset: 0x000129BC
		public override object Clone()
		{
			PostNetPlanetBarcodeReadOptions postNetPlanetBarcodeReadOptions = new PostNetPlanetBarcodeReadOptions();
			this.CopyTo(postNetPlanetBarcodeReadOptions);
			return postNetPlanetBarcodeReadOptions;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000135D8 File Offset: 0x000129D8
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			PostNetPlanetBarcodeReadOptions postNetPlanetBarcodeReadOptions = options as PostNetPlanetBarcodeReadOptions;
			if (postNetPlanetBarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			postNetPlanetBarcodeReadOptions._searchDirection = this._searchDirection;
			postNetPlanetBarcodeReadOptions._granularity = this._granularity;
			postNetPlanetBarcodeReadOptions._whiteLinesNumber = this._whiteLinesNumber;
			postNetPlanetBarcodeReadOptions._returnCheckDigit = this._returnCheckDigit;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00013640 File Offset: 0x00012A40
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeSearchDirection searchDirection = this._searchDirection;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "SearchDirection", StringHelper.FromEnum(searchDirection)));
			int granularity = this._granularity;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "Granularity", StringHelper.FromInt32(granularity)));
			int whiteLinesNumber = this._whiteLinesNumber;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "WhiteLinesNumber", StringHelper.FromInt32(whiteLinesNumber)));
			BarcodeReturnCheckDigit returnCheckDigit = this._returnCheckDigit;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReturnCheckDigit", StringHelper.FromEnum(returnCheckDigit)));
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000136EC File Offset: 0x00012AEC
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SearchDirection")
				{
					BarcodeSearchDirection searchDirection = StringHelper.ToEnum<BarcodeSearchDirection>(keyValuePair.Value);
					this._searchDirection = searchDirection;
				}
				else if (keyValuePair.Key == "Granularity")
				{
					this.Granularity = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "WhiteLinesNumber")
				{
					this.WhiteLinesNumber = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "ReturnCheckDigit")
				{
					BarcodeReturnCheckDigit returnCheckDigit = StringHelper.ToEnum<BarcodeReturnCheckDigit>(keyValuePair.Value);
					this._returnCheckDigit = returnCheckDigit;
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x000085A4 File Offset: 0x000079A4
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x000085B8 File Offset: 0x000079B8
		[DefaultValue(BarcodeSearchDirection.Horizontal)]
		[Category("\t\t\t\t\tDirection")]
		[Description("Direction to search for barcodes")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Search direction")]
		public BarcodeSearchDirection SearchDirection
		{
			get
			{
				return this._searchDirection;
			}
			set
			{
				this._searchDirection = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x000085CC File Offset: 0x000079CC
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x000085E0 File Offset: 0x000079E0
		[Description("Number of scanned lines per column to skip when reading a barcode. A value of 9 means that each tenth line will be scanned when looking for a barcode. Scanning every line will slow the search process while skipping too many lines may skip over the barcode. Must be a value greater than or equal to 1")]
		[DefaultValue(9)]
		[DisplayName("Granularity")]
		[Category("\t\t\tOptions")]
		public int Granularity
		{
			get
			{
				return this._granularity;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1");
				}
				this._granularity = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00008610 File Offset: 0x00007A10
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x00008624 File Offset: 0x00007A24
		[Category("\t\t\tOptions")]
		[DisplayName("White line number")]
		[DefaultValue(3)]
		[Description("The number of lines of white space above and below the barcode symbol. Minimum value is 0")]
		public int WhiteLinesNumber
		{
			get
			{
				return this._whiteLinesNumber;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0");
				}
				this._whiteLinesNumber = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00008654 File Offset: 0x00007A54
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00008668 File Offset: 0x00007A68
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Return Check Digit")]
		[DefaultValue(BarcodeReturnCheckDigit.Default)]
		[Category("\t\tError Checking and Correction")]
		[Description("Controls if the error check digit is returned as part of the data string when reading a barcode.")]
		public BarcodeReturnCheckDigit ReturnCheckDigit
		{
			get
			{
				return this._returnCheckDigit;
			}
			set
			{
				this._returnCheckDigit = value;
			}
		}

		// Token: 0x0400068A RID: 1674
		private BarcodeSearchDirection _searchDirection = BarcodeSearchDirection.Horizontal;

		// Token: 0x0400068B RID: 1675
		private int _granularity = 9;

		// Token: 0x0400068C RID: 1676
		private int _whiteLinesNumber = 3;

		// Token: 0x0400068D RID: 1677
		private BarcodeReturnCheckDigit _returnCheckDigit = BarcodeReturnCheckDigit.Default;
	}
}
