using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200022B RID: 555
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public class MaxiBarcodeData : BarcodeData
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x00013EB4 File Offset: 0x000132B4
		public MaxiBarcodeData() : base(BarcodeSymbology.Maxi, "DATA")
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x00008F48 File Offset: 0x00008348
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x00008F5C File Offset: 0x0000835C
		[Browsable(false)]
		public override BarcodeSymbology Symbology
		{
			get
			{
				return base.Symbology;
			}
			set
			{
				if (value != BarcodeSymbology.Maxi)
				{
					throw new ArgumentException("Symbology must be of type 'Maxi'", "value");
				}
				base.Symbology = BarcodeSymbology.Maxi;
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00013ED0 File Offset: 0x000132D0
		public override object Clone()
		{
			MaxiBarcodeData maxiBarcodeData = new MaxiBarcodeData();
			base.CopyTo(maxiBarcodeData);
			return maxiBarcodeData;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00013EEC File Offset: 0x000132EC
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "SymbolModel", StringHelper.FromEnum(MaxiBarcodeSymbolModel.MaxiCodeMode4)));
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00013F1C File Offset: 0x0001331C
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
			}
		}
	}
}
