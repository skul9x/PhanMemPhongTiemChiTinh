using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000216 RID: 534
	[Serializable]
	public class MicroPDF417BarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x000075F4 File Offset: 0x000069F4
		public override string FriendlyName
		{
			get
			{
				return "MicroPDF417";
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00007608 File Offset: 0x00006A08
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.MicroPDF417
			};
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x000111C0 File Offset: 0x000105C0
		public override object Clone()
		{
			MicroPDF417BarcodeReadOptions microPDF417BarcodeReadOptions = new MicroPDF417BarcodeReadOptions();
			this.CopyTo(microPDF417BarcodeReadOptions);
			return microPDF417BarcodeReadOptions;
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x000111DC File Offset: 0x000105DC
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			MicroPDF417BarcodeReadOptions microPDF417BarcodeReadOptions = options as MicroPDF417BarcodeReadOptions;
			if (microPDF417BarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			microPDF417BarcodeReadOptions._searchDirection = this._searchDirection;
			microPDF417BarcodeReadOptions._enableDoublePass = this._enableDoublePass;
			microPDF417BarcodeReadOptions._readMode = this._readMode;
			microPDF417BarcodeReadOptions._readOptionalMacroFileNameField = this._readOptionalMacroFileNameField;
			microPDF417BarcodeReadOptions._readOptionalMacroSegmentCountField = this._readOptionalMacroSegmentCountField;
			microPDF417BarcodeReadOptions._readOptionalMacroTimestampField = this._readOptionalMacroTimestampField;
			microPDF417BarcodeReadOptions._readOptionalMacroSenderField = this._readOptionalMacroSenderField;
			microPDF417BarcodeReadOptions._readOptionalMacroAddresseeField = this._readOptionalMacroAddresseeField;
			microPDF417BarcodeReadOptions._readOptionalMacroFileSizeField = this._readOptionalMacroFileSizeField;
			microPDF417BarcodeReadOptions._readOptionalMacroChecksumField = this._readOptionalMacroChecksumField;
			microPDF417BarcodeReadOptions._readOptionalMacro79AndAZField = this._readOptionalMacro79AndAZField;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00011298 File Offset: 0x00010698
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeSearchDirection searchDirection = this._searchDirection;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "SearchDirection", StringHelper.FromEnum(searchDirection)));
			bool enableDoublePass = this._enableDoublePass;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableDoublePass", StringHelper.FromBoolean(enableDoublePass)));
			MicroPDF417BarcodeReadMode readMode = this._readMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadMode", StringHelper.FromEnum(readMode)));
			bool readOptionalMacroFileNameField = this._readOptionalMacroFileNameField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacroFileNameField", StringHelper.FromBoolean(readOptionalMacroFileNameField)));
			bool readOptionalMacroSegmentCountField = this._readOptionalMacroSegmentCountField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacroSegmentCountField", StringHelper.FromBoolean(readOptionalMacroSegmentCountField)));
			bool readOptionalMacroTimestampField = this._readOptionalMacroTimestampField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacroTimestampField", StringHelper.FromBoolean(readOptionalMacroTimestampField)));
			bool readOptionalMacroSenderField = this._readOptionalMacroSenderField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacroSenderField", StringHelper.FromBoolean(readOptionalMacroSenderField)));
			bool readOptionalMacroAddresseeField = this._readOptionalMacroAddresseeField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacroAddresseeField", StringHelper.FromBoolean(readOptionalMacroAddresseeField)));
			bool readOptionalMacroFileSizeField = this._readOptionalMacroFileSizeField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacroFileSizeField", StringHelper.FromBoolean(readOptionalMacroFileSizeField)));
			bool readOptionalMacroChecksumField = this._readOptionalMacroChecksumField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacroChecksumField", StringHelper.FromBoolean(readOptionalMacroChecksumField)));
			bool readOptionalMacro79AndAZField = this._readOptionalMacro79AndAZField;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadOptionalMacro79AndAZField", StringHelper.FromBoolean(readOptionalMacro79AndAZField)));
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001144C File Offset: 0x0001084C
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SearchDirection")
				{
					BarcodeSearchDirection searchDirection = StringHelper.ToEnum<BarcodeSearchDirection>(keyValuePair.Value);
					this._searchDirection = searchDirection;
				}
				else if (keyValuePair.Key == "EnableDoublePass")
				{
					bool enableDoublePass = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableDoublePass = enableDoublePass;
				}
				else if (keyValuePair.Key == "ReadMode")
				{
					MicroPDF417BarcodeReadMode readMode = StringHelper.ToEnum<MicroPDF417BarcodeReadMode>(keyValuePair.Value);
					this._readMode = readMode;
				}
				else if (keyValuePair.Key == "ReadOptionalMacroFileNameField")
				{
					bool readOptionalMacroFileNameField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacroFileNameField = readOptionalMacroFileNameField;
				}
				else if (keyValuePair.Key == "ReadOptionalMacroSegmentCountField")
				{
					bool readOptionalMacroSegmentCountField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacroSegmentCountField = readOptionalMacroSegmentCountField;
				}
				else if (keyValuePair.Key == "ReadOptionalMacroTimestampField")
				{
					bool readOptionalMacroTimestampField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacroTimestampField = readOptionalMacroTimestampField;
				}
				else if (keyValuePair.Key == "ReadOptionalMacroSenderField")
				{
					bool readOptionalMacroSenderField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacroSenderField = readOptionalMacroSenderField;
				}
				else if (keyValuePair.Key == "ReadOptionalMacroAddresseeField")
				{
					bool readOptionalMacroAddresseeField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacroAddresseeField = readOptionalMacroAddresseeField;
				}
				else if (keyValuePair.Key == "ReadOptionalMacroFileSizeField")
				{
					bool readOptionalMacroFileSizeField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacroFileSizeField = readOptionalMacroFileSizeField;
				}
				else if (keyValuePair.Key == "ReadOptionalMacroChecksumField")
				{
					bool readOptionalMacroChecksumField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacroChecksumField = readOptionalMacroChecksumField;
				}
				else if (keyValuePair.Key == "ReadOptionalMacro79AndAZField")
				{
					bool readOptionalMacro79AndAZField = StringHelper.ToBoolean(keyValuePair.Value);
					this._readOptionalMacro79AndAZField = readOptionalMacro79AndAZField;
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00007624 File Offset: 0x00006A24
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00007638 File Offset: 0x00006A38
		[Description("Direction to search for barcodes")]
		[Category("\t\t\t\t\tDirection")]
		[DefaultValue(BarcodeSearchDirection.Horizontal)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Search direction")]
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000764C File Offset: 0x00006A4C
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00007660 File Offset: 0x00006A60
		[Category("\t\t\tOptions")]
		[Description("If no barcodes of this symbology is found, auto pre-process the image and then re-scan")]
		[DefaultValue(false)]
		[DisplayName("Enable double pass")]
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

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00007674 File Offset: 0x00006A74
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00007688 File Offset: 0x00006A88
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("Mode")]
		[Description("MicroPDF417 Channel mode")]
		[DefaultValue(MicroPDF417BarcodeReadMode.Mode0)]
		[Category("\t\t\tOptions")]
		public MicroPDF417BarcodeReadMode ReadMode
		{
			get
			{
				return this._readMode;
			}
			set
			{
				this._readMode = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000769C File Offset: 0x00006A9C
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000076B0 File Offset: 0x00006AB0
		[Category("\tOptional Macro Fields")]
		[Description("Enables the return of the optional macro 'File Name' field")]
		[DisplayName("File name")]
		[DefaultValue(false)]
		public bool ReadOptionalMacroFileNameField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacroFileNameField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacroFileNameField = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x000076C4 File Offset: 0x00006AC4
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x000076D8 File Offset: 0x00006AD8
		[DefaultValue(false)]
		[Description("Enables the return of the optional macro 'Segment Count' field")]
		[Category("\tOptional Macro Fields")]
		[DisplayName("Segment count")]
		public bool ReadOptionalMacroSegmentCountField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacroSegmentCountField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacroSegmentCountField = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x000076EC File Offset: 0x00006AEC
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00007700 File Offset: 0x00006B00
		[DefaultValue(false)]
		[Description("Enables the return of the optional 'Time Stamp' count field")]
		[Category("\tOptional Macro Fields")]
		public bool ReadOptionalMacroTimestampField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacroTimestampField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacroTimestampField = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00007714 File Offset: 0x00006B14
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00007728 File Offset: 0x00006B28
		[DisplayName("Sender")]
		[Description("Enables the return of the optional 'Sender' field")]
		[DefaultValue(false)]
		[Category("\tOptional Macro Fields")]
		public bool ReadOptionalMacroSenderField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacroSenderField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacroSenderField = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0000773C File Offset: 0x00006B3C
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00007750 File Offset: 0x00006B50
		[DefaultValue(false)]
		[Category("\tOptional Macro Fields")]
		[DisplayName("Addressee")]
		[Description("Enables the return of the optional 'Addressee' field")]
		public bool ReadOptionalMacroAddresseeField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacroAddresseeField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacroAddresseeField = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00007764 File Offset: 0x00006B64
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x00007778 File Offset: 0x00006B78
		[Category("\tOptional Macro Fields")]
		[Description("Enables the return of the optional 'File Size' field")]
		[DisplayName("File size")]
		[DefaultValue(false)]
		public bool ReadOptionalMacroFileSizeField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacroFileSizeField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacroFileSizeField = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0000778C File Offset: 0x00006B8C
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x000077A0 File Offset: 0x00006BA0
		[Category("\tOptional Macro Fields")]
		[Description("Enables the return of the optional 'Checksum' field")]
		[DisplayName("Checksum")]
		[DefaultValue(false)]
		public bool ReadOptionalMacroChecksumField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacroChecksumField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacroChecksumField = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000077B4 File Offset: 0x00006BB4
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x000077C8 File Offset: 0x00006BC8
		[DisplayName("7 to 9 and A to Z")]
		[DefaultValue(false)]
		[Description("Enables the return of the optional '7 to 9 and A to Z' field")]
		[Category("\tOptional Macro Fields")]
		public bool ReadOptionalMacro79AndAZField
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readOptionalMacro79AndAZField;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readOptionalMacro79AndAZField = value;
			}
		}

		// Token: 0x04000641 RID: 1601
		private BarcodeSearchDirection _searchDirection = BarcodeSearchDirection.Horizontal;

		// Token: 0x04000642 RID: 1602
		private bool _enableDoublePass = false;

		// Token: 0x04000643 RID: 1603
		private MicroPDF417BarcodeReadMode _readMode = MicroPDF417BarcodeReadMode.Mode0;

		// Token: 0x04000644 RID: 1604
		private bool _readOptionalMacroFileNameField = false;

		// Token: 0x04000645 RID: 1605
		private bool _readOptionalMacroSegmentCountField = false;

		// Token: 0x04000646 RID: 1606
		private bool _readOptionalMacroTimestampField = false;

		// Token: 0x04000647 RID: 1607
		private bool _readOptionalMacroSenderField = false;

		// Token: 0x04000648 RID: 1608
		private bool _readOptionalMacroAddresseeField = false;

		// Token: 0x04000649 RID: 1609
		private bool _readOptionalMacroFileSizeField = false;

		// Token: 0x0400064A RID: 1610
		private bool _readOptionalMacroChecksumField = false;

		// Token: 0x0400064B RID: 1611
		private bool _readOptionalMacro79AndAZField = false;
	}
}
