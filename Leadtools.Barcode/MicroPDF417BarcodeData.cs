using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000223 RID: 547
	[Serializable]
	public class MicroPDF417BarcodeData : BarcodeData
	{
		// Token: 0x06000532 RID: 1330 RVA: 0x0001106C File Offset: 0x0001046C
		public MicroPDF417BarcodeData() : base(BarcodeSymbology.MicroPDF417, "DATA")
		{
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00008960 File Offset: 0x00007D60
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00008974 File Offset: 0x00007D74
		[Browsable(false)]
		public override BarcodeSymbology Symbology
		{
			get
			{
				return base.Symbology;
			}
			set
			{
				if (value != BarcodeSymbology.MicroPDF417)
				{
					throw new ArgumentException("Symbology must be of type 'MicroPDF417'", "value");
				}
				base.Symbology = BarcodeSymbology.MicroPDF417;
			}
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x00011090 File Offset: 0x00010490
		public override object Clone()
		{
			MicroPDF417BarcodeData microPDF417BarcodeData = new MicroPDF417BarcodeData();
			base.CopyTo(microPDF417BarcodeData);
			microPDF417BarcodeData._dataCode = this._dataCode;
			return microPDF417BarcodeData;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000110B8 File Offset: 0x000104B8
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			uint dataCode = this._dataCode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "DataCode", StringHelper.FromInt32((int)dataCode)));
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x000110EC File Offset: 0x000104EC
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "DataCode")
				{
					uint dataCode = (uint)StringHelper.ToInt32(keyValuePair.Value);
					this._dataCode = dataCode;
				}
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x000089A0 File Offset: 0x00007DA0
		[Browsable(false)]
		public bool IsLinked
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				uint dataCode = this._dataCode;
				int num;
				if (dataCode != 906U && dataCode != 907U && dataCode != 912U && dataCode != 914U)
				{
					num = 0;
				}
				else
				{
					num = 1;
				}
				return (byte)num != 0;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x000089DC File Offset: 0x00007DDC
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x000089F0 File Offset: 0x00007DF0
		[CLSCompliant(false)]
		[Browsable(false)]
		public uint DataCode
		{
			get
			{
				return this._dataCode;
			}
			set
			{
				this._dataCode = value;
			}
		}

		// Token: 0x04000698 RID: 1688
		private uint _dataCode = 0U;
	}
}
