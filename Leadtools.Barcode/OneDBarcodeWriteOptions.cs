using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000219 RID: 537
	[Serializable]
	public class OneDBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00007CE0 File Offset: 0x000070E0
		public override string FriendlyName
		{
			get
			{
				return "Standard 1D";
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00007CF4 File Offset: 0x000070F4
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.EAN13,
				BarcodeSymbology.EAN8,
				BarcodeSymbology.UPCA,
				BarcodeSymbology.UPCE,
				BarcodeSymbology.Code3Of9,
				BarcodeSymbology.Code128,
				BarcodeSymbology.CodeInterleaved2Of5,
				BarcodeSymbology.Codabar,
				BarcodeSymbology.UCCEAN128,
				BarcodeSymbology.Code93,
				BarcodeSymbology.EANEXT5,
				BarcodeSymbology.EANEXT2,
				BarcodeSymbology.MSI,
				BarcodeSymbology.Code11,
				BarcodeSymbology.CodeStandard2Of5,
				BarcodeSymbology.GS1Databar,
				BarcodeSymbology.GS1DatabarLimited,
				BarcodeSymbology.GS1DatabarExpanded
			};
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000121A4 File Offset: 0x000115A4
		public override object Clone()
		{
			OneDBarcodeWriteOptions oneDBarcodeWriteOptions = new OneDBarcodeWriteOptions();
			this.CopyTo(oneDBarcodeWriteOptions);
			return oneDBarcodeWriteOptions;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000121C0 File Offset: 0x000115C0
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			OneDBarcodeWriteOptions oneDBarcodeWriteOptions = options as OneDBarcodeWriteOptions;
			if (oneDBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			oneDBarcodeWriteOptions._textPosition = this._textPosition;
			oneDBarcodeWriteOptions._useXModule = this._useXModule;
			oneDBarcodeWriteOptions._xModule = this._xModule;
			oneDBarcodeWriteOptions._enableErrorCheck = this._enableErrorCheck;
			oneDBarcodeWriteOptions._setGS1DatabarLinkageBit = this._setGS1DatabarLinkageBit;
			oneDBarcodeWriteOptions._writeTruncatedGS1Databar = this._writeTruncatedGS1Databar;
			oneDBarcodeWriteOptions._code128TableEncoding = this._code128TableEncoding;
			oneDBarcodeWriteOptions._code11CheckDigitType = this._code11CheckDigitType;
			oneDBarcodeWriteOptions._msiModuloType = this._msiModuloType;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00012264 File Offset: 0x00011664
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeOutputTextPosition textPosition = this._textPosition;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "TextPosition", StringHelper.FromEnum(textPosition)));
			bool useXModule = this._useXModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "UseXModule", StringHelper.FromBoolean(useXModule)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			bool enableErrorCheck = this._enableErrorCheck;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "EnableErrorCheck", StringHelper.FromBoolean(enableErrorCheck)));
			bool setGS1DatabarLinkageBit = this._setGS1DatabarLinkageBit;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SetGS1DatabarLinkageBit", StringHelper.FromBoolean(setGS1DatabarLinkageBit)));
			bool writeTruncatedGS1Databar = this._writeTruncatedGS1Databar;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "WriteTruncatedGS1Databar", StringHelper.FromBoolean(writeTruncatedGS1Databar)));
			Code128BarcodeTableEncoding code128TableEncoding = this._code128TableEncoding;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "Code128TableEncoding", StringHelper.FromEnum(code128TableEncoding)));
			Code11BarcodeCheckDigitType code11CheckDigitType = this._code11CheckDigitType;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "Code11CheckDigitType", StringHelper.FromEnum(code11CheckDigitType)));
			MSIBarcodeModuloType msiModuloType = this._msiModuloType;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "MSIModuloType", StringHelper.FromEnum(msiModuloType)));
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000123D8 File Offset: 0x000117D8
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "TextPosition")
				{
					BarcodeOutputTextPosition textPosition = StringHelper.ToEnum<BarcodeOutputTextPosition>(keyValuePair.Value);
					this._textPosition = textPosition;
				}
				else if (keyValuePair.Key == "UseXModule")
				{
					bool useXModule = StringHelper.ToBoolean(keyValuePair.Value);
					this._useXModule = useXModule;
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "EnableErrorCheck")
				{
					bool enableErrorCheck = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableErrorCheck = enableErrorCheck;
				}
				else if (keyValuePair.Key == "SetGS1DatabarLinkageBit")
				{
					bool setGS1DatabarLinkageBit = StringHelper.ToBoolean(keyValuePair.Value);
					this._setGS1DatabarLinkageBit = setGS1DatabarLinkageBit;
				}
				else if (keyValuePair.Key == "WriteTruncatedGS1Databar")
				{
					bool writeTruncatedGS1Databar = StringHelper.ToBoolean(keyValuePair.Value);
					this._writeTruncatedGS1Databar = writeTruncatedGS1Databar;
				}
				else if (keyValuePair.Key == "Code128TableEncoding")
				{
					Code128BarcodeTableEncoding code128TableEncoding = StringHelper.ToEnum<Code128BarcodeTableEncoding>(keyValuePair.Value);
					this._code128TableEncoding = code128TableEncoding;
				}
				else if (keyValuePair.Key == "Code11CheckDigitType")
				{
					Code11BarcodeCheckDigitType code11CheckDigitType = StringHelper.ToEnum<Code11BarcodeCheckDigitType>(keyValuePair.Value);
					this._code11CheckDigitType = code11CheckDigitType;
				}
				else if (keyValuePair.Key == "MSIModuloType")
				{
					MSIBarcodeModuloType msiModuloType = StringHelper.ToEnum<MSIBarcodeModuloType>(keyValuePair.Value);
					this._msiModuloType = msiModuloType;
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00007D68 File Offset: 0x00007168
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x00007D7C File Offset: 0x0000717C
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Text position")]
		[Description("Default: Use the default mode of the symbology. Usually below the barcode. Top: Force the text to be on top of the barcode. Not supported by all symbologies")]
		[Category("\t\t\t\tText Options")]
		[DefaultValue(BarcodeOutputTextPosition.Default)]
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

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00007D90 File Offset: 0x00007190
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x00007DA4 File Offset: 0x000071A4
		[Description("If true, use XModule. Otherwise, the size of the barcode will be calculated to fit the bounds.")]
		[DefaultValue(false)]
		[Category("\t\t\tSize")]
		[DisplayName("Use XModule")]
		public bool UseXModule
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._useXModule;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._useXModule = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00007DB8 File Offset: 0x000071B8
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00007DCC File Offset: 0x000071CC
		[Category("\t\t\tSize")]
		[DefaultValue(30)]
		[DisplayName("XModule")]
		[Description("Size of the smallest bar when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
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

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00007E00 File Offset: 0x00007200
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00007E14 File Offset: 0x00007214
		[DisplayName("Use check digit error")]
		[Category("\t\tError Checking and Correction")]
		[Description("Enables or disables the use of an error check digit when writing the barcode")]
		[DefaultValue(false)]
		public bool EnableErrorCheck
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._enableErrorCheck;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._enableErrorCheck = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00007E28 File Offset: 0x00007228
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00007E3C File Offset: 0x0000723C
		[Description("Set the linkage bit for GS1 Databar, Limited and Expanded")]
		[DefaultValue(false)]
		[Category("\tGS1 Databar Options")]
		[DisplayName("Set linkage bit")]
		public bool SetGS1DatabarLinkageBit
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._setGS1DatabarLinkageBit;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._setGS1DatabarLinkageBit = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00007E50 File Offset: 0x00007250
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00007E64 File Offset: 0x00007264
		[Category("\tGS1 Databar Options")]
		[DisplayName("Truncated")]
		[DefaultValue(false)]
		[Description("If true, write GS1 Databar Turncated. Otherwise, write GS1 Databar Standard")]
		public bool WriteTruncatedGS1Databar
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._writeTruncatedGS1Databar;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._writeTruncatedGS1Databar = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00007E78 File Offset: 0x00007278
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00007E8C File Offset: 0x0000728C
		[DisplayName("Table Encoding")]
		[DefaultValue(Code128BarcodeTableEncoding.Auto)]
		[Description("Code 128 encoding table to be used in barcode writing")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Category("\tCode 128 Databar Options")]
		public Code128BarcodeTableEncoding Code128TableEncoding
		{
			get
			{
				return this._code128TableEncoding;
			}
			set
			{
				this._code128TableEncoding = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00007EA0 File Offset: 0x000072A0
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00007EB4 File Offset: 0x000072B4
		[Description("Code 11 check digit type. Only used when writing Code 11 barcodes")]
		[Category("\tCode 11 Options")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Code 11 check digit type")]
		[DefaultValue(Code11BarcodeCheckDigitType.CDigit)]
		public Code11BarcodeCheckDigitType Code11CheckDigitType
		{
			get
			{
				return this._code11CheckDigitType;
			}
			set
			{
				this._code11CheckDigitType = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00007EC8 File Offset: 0x000072C8
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00007EDC File Offset: 0x000072DC
		[Description("MSI check digit type. Only used when writing MSI (Modified Plessey) barcodes")]
		[DisplayName("MSI check digit type")]
		[Category("\tMSI Options")]
		[DefaultValue(MSIBarcodeModuloType.Modulo10)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		public MSIBarcodeModuloType MSIModuloType
		{
			get
			{
				return this._msiModuloType;
			}
			set
			{
				this._msiModuloType = value;
			}
		}

		// Token: 0x04000663 RID: 1635
		private BarcodeOutputTextPosition _textPosition = BarcodeOutputTextPosition.Default;

		// Token: 0x04000664 RID: 1636
		private bool _useXModule = false;

		// Token: 0x04000665 RID: 1637
		private int _xModule = 30;

		// Token: 0x04000666 RID: 1638
		private bool _enableErrorCheck = false;

		// Token: 0x04000667 RID: 1639
		private bool _setGS1DatabarLinkageBit = false;

		// Token: 0x04000668 RID: 1640
		private bool _writeTruncatedGS1Databar = false;

		// Token: 0x04000669 RID: 1641
		private Code128BarcodeTableEncoding _code128TableEncoding = Code128BarcodeTableEncoding.Auto;

		// Token: 0x0400066A RID: 1642
		private Code11BarcodeCheckDigitType _code11CheckDigitType = Code11BarcodeCheckDigitType.CDigit;

		// Token: 0x0400066B RID: 1643
		private MSIBarcodeModuloType _msiModuloType = MSIBarcodeModuloType.Modulo10;
	}
}
