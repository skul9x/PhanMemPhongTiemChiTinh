using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200021A RID: 538
	[Serializable]
	public class PatchCodeBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00007EF0 File Offset: 0x000072F0
		public override string FriendlyName
		{
			get
			{
				return "Patch Code";
			}
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00007F04 File Offset: 0x00007304
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.PatchCode
			};
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000125E0 File Offset: 0x000119E0
		public override object Clone()
		{
			PatchCodeBarcodeReadOptions patchCodeBarcodeReadOptions = new PatchCodeBarcodeReadOptions();
			this.CopyTo(patchCodeBarcodeReadOptions);
			return patchCodeBarcodeReadOptions;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000125FC File Offset: 0x000119FC
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			PatchCodeBarcodeReadOptions patchCodeBarcodeReadOptions = options as PatchCodeBarcodeReadOptions;
			if (patchCodeBarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			patchCodeBarcodeReadOptions._searchDirection = this._searchDirection;
			patchCodeBarcodeReadOptions._granularity = this._granularity;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001264C File Offset: 0x00011A4C
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeSearchDirection searchDirection = this._searchDirection;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "SearchDirection", StringHelper.FromEnum(searchDirection)));
			int granularity = this._granularity;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "Granularity", StringHelper.FromInt32(granularity)));
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000126A8 File Offset: 0x00011AA8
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
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00007F20 File Offset: 0x00007320
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00007F34 File Offset: 0x00007334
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

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00007F48 File Offset: 0x00007348
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x00007F5C File Offset: 0x0000735C
		[DisplayName("Granularity")]
		[Description("Number of scanned lines per column to skip when reading a barcode. A value of 9 means that each tenth line will be scanned when looking for a barcode. Scanning every line will slow the search process while skipping too many lines may skip over the barcode. Must be a value greater than or equal to 1")]
		[DefaultValue(9)]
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

		// Token: 0x0400066C RID: 1644
		private BarcodeSearchDirection _searchDirection = BarcodeSearchDirection.Horizontal;

		// Token: 0x0400066D RID: 1645
		private int _granularity = 9;
	}
}
