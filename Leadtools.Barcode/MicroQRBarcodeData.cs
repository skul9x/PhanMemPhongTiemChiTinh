using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200022E RID: 558
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public class MicroQRBarcodeData : BarcodeData
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x00014818 File Offset: 0x00013C18
		public MicroQRBarcodeData() : base(BarcodeSymbology.MicroQR, "DATA")
		{
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x00009058 File Offset: 0x00008458
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0000906C File Offset: 0x0000846C
		[Browsable(false)]
		public override BarcodeSymbology Symbology
		{
			get
			{
				return base.Symbology;
			}
			set
			{
				if (value != BarcodeSymbology.MicroQR)
				{
					throw new ArgumentException("Symbology must be of type 'MicroQR'", "value");
				}
				base.Symbology = BarcodeSymbology.MicroQR;
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00014834 File Offset: 0x00013C34
		public override object Clone()
		{
			MicroQRBarcodeData microQRBarcodeData = new MicroQRBarcodeData();
			base.CopyTo(microQRBarcodeData);
			return microQRBarcodeData;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00014850 File Offset: 0x00013C50
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00014860 File Offset: 0x00013C60
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
			}
		}
	}
}
