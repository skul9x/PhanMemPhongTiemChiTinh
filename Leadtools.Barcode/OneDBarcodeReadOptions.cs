using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000218 RID: 536
	[Serializable]
	public class OneDBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000079B0 File Offset: 0x00006DB0
		public override string FriendlyName
		{
			get
			{
				return "Standard 1D";
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x000079C4 File Offset: 0x00006DC4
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

		// Token: 0x06000463 RID: 1123 RVA: 0x00011B64 File Offset: 0x00010F64
		public override object Clone()
		{
			OneDBarcodeReadOptions oneDBarcodeReadOptions = new OneDBarcodeReadOptions();
			this.CopyTo(oneDBarcodeReadOptions);
			return oneDBarcodeReadOptions;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00011B80 File Offset: 0x00010F80
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			OneDBarcodeReadOptions oneDBarcodeReadOptions = options as OneDBarcodeReadOptions;
			if (oneDBarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			oneDBarcodeReadOptions._searchDirection = this._searchDirection;
			oneDBarcodeReadOptions._enableFastMode = this._enableFastMode;
			oneDBarcodeReadOptions._granularity = this._granularity;
			oneDBarcodeReadOptions._minimumStringLength = this._minimumStringLength;
			oneDBarcodeReadOptions._maximumStringLength = this._maximumStringLength;
			oneDBarcodeReadOptions._whiteLinesNumber = this._whiteLinesNumber;
			oneDBarcodeReadOptions._returnCheckDigit = this._returnCheckDigit;
			oneDBarcodeReadOptions._enableErrorCheck = this._enableErrorCheck;
			oneDBarcodeReadOptions._avoidCorruptedBlocks = this._avoidCorruptedBlocks;
			oneDBarcodeReadOptions._allowPartialRead = this._allowPartialRead;
			oneDBarcodeReadOptions._code11CheckDigitType = this._code11CheckDigitType;
			oneDBarcodeReadOptions._msiModuloType = this._msiModuloType;
			oneDBarcodeReadOptions._resizeSmall1D = this._resizeSmall1D;
			oneDBarcodeReadOptions._code39Extended = this._code39Extended;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00011C60 File Offset: 0x00011060
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeSearchDirection searchDirection = this._searchDirection;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "SearchDirection", StringHelper.FromEnum(searchDirection)));
			bool enableFastMode = this._enableFastMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableFastMode", StringHelper.FromBoolean(enableFastMode)));
			int granularity = this._granularity;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "Granularity", StringHelper.FromInt32(granularity)));
			int minimumStringLength = this._minimumStringLength;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "MinimumStringLength", StringHelper.FromInt32(minimumStringLength)));
			int maximumStringLength = this._maximumStringLength;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "MaximumStringLength", StringHelper.FromInt32(maximumStringLength)));
			int whiteLinesNumber = this._whiteLinesNumber;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "WhiteLinesNumber", StringHelper.FromInt32(whiteLinesNumber)));
			BarcodeReturnCheckDigit returnCheckDigit = this._returnCheckDigit;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReturnCheckDigit", StringHelper.FromEnum(returnCheckDigit)));
			bool enableErrorCheck = this._enableErrorCheck;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableErrorCheck", StringHelper.FromBoolean(enableErrorCheck)));
			bool avoidCorruptedBlocks = this._avoidCorruptedBlocks;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "AvoidCorruptedBlocks", StringHelper.FromBoolean(avoidCorruptedBlocks)));
			bool allowPartialRead = this._allowPartialRead;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "AllowPartialRead", StringHelper.FromBoolean(allowPartialRead)));
			Code11BarcodeCheckDigitType code11CheckDigitType = this._code11CheckDigitType;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "Code11CheckDigitType", StringHelper.FromEnum(code11CheckDigitType)));
			MSIBarcodeModuloType msiModuloType = this._msiModuloType;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "MSIModuloType", StringHelper.FromEnum(msiModuloType)));
			bool resizeSmall1D = this._resizeSmall1D;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ResizeSmall1D", StringHelper.FromBoolean(resizeSmall1D)));
			bool code39Extended = this._code39Extended;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "Code39Extended", StringHelper.FromBoolean(code39Extended)));
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00011E94 File Offset: 0x00011294
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SearchDirection")
				{
					BarcodeSearchDirection searchDirection = StringHelper.ToEnum<BarcodeSearchDirection>(keyValuePair.Value);
					this._searchDirection = searchDirection;
				}
				else if (keyValuePair.Key == "EnableFastMode")
				{
					bool enableFastMode = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableFastMode = enableFastMode;
				}
				else if (keyValuePair.Key == "Granularity")
				{
					this.Granularity = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "MinimumStringLength")
				{
					this.MinimumStringLength = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "MaximumStringLength")
				{
					this.MaximumStringLength = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "WhiteLinesNumber")
				{
					this.WhiteLinesNumber = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "ReturnCheckDigit")
				{
					BarcodeReturnCheckDigit returnCheckDigit = StringHelper.ToEnum<BarcodeReturnCheckDigit>(keyValuePair.Value);
					this._returnCheckDigit = returnCheckDigit;
				}
				else if (keyValuePair.Key == "EnableErrorCheck")
				{
					bool enableErrorCheck = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableErrorCheck = enableErrorCheck;
				}
				else if (keyValuePair.Key == "AvoidCorruptedBlocks")
				{
					bool avoidCorruptedBlocks = StringHelper.ToBoolean(keyValuePair.Value);
					this._avoidCorruptedBlocks = avoidCorruptedBlocks;
				}
				else if (keyValuePair.Key == "AllowPartialRead")
				{
					bool allowPartialRead = StringHelper.ToBoolean(keyValuePair.Value);
					this._allowPartialRead = allowPartialRead;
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
				else if (keyValuePair.Key == "ResizeSmall1D")
				{
					bool resizeSmall1D = StringHelper.ToBoolean(keyValuePair.Value);
					this._resizeSmall1D = resizeSmall1D;
				}
				else if (keyValuePair.Key == "Code39Extended")
				{
					bool code39Extended = StringHelper.ToBoolean(keyValuePair.Value);
					this._code39Extended = code39Extended;
				}
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00007A38 File Offset: 0x00006E38
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00007A4C File Offset: 0x00006E4C
		[Description("Direction to search for barcodes")]
		[DefaultValue(BarcodeSearchDirection.Horizontal)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Search direction")]
		[Category("\t\t\t\t\tDirection")]
		public BarcodeSearchDirection SearchDirection
		{
			get
			{
				return this._searchDirection;
			}
			set
			{
				this._searchDirection = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00007A60 File Offset: 0x00006E60
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00007A74 File Offset: 0x00006E74
		[DisplayName("Enable fast mode")]
		[Category("\t\t\tOptions")]
		[DefaultValue(true)]
		[Description("Fast barcode reading (recommended). It is suitable for most barcode qualities either good or poor")]
		public bool EnableFastMode
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._enableFastMode;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._enableFastMode = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00007A88 File Offset: 0x00006E88
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00007A9C File Offset: 0x00006E9C
		[Category("\t\t\tOptions")]
		[DefaultValue(9)]
		[Description("Number of scanned lines per column to skip when reading a barcode. A value of 9 means that each tenth line will be scanned when looking for a barcode. Scanning every line will slow the search process while skipping too many lines may skip over the barcode. Must be a value greater than or equal to 1")]
		[DisplayName("Granularity")]
		public int Granularity
		{
			get
			{
				return this._granularity;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1");
				}
				this._granularity = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00007ACC File Offset: 0x00006ECC
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00007AE0 File Offset: 0x00006EE0
		[Description("The minimum length of a barcode string when searching for a non fixed length barcode. A value of 0 means no limit. Minimum value is 0 and maximum is 63")]
		[DefaultValue(3)]
		[Category("\t\t\tOptions")]
		[DisplayName("Minimum string length")]
		public int MinimumStringLength
		{
			get
			{
				return this._minimumStringLength;
			}
			set
			{
				if (value <= 63)
				{
					this._minimumStringLength = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 63");
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00007B14 File Offset: 0x00006F14
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00007B28 File Offset: 0x00006F28
		[Description("The maximum length of a barcode string when searching for a non fixed lengthbar code. A value of 0 means no limit. Minimum value is 0 and maximum is 63")]
		[DefaultValue(0)]
		[Category("\t\t\tOptions")]
		[DisplayName("Maximum string length")]
		public int MaximumStringLength
		{
			get
			{
				return this._maximumStringLength;
			}
			set
			{
				if (value <= 63)
				{
					this._maximumStringLength = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 63");
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00007B5C File Offset: 0x00006F5C
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00007B70 File Offset: 0x00006F70
		[Category("\t\t\tOptions")]
		[DefaultValue(3)]
		[DisplayName("White line number")]
		[Description("The number of lines of white space above and below the barcode symbol. Minimum value is 0")]
		public int WhiteLinesNumber
		{
			get
			{
				return this._whiteLinesNumber;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0");
				}
				this._whiteLinesNumber = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00007BA0 File Offset: 0x00006FA0
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x00007BB4 File Offset: 0x00006FB4
		[Category("\t\tError Checking and Correction")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(BarcodeReturnCheckDigit.Default)]
		[DisplayName("Return Check Digit")]
		[Description("Controls if the error check digit is returned as part of the data string when reading a barcode.")]
		public BarcodeReturnCheckDigit ReturnCheckDigit
		{
			get
			{
				return this._returnCheckDigit;
			}
			set
			{
				this._returnCheckDigit = value;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00007BC8 File Offset: 0x00006FC8
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x00007BDC File Offset: 0x00006FDC
		[Description("Enables or disables the use of an error check digit while reading a barcode")]
		[Category("\t\tError Checking and Correction")]
		[DisplayName("Use check digit error")]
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

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x00007BF0 File Offset: 0x00006FF0
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x00007C04 File Offset: 0x00007004
		[DisplayName("Avoid corrupted blocks")]
		[Category("\t\tError Checking and Correction")]
		[DefaultValue(false)]
		[Description("Use logic to move around a corrupted area inside a barcode. The engine will attempt to move to a readable area within the barcode to avoid an area that can not be read. This has the potential to noticably reduce the speed of the engine and therefore it is not recommended for normal use")]
		public bool AvoidCorruptedBlocks
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._avoidCorruptedBlocks;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._avoidCorruptedBlocks = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00007C18 File Offset: 0x00007018
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00007C2C File Offset: 0x0000702C
		[DisplayName("Allow partial read")]
		[DefaultValue(false)]
		[Description("Allow returning partially read barcodes")]
		[Category("\t\tError Checking and Correction")]
		public bool AllowPartialRead
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._allowPartialRead;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._allowPartialRead = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00007C40 File Offset: 0x00007040
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00007C54 File Offset: 0x00007054
		[DisplayName("Code 11 check digit type")]
		[Category("\tCode 11 Options")]
		[DefaultValue(Code11BarcodeCheckDigitType.CDigit)]
		[Description("Code 11 check digit type. Only used when reading Code 11 barcodes")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00007C68 File Offset: 0x00007068
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00007C7C File Offset: 0x0000707C
		[Category("\tMSI Options")]
		[DefaultValue(MSIBarcodeModuloType.Modulo10)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Description("MSI check digit type. Only used when reading MSI (Modified Plessey) barcodes")]
		[DisplayName("MSI check digit type")]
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00007C90 File Offset: 0x00007090
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00007CA4 File Offset: 0x000070A4
		[Description("read Code 3 of 9 symbols that contain characters from the extended characters set")]
		[DisplayName("Code 3 of 9 extended")]
		[DefaultValue(false)]
		[Category("\tCode 3 of 9 Options")]
		public bool Code39Extended
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._code39Extended;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._code39Extended = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00007CB8 File Offset: 0x000070B8
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00007CCC File Offset: 0x000070CC
		[Description("Enhance the bars for the small module width symbols")]
		[DisplayName("Resize Small 1D")]
		[Category("\t\t\tOptions")]
		[DefaultValue(false)]
		public bool ResizeSmall1D
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._resizeSmall1D;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._resizeSmall1D = value;
			}
		}

		// Token: 0x04000655 RID: 1621
		private BarcodeSearchDirection _searchDirection = BarcodeSearchDirection.Horizontal;

		// Token: 0x04000656 RID: 1622
		private bool _enableFastMode = true;

		// Token: 0x04000657 RID: 1623
		private int _granularity = 9;

		// Token: 0x04000658 RID: 1624
		private int _minimumStringLength = 3;

		// Token: 0x04000659 RID: 1625
		private int _maximumStringLength = 0;

		// Token: 0x0400065A RID: 1626
		private int _whiteLinesNumber = 3;

		// Token: 0x0400065B RID: 1627
		private BarcodeReturnCheckDigit _returnCheckDigit = BarcodeReturnCheckDigit.Default;

		// Token: 0x0400065C RID: 1628
		private bool _enableErrorCheck = false;

		// Token: 0x0400065D RID: 1629
		private bool _avoidCorruptedBlocks = false;

		// Token: 0x0400065E RID: 1630
		private bool _allowPartialRead = false;

		// Token: 0x0400065F RID: 1631
		private Code11BarcodeCheckDigitType _code11CheckDigitType = Code11BarcodeCheckDigitType.CDigit;

		// Token: 0x04000660 RID: 1632
		private MSIBarcodeModuloType _msiModuloType = MSIBarcodeModuloType.Modulo10;

		// Token: 0x04000661 RID: 1633
		private bool _code39Extended = false;

		// Token: 0x04000662 RID: 1634
		private bool _resizeSmall1D = false;
	}
}
