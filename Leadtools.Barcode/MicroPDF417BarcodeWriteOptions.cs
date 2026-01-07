using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000217 RID: 535
	[Serializable]
	public class MicroPDF417BarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x000077DC File Offset: 0x00006BDC
		public override string FriendlyName
		{
			get
			{
				return "MicroPDF417";
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000077F0 File Offset: 0x00006BF0
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.MicroPDF417
			};
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000116E0 File Offset: 0x00010AE0
		public override object Clone()
		{
			MicroPDF417BarcodeWriteOptions microPDF417BarcodeWriteOptions = new MicroPDF417BarcodeWriteOptions();
			this.CopyTo(microPDF417BarcodeWriteOptions);
			return microPDF417BarcodeWriteOptions;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000116FC File Offset: 0x00010AFC
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			MicroPDF417BarcodeWriteOptions microPDF417BarcodeWriteOptions = options as MicroPDF417BarcodeWriteOptions;
			if (microPDF417BarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			microPDF417BarcodeWriteOptions._horizontalAlignment = this._horizontalAlignment;
			microPDF417BarcodeWriteOptions._verticalAlignment = this._verticalAlignment;
			microPDF417BarcodeWriteOptions._useMode128Emulation = this._useMode128Emulation;
			microPDF417BarcodeWriteOptions._isLinked = this._isLinked;
			microPDF417BarcodeWriteOptions._enableGroupMode = this._enableGroupMode;
			microPDF417BarcodeWriteOptions._xModule = this._xModule;
			microPDF417BarcodeWriteOptions._xModuleAspectRatio = this._xModuleAspectRatio;
			microPDF417BarcodeWriteOptions._limitByRowsAndColumns = this._limitByRowsAndColumns;
			microPDF417BarcodeWriteOptions._symbolSize = this._symbolSize;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000117A0 File Offset: 0x00010BA0
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeAlignment horizontalAlignment = this._horizontalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "HorizontalAlignment", StringHelper.FromEnum(horizontalAlignment)));
			BarcodeAlignment verticalAlignment = this._verticalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "VerticalAlignment", StringHelper.FromEnum(verticalAlignment)));
			bool useMode128Emulation = this._useMode128Emulation;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "UseMode128Emulation", StringHelper.FromBoolean(useMode128Emulation)));
			bool isLinked = this._isLinked;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "IsLinked", StringHelper.FromBoolean(isLinked)));
			bool enableGroupMode = this._enableGroupMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "EnableGroupMode", StringHelper.FromBoolean(enableGroupMode)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			int xModuleAspectRatio = this._xModuleAspectRatio;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModuleAspectRatio", StringHelper.FromInt32(xModuleAspectRatio)));
			bool limitByRowsAndColumns = this._limitByRowsAndColumns;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "LimitByRowsAndColumns", StringHelper.FromBoolean(limitByRowsAndColumns)));
			MicroPDF417BarcodeSymbolSize symbolSize = this._symbolSize;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SymbolSize", StringHelper.FromEnum(symbolSize)));
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00011910 File Offset: 0x00010D10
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
				else if (keyValuePair.Key == "UseMode128Emulation")
				{
					bool useMode128Emulation = StringHelper.ToBoolean(keyValuePair.Value);
					this._useMode128Emulation = useMode128Emulation;
				}
				else if (keyValuePair.Key == "IsLinked")
				{
					bool isLinked = StringHelper.ToBoolean(keyValuePair.Value);
					this._isLinked = isLinked;
				}
				else if (keyValuePair.Key == "EnableGroupMode")
				{
					bool enableGroupMode = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableGroupMode = enableGroupMode;
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "XModuleAspectRatio")
				{
					this.XModuleAspectRatio = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "LimitByRowsAndColumns")
				{
					bool limitByRowsAndColumns = StringHelper.ToBoolean(keyValuePair.Value);
					this._limitByRowsAndColumns = limitByRowsAndColumns;
				}
				else if (keyValuePair.Key == "SymbolSize")
				{
					MicroPDF417BarcodeSymbolSize symbolSize = StringHelper.ToEnum<MicroPDF417BarcodeSymbolSize>(keyValuePair.Value);
					this._symbolSize = symbolSize;
				}
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000780C File Offset: 0x00006C0C
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00007820 File Offset: 0x00006C20
		[Description("Horizontal alignment for the barcode inside the bounds. Near (Left), Center or Far (Right)")]
		[DisplayName("Horizontal alignment")]
		[Category("\t\t\tAlignment")]
		[DefaultValue(BarcodeAlignment.Near)]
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00007834 File Offset: 0x00006C34
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x00007848 File Offset: 0x00006C48
		[DefaultValue(BarcodeAlignment.Near)]
		[Description("Vertical alignment for the barcode inside the bounds. Near (Top), Center or Far (Bottom)")]
		[DisplayName("Vertical alignment")]
		[Category("\t\t\tAlignment")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000785C File Offset: 0x00006C5C
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00007870 File Offset: 0x00006C70
		[DisplayName("Mode 128 emulation")]
		[DefaultValue(false)]
		[Description("Use the Function Code word for Code 128 emulation")]
		[Category("\t\tOptions")]
		public bool UseMode128Emulation
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._useMode128Emulation;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._useMode128Emulation = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x00007884 File Offset: 0x00006C84
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00007898 File Offset: 0x00006C98
		[DisplayName("Is linked")]
		[Description("The MicroPDF417 barcode is linked to a linear symbol that is printed below it")]
		[Category("\t\tOptions")]
		[DefaultValue(false)]
		public bool IsLinked
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._isLinked;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._isLinked = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x000078AC File Offset: 0x00006CAC
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x000078C0 File Offset: 0x00006CC0
		[DisplayName("Enable group mode")]
		[Description("Enable group mode")]
		[Category("\t\tOptions")]
		[DefaultValue(false)]
		public bool EnableGroupMode
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._enableGroupMode;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._enableGroupMode = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x000078D4 File Offset: 0x00006CD4
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x000078E8 File Offset: 0x00006CE8
		[DefaultValue(30)]
		[Description("Size of the smallest module when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[DisplayName("XModule")]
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x0000791C File Offset: 0x00006D1C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00007930 File Offset: 0x00006D30
		[Description("The ratio of the width of the smallest element (XModule) to the height of a row of the MicroPDF417 symbol. Must be value greater than or equal to 1")]
		[DefaultValue(3)]
		[DisplayName("XModule aspect ratio")]
		[Category("\tSize")]
		public int XModuleAspectRatio
		{
			get
			{
				return this._xModuleAspectRatio;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1");
				}
				this._xModuleAspectRatio = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00007960 File Offset: 0x00006D60
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00007974 File Offset: 0x00006D74
		[Description("Use the SymbolSize values as limits when writing the symbol")]
		[Category("\tSize")]
		[DefaultValue(false)]
		[DisplayName("Limit by rows and columns")]
		public bool LimitByRowsAndColumns
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._limitByRowsAndColumns;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._limitByRowsAndColumns = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00007988 File Offset: 0x00006D88
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0000799C File Offset: 0x00006D9C
		[DefaultValue(MicroPDF417BarcodeSymbolSize.Smallest)]
		[DisplayName("Symbol size")]
		[Description("Symbol size (rows X columns)")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Category("\tSize")]
		public MicroPDF417BarcodeSymbolSize SymbolSize
		{
			get
			{
				return this._symbolSize;
			}
			set
			{
				this._symbolSize = value;
			}
		}

		// Token: 0x0400064C RID: 1612
		private BarcodeAlignment _horizontalAlignment = BarcodeAlignment.Near;

		// Token: 0x0400064D RID: 1613
		private BarcodeAlignment _verticalAlignment = BarcodeAlignment.Near;

		// Token: 0x0400064E RID: 1614
		private bool _useMode128Emulation = false;

		// Token: 0x0400064F RID: 1615
		private bool _isLinked = false;

		// Token: 0x04000650 RID: 1616
		private bool _enableGroupMode = false;

		// Token: 0x04000651 RID: 1617
		private int _xModule = 30;

		// Token: 0x04000652 RID: 1618
		private int _xModuleAspectRatio = 3;

		// Token: 0x04000653 RID: 1619
		private bool _limitByRowsAndColumns = false;

		// Token: 0x04000654 RID: 1620
		private MicroPDF417BarcodeSymbolSize _symbolSize = MicroPDF417BarcodeSymbolSize.Smallest;
	}
}
