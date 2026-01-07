using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;

namespace Leadtools.Barcode
{
	// Token: 0x02000229 RID: 553
	[Serializable]
	public class MaxiBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x00008CE4 File Offset: 0x000080E4
		public override string FriendlyName
		{
			get
			{
				return "Maxi";
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00008CF8 File Offset: 0x000080F8
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.Maxi
			};
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00013F80 File Offset: 0x00013380
		public override object Clone()
		{
			MaxiBarcodeReadOptions maxiBarcodeReadOptions = new MaxiBarcodeReadOptions();
			this.CopyTo(maxiBarcodeReadOptions);
			return maxiBarcodeReadOptions;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00013F9C File Offset: 0x0001339C
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (!(options is MaxiBarcodeReadOptions))
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00013FD4 File Offset: 0x000133D4
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00013FE4 File Offset: 0x000133E4
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
		}
	}
}
