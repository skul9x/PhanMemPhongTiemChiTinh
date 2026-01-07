using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;

namespace Leadtools.Barcode
{
	// Token: 0x0200022C RID: 556
	[Serializable]
	public class MicroQRBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00008F88 File Offset: 0x00008388
		public override string FriendlyName
		{
			get
			{
				return "MicroQR";
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00008F9C File Offset: 0x0000839C
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.MicroQR
			};
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x000148C4 File Offset: 0x00013CC4
		public override object Clone()
		{
			MicroQRBarcodeReadOptions microQRBarcodeReadOptions = new MicroQRBarcodeReadOptions();
			this.CopyTo(microQRBarcodeReadOptions);
			return microQRBarcodeReadOptions;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x000148E0 File Offset: 0x00013CE0
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (!(options is MicroQRBarcodeReadOptions))
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00014918 File Offset: 0x00013D18
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00014928 File Offset: 0x00013D28
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
		}
	}
}
