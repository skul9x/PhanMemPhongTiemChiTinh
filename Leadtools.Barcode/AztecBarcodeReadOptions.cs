using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;

namespace Leadtools.Barcode
{
	// Token: 0x02000226 RID: 550
	[Serializable]
	public class AztecBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00008AD4 File Offset: 0x00007ED4
		public override string FriendlyName
		{
			get
			{
				return "Aztec";
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00008AE8 File Offset: 0x00007EE8
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.Aztec
			};
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001448C File Offset: 0x0001388C
		public override object Clone()
		{
			AztecBarcodeReadOptions aztecBarcodeReadOptions = new AztecBarcodeReadOptions();
			this.CopyTo(aztecBarcodeReadOptions);
			return aztecBarcodeReadOptions;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000144A8 File Offset: 0x000138A8
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (!(options is AztecBarcodeReadOptions))
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000144E0 File Offset: 0x000138E0
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000144F0 File Offset: 0x000138F0
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
		}
	}
}
