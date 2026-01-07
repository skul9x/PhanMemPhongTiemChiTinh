using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000222 RID: 546
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public class DatamatrixBarcodeData : BarcodeData
	{
		// Token: 0x0600052A RID: 1322 RVA: 0x0000FFB0 File Offset: 0x0000F3B0
		public DatamatrixBarcodeData() : base(BarcodeSymbology.Datamatrix, "DATA")
		{
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x000088F8 File Offset: 0x00007CF8
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0000890C File Offset: 0x00007D0C
		[Browsable(false)]
		public override BarcodeSymbology Symbology
		{
			get
			{
				return base.Symbology;
			}
			set
			{
				if (value != BarcodeSymbology.Datamatrix)
				{
					throw new ArgumentException("Symbology must be of type 'Datamatrix'", "value");
				}
				base.Symbology = BarcodeSymbology.Datamatrix;
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0000FFD4 File Offset: 0x0000F3D4
		public override object Clone()
		{
			DatamatrixBarcodeData datamatrixBarcodeData = new DatamatrixBarcodeData();
			base.CopyTo(datamatrixBarcodeData);
			datamatrixBarcodeData._symbolSize = this._symbolSize;
			return datamatrixBarcodeData;
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0000FFFC File Offset: 0x0000F3FC
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			DatamatrixBarcodeSymbolSize symbolSize = this._symbolSize;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "SymbolSize", StringHelper.FromEnum(symbolSize)));
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00010034 File Offset: 0x0000F434
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SymbolSize")
				{
					DatamatrixBarcodeSymbolSize symbolSize = StringHelper.ToEnum<DatamatrixBarcodeSymbolSize>(keyValuePair.Value);
					this._symbolSize = symbolSize;
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x00008938 File Offset: 0x00007D38
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0000894C File Offset: 0x00007D4C
		[LEADPropertyOrder(2)]
		[DefaultValue(DatamatrixBarcodeSymbolSize.AutoSize)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("\t\t\tSymbol size")]
		[Category("\t\tData")]
		[Description("Datamatrix symbol size")]
		public DatamatrixBarcodeSymbolSize SymbolSize
		{
			get
			{
				return this._symbolSize;
			}
			set
			{
				this._symbolSize = value;
			}
		}

		// Token: 0x04000697 RID: 1687
		private DatamatrixBarcodeSymbolSize _symbolSize = DatamatrixBarcodeSymbolSize.AutoSize;
	}
}
