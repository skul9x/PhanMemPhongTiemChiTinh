using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200021C RID: 540
	[Serializable]
	public class PDF417BarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000802C File Offset: 0x0000742C
		public override string FriendlyName
		{
			get
			{
				return "PDF417";
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00008040 File Offset: 0x00007440
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.PDF417
			};
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00012A30 File Offset: 0x00011E30
		public override object Clone()
		{
			PDF417BarcodeReadOptions pdf417BarcodeReadOptions = new PDF417BarcodeReadOptions();
			this.CopyTo(pdf417BarcodeReadOptions);
			return pdf417BarcodeReadOptions;
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00012A4C File Offset: 0x00011E4C
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			PDF417BarcodeReadOptions pdf417BarcodeReadOptions = options as PDF417BarcodeReadOptions;
			if (pdf417BarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			pdf417BarcodeReadOptions._searchDirection = this._searchDirection;
			pdf417BarcodeReadOptions._enableDoublePass = this._enableDoublePass;
			pdf417BarcodeReadOptions._enableFastMode = this._enableFastMode;
			pdf417BarcodeReadOptions._readMode = this._readMode;
			pdf417BarcodeReadOptions._returnCorruptedSymbolArea = this._returnCorruptedSymbolArea;
			pdf417BarcodeReadOptions._readOptionalMacroFileNameField = this._readOptionalMacroFileNameField;
			pdf417BarcodeReadOptions._readOptionalMacroSegmentCountField = this._readOptionalMacroSegmentCountField;
			pdf417BarcodeReadOptions._readOptionalMacroTimestampField = this._readOptionalMacroTimestampField;
			pdf417BarcodeReadOptions._readOptionalMacroSenderField = this._readOptionalMacroSenderField;
			pdf417BarcodeReadOptions._readOptionalMacroAddresseeField = this._readOptionalMacroAddresseeField;
			pdf417BarcodeReadOptions._readOptionalMacroFileSizeField = this._readOptionalMacroFileSizeField;
			pdf417BarcodeReadOptions._readOptionalMacroChecksumField = this._readOptionalMacroChecksumField;
			pdf417BarcodeReadOptions._readOptionalMacro79AndAZField = this._readOptionalMacro79AndAZField;
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00012B20 File Offset: 0x00011F20
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeSearchDirection searchDirection = this._searchDirection;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "SearchDirection", StringHelper.FromEnum(searchDirection)));
			bool enableDoublePass = this._enableDoublePass;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableDoublePass", StringHelper.FromBoolean(enableDoublePass)));
			bool enableFastMode = this._enableFastMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableFastMode", StringHelper.FromBoolean(enableFastMode)));
			PDF417BarcodeReadMode readMode = this._readMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadMode", StringHelper.FromEnum(readMode)));
			bool returnCorruptedSymbolArea = this._returnCorruptedSymbolArea;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReturnCorruptedSymbolArea", StringHelper.FromBoolean(returnCorruptedSymbolArea)));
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

		// Token: 0x060004B8 RID: 1208 RVA: 0x00012D20 File Offset: 0x00012120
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
				else if (keyValuePair.Key == "EnableFastMode")
				{
					bool enableFastMode = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableFastMode = enableFastMode;
				}
				else if (keyValuePair.Key == "ReadMode")
				{
					PDF417BarcodeReadMode readMode = StringHelper.ToEnum<PDF417BarcodeReadMode>(keyValuePair.Value);
					this._readMode = readMode;
				}
				else if (keyValuePair.Key == "ReturnCorruptedSymbolArea")
				{
					bool returnCorruptedSymbolArea = StringHelper.ToBoolean(keyValuePair.Value);
					this._returnCorruptedSymbolArea = returnCorruptedSymbolArea;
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000805C File Offset: 0x0000745C
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00008070 File Offset: 0x00007470
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Category("\t\t\t\t\tDirection")]
		[Description("Direction to search for barcodes")]
		[DisplayName("Search direction")]
		[DefaultValue(BarcodeSearchDirection.Horizontal)]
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00008084 File Offset: 0x00007484
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x00008098 File Offset: 0x00007498
		[DefaultValue(false)]
		[Description("If no barcodes of this symbology is found, auto pre-process the image and then re-scan")]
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x000080AC File Offset: 0x000074AC
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x000080C0 File Offset: 0x000074C0
		[Category("\t\t\tOptions")]
		[DefaultValue(false)]
		[DisplayName("Enable fast mode")]
		[Description("Enables fast find feature when reading PDF417 symbols")]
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x000080D4 File Offset: 0x000074D4
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x000080E8 File Offset: 0x000074E8
		[DisplayName("Mode")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(PDF417BarcodeReadMode.Mode0)]
		[Category("\t\t\tOptions")]
		[Description("PDF417 Channel mode")]
		public PDF417BarcodeReadMode ReadMode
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000080FC File Offset: 0x000074FC
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x00008110 File Offset: 0x00007510
		[Category("\t\tError Checking and Correction")]
		[Description("Enables the engine to return the area that an un-readable PDF417 symbol is located")]
		[DisplayName("Return corrupted symbol area")]
		[DefaultValue(false)]
		public bool ReturnCorruptedSymbolArea
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._returnCorruptedSymbolArea;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._returnCorruptedSymbolArea = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00008124 File Offset: 0x00007524
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x00008138 File Offset: 0x00007538
		[DisplayName("File name")]
		[Description("Enables the return of the optional macro 'File Name' field")]
		[Category("\tOptional Macro Fields")]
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000814C File Offset: 0x0000754C
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x00008160 File Offset: 0x00007560
		[Description("Enables the return of the optional macro 'Segment Count' field")]
		[DisplayName("Segment count")]
		[Category("\tOptional Macro Fields")]
		[DefaultValue(false)]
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00008174 File Offset: 0x00007574
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x00008188 File Offset: 0x00007588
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

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0000819C File Offset: 0x0000759C
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x000081B0 File Offset: 0x000075B0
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

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x000081C4 File Offset: 0x000075C4
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x000081D8 File Offset: 0x000075D8
		[DisplayName("Addressee")]
		[Description("Enables the return of the optional 'Addressee' field")]
		[DefaultValue(false)]
		[Category("\tOptional Macro Fields")]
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

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x000081EC File Offset: 0x000075EC
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00008200 File Offset: 0x00007600
		[Description("Enables the return of the optional 'File Size' field")]
		[DefaultValue(false)]
		[DisplayName("File size")]
		[Category("\tOptional Macro Fields")]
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

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00008214 File Offset: 0x00007614
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x00008228 File Offset: 0x00007628
		[DefaultValue(false)]
		[Description("Enables the return of the optional 'Checksum' field")]
		[DisplayName("Checksum")]
		[Category("\tOptional Macro Fields")]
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

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0000823C File Offset: 0x0000763C
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x00008250 File Offset: 0x00007650
		[DisplayName("7 to 9 and A to Z")]
		[DefaultValue(false)]
		[Category("\tOptional Macro Fields")]
		[Description("Enables the return of the optional '7 to 9 and A to Z' field")]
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

		// Token: 0x04000670 RID: 1648
		private BarcodeSearchDirection _searchDirection = BarcodeSearchDirection.Horizontal;

		// Token: 0x04000671 RID: 1649
		private bool _enableDoublePass = false;

		// Token: 0x04000672 RID: 1650
		private bool _enableFastMode = false;

		// Token: 0x04000673 RID: 1651
		private PDF417BarcodeReadMode _readMode = PDF417BarcodeReadMode.Mode0;

		// Token: 0x04000674 RID: 1652
		private bool _returnCorruptedSymbolArea = false;

		// Token: 0x04000675 RID: 1653
		private bool _readOptionalMacroFileNameField = false;

		// Token: 0x04000676 RID: 1654
		private bool _readOptionalMacroSegmentCountField = false;

		// Token: 0x04000677 RID: 1655
		private bool _readOptionalMacroTimestampField = false;

		// Token: 0x04000678 RID: 1656
		private bool _readOptionalMacroSenderField = false;

		// Token: 0x04000679 RID: 1657
		private bool _readOptionalMacroAddresseeField = false;

		// Token: 0x0400067A RID: 1658
		private bool _readOptionalMacroFileSizeField = false;

		// Token: 0x0400067B RID: 1659
		private bool _readOptionalMacroChecksumField = false;

		// Token: 0x0400067C RID: 1660
		private bool _readOptionalMacro79AndAZField = false;
	}
}
