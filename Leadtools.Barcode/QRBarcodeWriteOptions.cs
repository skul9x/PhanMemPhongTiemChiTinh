using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000221 RID: 545
	[Serializable]
	public class QRBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00008778 File Offset: 0x00007B78
		public override string FriendlyName
		{
			get
			{
				return "QR";
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000878C File Offset: 0x00007B8C
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.QR
			};
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00013BC8 File Offset: 0x00012FC8
		public override object Clone()
		{
			QRBarcodeWriteOptions qrbarcodeWriteOptions = new QRBarcodeWriteOptions();
			this.CopyTo(qrbarcodeWriteOptions);
			return qrbarcodeWriteOptions;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00013BE4 File Offset: 0x00012FE4
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			QRBarcodeWriteOptions qrbarcodeWriteOptions = options as QRBarcodeWriteOptions;
			if (qrbarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			qrbarcodeWriteOptions._horizontalAlignment = this._horizontalAlignment;
			qrbarcodeWriteOptions._verticalAlignment = this._verticalAlignment;
			qrbarcodeWriteOptions._groupNumber = this._groupNumber;
			qrbarcodeWriteOptions._groupTotal = this._groupTotal;
			qrbarcodeWriteOptions._xModule = this._xModule;
			qrbarcodeWriteOptions._eccLevel = this._eccLevel;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00013C64 File Offset: 0x00013064
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeAlignment horizontalAlignment = this._horizontalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "HorizontalAlignment", StringHelper.FromEnum(horizontalAlignment)));
			BarcodeAlignment verticalAlignment = this._verticalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "VerticalAlignment", StringHelper.FromEnum(verticalAlignment)));
			int groupNumber = this._groupNumber;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "GroupNumber", StringHelper.FromInt32(groupNumber)));
			int groupTotal = this._groupTotal;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "GroupTotal", StringHelper.FromInt32(groupTotal)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			QRBarcodeECCLevel eccLevel = this._eccLevel;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "ECCLevel", StringHelper.FromEnum(eccLevel)));
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00013D60 File Offset: 0x00013160
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "HorizontalAlignment")
				{
					BarcodeAlignment horizontalAlignment = StringHelper.ToEnum<BarcodeAlignment>(keyValuePair.Value);
					this._horizontalAlignment = horizontalAlignment;
				}
				else if (keyValuePair.Key == "VerticalAlignment")
				{
					BarcodeAlignment verticalAlignment = StringHelper.ToEnum<BarcodeAlignment>(keyValuePair.Value);
					this._verticalAlignment = verticalAlignment;
				}
				else if (keyValuePair.Key == "GroupNumber")
				{
					this.GroupNumber = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "GroupTotal")
				{
					this.GroupTotal = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "ECCLevel")
				{
					QRBarcodeECCLevel eccLevel = StringHelper.ToEnum<QRBarcodeECCLevel>(keyValuePair.Value);
					this._eccLevel = eccLevel;
				}
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x000087A8 File Offset: 0x00007BA8
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x000087BC File Offset: 0x00007BBC
		[Description("Horizontal alignment for the barcode inside the bounds. Near (Left), Center or Far (Right)")]
		[DefaultValue(BarcodeAlignment.Near)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Horizontal alignment")]
		[Category("\t\t\tAlignment")]
		public BarcodeAlignment HorizontalAlignment
		{
			get
			{
				return this._horizontalAlignment;
			}
			set
			{
				this._horizontalAlignment = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x000087D0 File Offset: 0x00007BD0
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x000087E4 File Offset: 0x00007BE4
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(BarcodeAlignment.Near)]
		[Category("\t\t\tAlignment")]
		[Description("Vertical alignment for the barcode inside the bounds. Near (Top), Center or Far (Bottom)")]
		[DisplayName("Vertical alignment")]
		public BarcodeAlignment VerticalAlignment
		{
			get
			{
				return this._verticalAlignment;
			}
			set
			{
				this._verticalAlignment = value;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x000087F8 File Offset: 0x00007BF8
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x0000880C File Offset: 0x00007C0C
		[DisplayName("Group number")]
		[DefaultValue(0)]
		[Category("\t\tOptions")]
		[Description("Group number for QR symbols. Must be value greater than or equal to 0 and less than or equal to 16")]
		public int GroupNumber
		{
			get
			{
				return this._groupNumber;
			}
			set
			{
				if (value <= 16)
				{
					this._groupNumber = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 16");
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x00008840 File Offset: 0x00007C40
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x00008854 File Offset: 0x00007C54
		[DefaultValue(0)]
		[DisplayName("Group total")]
		[Category("\t\tOptions")]
		[Description("Group total for QR symbols. Must be value greater than or equal to 0 and less than or equal to 16")]
		public int GroupTotal
		{
			get
			{
				return this._groupTotal;
			}
			set
			{
				if (value <= 16)
				{
					this._groupTotal = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 16");
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00008888 File Offset: 0x00007C88
		// (set) Token: 0x06000527 RID: 1319 RVA: 0x0000889C File Offset: 0x00007C9C
		[Description("Size of the smallest module when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[DisplayName("XModule")]
		[DefaultValue(30)]
		[Category("\tSize")]
		public int XModule
		{
			get
			{
				return this._xModule;
			}
			set
			{
				if (value <= 100)
				{
					this._xModule = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 100");
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x000088D0 File Offset: 0x00007CD0
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x000088E4 File Offset: 0x00007CE4
		[Description("ECC level of QR Code symbol to write")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Category("Error Checking and Correction")]
		[DisplayName("ECC level")]
		[DefaultValue(QRBarcodeECCLevel.LevelL)]
		public QRBarcodeECCLevel ECCLevel
		{
			get
			{
				return this._eccLevel;
			}
			set
			{
				this._eccLevel = value;
			}
		}

		// Token: 0x04000691 RID: 1681
		private BarcodeAlignment _horizontalAlignment = BarcodeAlignment.Near;

		// Token: 0x04000692 RID: 1682
		private BarcodeAlignment _verticalAlignment = BarcodeAlignment.Near;

		// Token: 0x04000693 RID: 1683
		private int _groupNumber = 0;

		// Token: 0x04000694 RID: 1684
		private int _groupTotal = 0;

		// Token: 0x04000695 RID: 1685
		private int _xModule = 30;

		// Token: 0x04000696 RID: 1686
		private QRBarcodeECCLevel _eccLevel = QRBarcodeECCLevel.LevelL;
	}
}
