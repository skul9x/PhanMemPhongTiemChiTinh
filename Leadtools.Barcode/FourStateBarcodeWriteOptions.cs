using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000213 RID: 531
	[Serializable]
	public class FourStateBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x000072F8 File Offset: 0x000066F8
		public override string FriendlyName
		{
			get
			{
				return "4-State";
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000730C File Offset: 0x0000670C
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.AustralianPost4State,
				BarcodeSymbology.RoyalMail4State,
				BarcodeSymbology.USPS4State
			};
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00010990 File Offset: 0x0000FD90
		public override object Clone()
		{
			FourStateBarcodeWriteOptions fourStateBarcodeWriteOptions = new FourStateBarcodeWriteOptions();
			this.CopyTo(fourStateBarcodeWriteOptions);
			return fourStateBarcodeWriteOptions;
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000109AC File Offset: 0x0000FDAC
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			FourStateBarcodeWriteOptions fourStateBarcodeWriteOptions = options as FourStateBarcodeWriteOptions;
			if (fourStateBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			fourStateBarcodeWriteOptions._textPosition = this._textPosition;
			fourStateBarcodeWriteOptions._xModule = this._xModule;
			fourStateBarcodeWriteOptions._australianPostCIFEncoding = this._australianPostCIFEncoding;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00010A08 File Offset: 0x0000FE08
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeOutputTextPosition textPosition = this._textPosition;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "TextPosition", StringHelper.FromEnum(textPosition)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			AustralianPost4StateBarcodeCIFEncoding australianPostCIFEncoding = this._australianPostCIFEncoding;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "AustralianPostCIFEncoding", StringHelper.FromEnum(australianPostCIFEncoding)));
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00010A90 File Offset: 0x0000FE90
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "TextPosition")
				{
					BarcodeOutputTextPosition textPosition = StringHelper.ToEnum<BarcodeOutputTextPosition>(keyValuePair.Value);
					this._textPosition = textPosition;
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "AustralianPostCIFEncoding")
				{
					AustralianPost4StateBarcodeCIFEncoding australianPostCIFEncoding = StringHelper.ToEnum<AustralianPost4StateBarcodeCIFEncoding>(keyValuePair.Value);
					this._australianPostCIFEncoding = australianPostCIFEncoding;
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00007330 File Offset: 0x00006730
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00007344 File Offset: 0x00006744
		[Category("\t\t\tText Options")]
		[DisplayName("Text position")]
		[Description("None: No text output. Default: Use the default mode of the symbology. Usually below the barcode. Top: Force the text to be on top of the barcode. Not supported by all symbologies")]
		[DefaultValue(BarcodeOutputTextPosition.Default)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		public BarcodeOutputTextPosition TextPosition
		{
			get
			{
				return this._textPosition;
			}
			set
			{
				this._textPosition = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00007358 File Offset: 0x00006758
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x0000736C File Offset: 0x0000676C
		[DisplayName("XModule")]
		[DefaultValue(30)]
		[Description("Size of the smallest bar when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[Category("\t\t\tSize")]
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

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000073A0 File Offset: 0x000067A0
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x000073B4 File Offset: 0x000067B4
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Australian Post CIF Encoding")]
		[DefaultValue(AustralianPost4StateBarcodeCIFEncoding.CTable)]
		[Description("Australian Post Customer Information Field (CIF) Encoding/Decoding table")]
		[Category("\tAustralian Post 4-State Options")]
		public AustralianPost4StateBarcodeCIFEncoding AustralianPostCIFEncoding
		{
			get
			{
				return this._australianPostCIFEncoding;
			}
			set
			{
				this._australianPostCIFEncoding = value;
			}
		}

		// Token: 0x04000635 RID: 1589
		private BarcodeOutputTextPosition _textPosition = BarcodeOutputTextPosition.Default;

		// Token: 0x04000636 RID: 1590
		private int _xModule = 30;

		// Token: 0x04000637 RID: 1591
		private AustralianPost4StateBarcodeCIFEncoding _australianPostCIFEncoding = AustralianPost4StateBarcodeCIFEncoding.CTable;
	}
}
