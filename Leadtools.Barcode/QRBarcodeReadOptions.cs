using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000220 RID: 544
	[Serializable]
	public class QRBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00008720 File Offset: 0x00007B20
		public override string FriendlyName
		{
			get
			{
				return "QR";
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00008734 File Offset: 0x00007B34
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.QR
			};
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00013A80 File Offset: 0x00012E80
		public override object Clone()
		{
			QRBarcodeReadOptions qrbarcodeReadOptions = new QRBarcodeReadOptions();
			this.CopyTo(qrbarcodeReadOptions);
			return qrbarcodeReadOptions;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00013A9C File Offset: 0x00012E9C
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			QRBarcodeReadOptions qrbarcodeReadOptions = options as QRBarcodeReadOptions;
			if (qrbarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			qrbarcodeReadOptions._enableDoublePass = this._enableDoublePass;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00008750 File Offset: 0x00007B50
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x00008764 File Offset: 0x00007B64
		[Description("If no barcodes of this symbology is found, auto pre-process the image and then re-scan")]
		[DefaultValue(false)]
		[DisplayName("Enable double pass")]
		[Category("\t\t\tOptions")]
		public bool EnableDoublePass
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._enableDoublePass;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._enableDoublePass = value;
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00013AE0 File Offset: 0x00012EE0
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			bool enableDoublePass = this._enableDoublePass;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableDoublePass", StringHelper.FromBoolean(enableDoublePass)));
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00013B14 File Offset: 0x00012F14
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "EnableDoublePass")
				{
					bool enableDoublePass = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableDoublePass = enableDoublePass;
				}
			}
		}

		// Token: 0x04000690 RID: 1680
		private bool _enableDoublePass = false;
	}
}
