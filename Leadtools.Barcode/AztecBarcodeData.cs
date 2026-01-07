using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000228 RID: 552
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public class AztecBarcodeData : BarcodeData
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x000143E0 File Offset: 0x000137E0
		public AztecBarcodeData() : base(BarcodeSymbology.Aztec, "DATA")
		{
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00008CA4 File Offset: 0x000080A4
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x00008CB8 File Offset: 0x000080B8
		[Browsable(false)]
		public override BarcodeSymbology Symbology
		{
			get
			{
				return base.Symbology;
			}
			set
			{
				if (value != BarcodeSymbology.Aztec)
				{
					throw new ArgumentException("Symbology must be of type 'Aztec'", "value");
				}
				base.Symbology = BarcodeSymbology.Aztec;
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x000143FC File Offset: 0x000137FC
		public override object Clone()
		{
			AztecBarcodeData aztecBarcodeData = new AztecBarcodeData();
			base.CopyTo(aztecBarcodeData);
			return aztecBarcodeData;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00014418 File Offset: 0x00013818
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00014428 File Offset: 0x00013828
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
			}
		}
	}
}
