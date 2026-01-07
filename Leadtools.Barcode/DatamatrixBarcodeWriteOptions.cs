using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000211 RID: 529
	[Serializable]
	public class DatamatrixBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00006FE4 File Offset: 0x000063E4
		public override string FriendlyName
		{
			get
			{
				return "Datamatrix";
			}
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00006FF8 File Offset: 0x000063F8
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.Datamatrix
			};
		}

		// Token: 0x060003DA RID: 986 RVA: 0x000103B0 File Offset: 0x0000F7B0
		public override object Clone()
		{
			DatamatrixBarcodeWriteOptions datamatrixBarcodeWriteOptions = new DatamatrixBarcodeWriteOptions();
			this.CopyTo(datamatrixBarcodeWriteOptions);
			return datamatrixBarcodeWriteOptions;
		}

		// Token: 0x060003DB RID: 987 RVA: 0x000103CC File Offset: 0x0000F7CC
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			DatamatrixBarcodeWriteOptions datamatrixBarcodeWriteOptions = options as DatamatrixBarcodeWriteOptions;
			if (datamatrixBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			datamatrixBarcodeWriteOptions._horizontalAlignment = this._horizontalAlignment;
			datamatrixBarcodeWriteOptions._verticalAlignment = this._verticalAlignment;
			datamatrixBarcodeWriteOptions._disableCompression = this._disableCompression;
			datamatrixBarcodeWriteOptions._groupNumber = this._groupNumber;
			datamatrixBarcodeWriteOptions._groupTotal = this._groupTotal;
			datamatrixBarcodeWriteOptions._xModule = this._xModule;
			datamatrixBarcodeWriteOptions._fileIdNumberLowByte = this._fileIdNumberLowByte;
			datamatrixBarcodeWriteOptions._fileIdNumberHighByte = this._fileIdNumberHighByte;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00010464 File Offset: 0x0000F864
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeAlignment horizontalAlignment = this._horizontalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "HorizontalAlignment", StringHelper.FromEnum(horizontalAlignment)));
			BarcodeAlignment verticalAlignment = this._verticalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "VerticalAlignment", StringHelper.FromEnum(verticalAlignment)));
			bool disableCompression = this._disableCompression;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "DisableCompression", StringHelper.FromBoolean(disableCompression)));
			int groupNumber = this._groupNumber;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "GroupNumber", StringHelper.FromInt32(groupNumber)));
			byte fileIdNumberLowByte = this._fileIdNumberLowByte;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "FileIdNumberLowByte", StringHelper.FromInt32((int)fileIdNumberLowByte)));
			byte fileIdNumberHighByte = this._fileIdNumberHighByte;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "FileIdNumberHighByte", StringHelper.FromInt32((int)fileIdNumberHighByte)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00010580 File Offset: 0x0000F980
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
				else if (keyValuePair.Key == "DisableCompression")
				{
					bool disableCompression = StringHelper.ToBoolean(keyValuePair.Value);
					this._disableCompression = disableCompression;
				}
				else if (keyValuePair.Key == "GroupNumber")
				{
					this.GroupNumber = (int)((byte)StringHelper.ToInt32(keyValuePair.Value));
				}
				else if (keyValuePair.Key == "FileIdNumberLowByte")
				{
					this.FileIdNumberLowByte = (byte)StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "FileIdNumberHighByte")
				{
					this.FileIdNumberHighByte = (byte)StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00007014 File Offset: 0x00006414
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00007028 File Offset: 0x00006428
		[DefaultValue(BarcodeAlignment.Near)]
		[Category("\t\t\tAlignment")]
		[Description("Horizontal alignment for the barcode inside the bounds. Near (Left), Center or Far (Right)")]
		[DisplayName("Horizontal alignment")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x0000703C File Offset: 0x0000643C
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00007050 File Offset: 0x00006450
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(BarcodeAlignment.Near)]
		[DisplayName("Vertical alignment")]
		[Category("\t\t\tAlignment")]
		[Description("Vertical alignment for the barcode inside the bounds. Near (Top), Center or Far (Bottom)")]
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00007064 File Offset: 0x00006464
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00007078 File Offset: 0x00006478
		[Category("\t\tOptions")]
		[DisplayName("Disable compression")]
		[DefaultValue(false)]
		[Description("Write data into the symbol without compression. Two bytes must be added to the data, then the data is written byte for byte to the symbol")]
		public bool DisableCompression
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._disableCompression;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._disableCompression = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000708C File Offset: 0x0000648C
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x000070A0 File Offset: 0x000064A0
		[DefaultValue(0)]
		[Category("\t\tOptions")]
		[DisplayName("Group number")]
		[Description("Group number for Datamatrix code symbols. Must be value greater than or equal to 0 and less than or equal to 16")]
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x000070D4 File Offset: 0x000064D4
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x000070E8 File Offset: 0x000064E8
		[Category("\t\tOptions")]
		[DisplayName("Group total")]
		[Description("Group total for Datamatrix code symbols. Must be value greater than or equal to 0 and less than or equal to 16")]
		[DefaultValue(0)]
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000711C File Offset: 0x0000651C
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00007130 File Offset: 0x00006530
		[DefaultValue(1)]
		[Description("The low byte of the file ID number. Must be a value greater than or equal to 1 and less than or equal to 254")]
		[Category("\t\tOptions")]
		[DisplayName("File ID low")]
		public byte FileIdNumberLowByte
		{
			get
			{
				return this._fileIdNumberLowByte;
			}
			set
			{
				if (value + 255 <= 253)
				{
					this._fileIdNumberLowByte = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1 and less than or equal to 254");
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0000716C File Offset: 0x0000656C
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00007180 File Offset: 0x00006580
		[DefaultValue(1)]
		[DisplayName("File ID high")]
		[Description("The high byte of the file ID number. Must be a value greater than or equal to 1 and less than or equal to 254")]
		[Category("\t\tOptions")]
		public byte FileIdNumberHighByte
		{
			get
			{
				return this._fileIdNumberHighByte;
			}
			set
			{
				if (value + 255 <= 253)
				{
					this._fileIdNumberHighByte = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1 and less than or equal to 254");
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x000071BC File Offset: 0x000065BC
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x000071D0 File Offset: 0x000065D0
		[Description("Size of the smallest module when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[Category("\tSize")]
		[DisplayName("XModule")]
		[DefaultValue(30)]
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

		// Token: 0x04000629 RID: 1577
		private BarcodeAlignment _horizontalAlignment = BarcodeAlignment.Near;

		// Token: 0x0400062A RID: 1578
		private BarcodeAlignment _verticalAlignment = BarcodeAlignment.Near;

		// Token: 0x0400062B RID: 1579
		private bool _disableCompression = false;

		// Token: 0x0400062C RID: 1580
		private int _groupNumber = 0;

		// Token: 0x0400062D RID: 1581
		private int _groupTotal = 0;

		// Token: 0x0400062E RID: 1582
		private byte _fileIdNumberLowByte = 1;

		// Token: 0x0400062F RID: 1583
		private byte _fileIdNumberHighByte = 1;

		// Token: 0x04000630 RID: 1584
		private int _xModule = 30;
	}
}
