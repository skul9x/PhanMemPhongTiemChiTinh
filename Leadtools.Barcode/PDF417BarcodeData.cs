using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000224 RID: 548
	[Serializable]
	public class PDF417BarcodeData : BarcodeData
	{
		// Token: 0x0600053B RID: 1339 RVA: 0x000128CC File Offset: 0x00011CCC
		public PDF417BarcodeData() : base(BarcodeSymbology.PDF417, "DATA")
		{
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x00008A04 File Offset: 0x00007E04
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x00008A18 File Offset: 0x00007E18
		[Browsable(false)]
		public override BarcodeSymbology Symbology
		{
			get
			{
				return base.Symbology;
			}
			set
			{
				if (value != BarcodeSymbology.PDF417)
				{
					throw new ArgumentException("Symbology must be of type 'PDF417'", "value");
				}
				base.Symbology = BarcodeSymbology.PDF417;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000128F0 File Offset: 0x00011CF0
		public override object Clone()
		{
			PDF417BarcodeData pdf417BarcodeData = new PDF417BarcodeData();
			base.CopyTo(pdf417BarcodeData);
			pdf417BarcodeData._group = this._group;
			return pdf417BarcodeData;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00012918 File Offset: 0x00011D18
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			int group = this._group;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "Group", StringHelper.FromInt32(group)));
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001294C File Offset: 0x00011D4C
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "Group")
				{
					int group = StringHelper.ToInt32(keyValuePair.Value);
					this._group = group;
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00008A44 File Offset: 0x00007E44
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x00008A58 File Offset: 0x00007E58
		[Browsable(false)]
		public int Group
		{
			get
			{
				return this._group;
			}
			set
			{
				this._group = value;
			}
		}

		// Token: 0x04000699 RID: 1689
		private int _group = 0;
	}
}
