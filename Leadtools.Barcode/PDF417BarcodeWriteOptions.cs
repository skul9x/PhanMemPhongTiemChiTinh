using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200021D RID: 541
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public class PDF417BarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00008264 File Offset: 0x00007664
		public override string FriendlyName
		{
			get
			{
				return "PDF417";
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00008278 File Offset: 0x00007678
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.PDF417
			};
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x0001302C File Offset: 0x0001242C
		public override object Clone()
		{
			PDF417BarcodeWriteOptions pdf417BarcodeWriteOptions = new PDF417BarcodeWriteOptions();
			this.CopyTo(pdf417BarcodeWriteOptions);
			return pdf417BarcodeWriteOptions;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00013048 File Offset: 0x00012448
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			PDF417BarcodeWriteOptions pdf417BarcodeWriteOptions = options as PDF417BarcodeWriteOptions;
			if (pdf417BarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			pdf417BarcodeWriteOptions._horizontalAlignment = this._horizontalAlignment;
			pdf417BarcodeWriteOptions._verticalAlignment = this._verticalAlignment;
			pdf417BarcodeWriteOptions._truncated = this._truncated;
			pdf417BarcodeWriteOptions._enableGroupMode = this._enableGroupMode;
			pdf417BarcodeWriteOptions._symbolWidthAspectRatio = this._symbolWidthAspectRatio;
			pdf417BarcodeWriteOptions._symbolHeightAspectRatio = this._symbolHeightAspectRatio;
			pdf417BarcodeWriteOptions._limitByRowsAndColumns = this._limitByRowsAndColumns;
			pdf417BarcodeWriteOptions._rows = this._rows;
			pdf417BarcodeWriteOptions._columns = this._columns;
			pdf417BarcodeWriteOptions._xModule = this._xModule;
			pdf417BarcodeWriteOptions._xModuleAspectRatio = this._xModuleAspectRatio;
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00013104 File Offset: 0x00012504
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			BarcodeAlignment horizontalAlignment = this._horizontalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "HorizontalAlignment", StringHelper.FromEnum(horizontalAlignment)));
			BarcodeAlignment verticalAlignment = this._verticalAlignment;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "VerticalAlignment", StringHelper.FromEnum(verticalAlignment)));
			bool truncated = this._truncated;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "Truncated", StringHelper.FromBoolean(truncated)));
			bool enableGroupMode = this._enableGroupMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "EnableGroupMode", StringHelper.FromBoolean(enableGroupMode)));
			int symbolWidthAspectRatio = this._symbolWidthAspectRatio;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SymbolWidthAspectRatio", StringHelper.FromInt32(symbolWidthAspectRatio)));
			int symbolHeightAspectRatio = this._symbolHeightAspectRatio;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SymbolHeightAspectRatio", StringHelper.FromInt32(symbolHeightAspectRatio)));
			bool limitByRowsAndColumns = this._limitByRowsAndColumns;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "LimitByRowsAndColumns", StringHelper.FromBoolean(limitByRowsAndColumns)));
			int rows = this._rows;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "Rows", StringHelper.FromInt32(rows)));
			int columns = this._columns;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "Columns", StringHelper.FromInt32(columns)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			int xModuleAspectRatio = this._xModuleAspectRatio;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModuleAspectRatio", StringHelper.FromInt32(xModuleAspectRatio)));
			PDF417BarcodeECCLevel eccLevel = this._eccLevel;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "ECCLevel", StringHelper.FromEnum(eccLevel)));
			int eccPercentage = this._eccPercentage;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "ECCPercentage", StringHelper.FromInt32(eccPercentage)));
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001330C File Offset: 0x0001270C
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
				else if (keyValuePair.Key == "Truncated")
				{
					bool truncated = StringHelper.ToBoolean(keyValuePair.Value);
					this._truncated = truncated;
				}
				else if (keyValuePair.Key == "EnableGroupMode")
				{
					bool enableGroupMode = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableGroupMode = enableGroupMode;
				}
				else if (keyValuePair.Key == "SymbolWidthAspectRatio")
				{
					this.SymbolWidthAspectRatio = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "SymbolHeightAspectRatio")
				{
					this.SymbolHeightAspectRatio = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "LimitByRowsAndColumns")
				{
					bool limitByRowsAndColumns = StringHelper.ToBoolean(keyValuePair.Value);
					this._limitByRowsAndColumns = limitByRowsAndColumns;
				}
				else if (keyValuePair.Key == "Rows")
				{
					this.Rows = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "Columns")
				{
					this.Columns = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "XModuleAspectRatio")
				{
					this.XModuleAspectRatio = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "ECCLevel")
				{
					PDF417BarcodeECCLevel eccLevel = StringHelper.ToEnum<PDF417BarcodeECCLevel>(keyValuePair.Value);
					this._eccLevel = eccLevel;
				}
				else if (keyValuePair.Key == "ECCPercentage")
				{
					this.ECCPercentage = StringHelper.ToInt32(keyValuePair.Value);
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x00008294 File Offset: 0x00007694
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x000082A8 File Offset: 0x000076A8
		[Description("Horizontal alignment for the barcode inside the bounds. Near (Left), Center or Far (Right)")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(BarcodeAlignment.Near)]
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x000082BC File Offset: 0x000076BC
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x000082D0 File Offset: 0x000076D0
		[Description("Vertical alignment for the barcode inside the bounds. Near (Top), Center or Far (Bottom)")]
		[DisplayName("Vertical alignment")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Category("\t\t\tAlignment")]
		[DefaultValue(BarcodeAlignment.Near)]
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x000082E4 File Offset: 0x000076E4
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x000082F8 File Offset: 0x000076F8
		[Description("Write Truncated PDF417 symbols")]
		[DefaultValue(false)]
		[DisplayName("Truncated")]
		[Category("\t\tOptions")]
		public bool Truncated
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._truncated;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._truncated = value;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x0000830C File Offset: 0x0000770C
		// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00008320 File Offset: 0x00007720
		[Description("Enable group mode")]
		[DefaultValue(false)]
		[Category("\t\tOptions")]
		[DisplayName("Enable group mode")]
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

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00008334 File Offset: 0x00007734
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00008348 File Offset: 0x00007748
		[DefaultValue(2)]
		[LEADPropertyOrder(2)]
		[DisplayName("Symbol width aspect ratio")]
		[Description("The width part of the aspect ratio for the symbol. Aspect ratio is Symbol height aspect ratio/symbol width aspect ratio. Must be value greater than or equal to 1")]
		[Category("\tSize")]
		public int SymbolWidthAspectRatio
		{
			get
			{
				return this._symbolWidthAspectRatio;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1");
				}
				this._symbolWidthAspectRatio = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00008378 File Offset: 0x00007778
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x0000838C File Offset: 0x0000778C
		[DefaultValue(1)]
		[Category("\tSize")]
		[DisplayName("Symbol height aspect ratio")]
		[Description("The height part of the aspect ratio for the symbol. Aspect ratio is Symbol height aspect ratio/symbol width aspect ratio. Must be value greater than or equal to 1")]
		[LEADPropertyOrder(3)]
		public int SymbolHeightAspectRatio
		{
			get
			{
				return this._symbolHeightAspectRatio;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1");
				}
				this._symbolHeightAspectRatio = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x000083BC File Offset: 0x000077BC
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x000083D0 File Offset: 0x000077D0
		[DefaultValue(false)]
		[DisplayName("Limit by rows and columns")]
		[LEADPropertyOrder(1)]
		[Description("Use the Rows and Columns values as limits when writing the symbol")]
		[Category("\tSize")]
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x000083E4 File Offset: 0x000077E4
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x000083F8 File Offset: 0x000077F8
		[LEADPropertyOrder(4)]
		[Category("\tSize")]
		[DefaultValue(0)]
		[Description("The number or limites of rows to use when writing the symbol. Only used when Limit by rows and columns is true. Must be a value greater than or equal to 0 and less than or equals to 90")]
		[DisplayName("Rows")]
		public int Rows
		{
			get
			{
				return this._rows;
			}
			set
			{
				if (value <= 90)
				{
					this._rows = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 90");
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0000842C File Offset: 0x0000782C
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x00008440 File Offset: 0x00007840
		[DefaultValue(0)]
		[Description("The number or limites of columns to use when writing the symbol. Only used when Limit by rows and columns is true. Must be a value greater than or equal to 0 and less than or equal to 30")]
		[LEADPropertyOrder(5)]
		[DisplayName("Columns")]
		[Category("\tSize")]
		public int Columns
		{
			get
			{
				return this._columns;
			}
			set
			{
				if (value <= 30)
				{
					this._columns = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 30");
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00008474 File Offset: 0x00007874
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00008488 File Offset: 0x00007888
		[DefaultValue(30)]
		[Category("\tSize")]
		[DisplayName("XModule")]
		[Description("Size of the smallest module when writing in thousands of an inch (0.001). If the value is too small, a minimum of 2 pixels will be used. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[LEADPropertyOrder(6)]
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000084BC File Offset: 0x000078BC
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x000084D0 File Offset: 0x000078D0
		[LEADPropertyOrder(7)]
		[Category("\tSize")]
		[DefaultValue(3)]
		[DisplayName("XModule aspect ratio")]
		[Description("The ratio of the width of the smallest element (XModule) to the height of a row of the PDF417 symbol. Must be value greater than or equal to 1")]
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00008500 File Offset: 0x00007900
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00008514 File Offset: 0x00007914
		[DisplayName("ECC level")]
		[Category("Error Checking and Correction")]
		[Description("ECC level to use")]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DefaultValue(PDF417BarcodeECCLevel.Level0)]
		public PDF417BarcodeECCLevel ECCLevel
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

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00008528 File Offset: 0x00007928
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x0000853C File Offset: 0x0000793C
		[DefaultValue(0)]
		[Category("Error Checking and Correction")]
		[DisplayName("ECC percentage")]
		[Description("The ECC character percentage. Only used when ECC level is Use percentage. Must be a value greater than or equal to 0 and less than or equal to 100")]
		public int ECCPercentage
		{
			get
			{
				return this._eccPercentage;
			}
			set
			{
				if (value <= 100)
				{
					this._eccPercentage = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 100");
			}
		}

		// Token: 0x0400067D RID: 1661
		private BarcodeAlignment _horizontalAlignment = BarcodeAlignment.Near;

		// Token: 0x0400067E RID: 1662
		private BarcodeAlignment _verticalAlignment = BarcodeAlignment.Near;

		// Token: 0x0400067F RID: 1663
		private bool _truncated = false;

		// Token: 0x04000680 RID: 1664
		private bool _enableGroupMode = false;

		// Token: 0x04000681 RID: 1665
		private int _symbolWidthAspectRatio = 2;

		// Token: 0x04000682 RID: 1666
		private int _symbolHeightAspectRatio = 1;

		// Token: 0x04000683 RID: 1667
		private bool _limitByRowsAndColumns = false;

		// Token: 0x04000684 RID: 1668
		private int _rows = 0;

		// Token: 0x04000685 RID: 1669
		private int _columns = 0;

		// Token: 0x04000686 RID: 1670
		private int _xModule = 30;

		// Token: 0x04000687 RID: 1671
		private int _xModuleAspectRatio = 3;

		// Token: 0x04000688 RID: 1672
		private PDF417BarcodeECCLevel _eccLevel = PDF417BarcodeECCLevel.Level0;

		// Token: 0x04000689 RID: 1673
		private int _eccPercentage = 0;
	}
}
