using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200020F RID: 527
	[Serializable]
	public class DatamatrixBarcodeReadOptions : BarcodeReadOptions
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00006E70 File Offset: 0x00006270
		public override string FriendlyName
		{
			get
			{
				return "Datamatrix";
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00006E84 File Offset: 0x00006284
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.Datamatrix
			};
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000100E4 File Offset: 0x0000F4E4
		public override object Clone()
		{
			DatamatrixBarcodeReadOptions datamatrixBarcodeReadOptions = new DatamatrixBarcodeReadOptions();
			this.CopyTo(datamatrixBarcodeReadOptions);
			return datamatrixBarcodeReadOptions;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00010100 File Offset: 0x0000F500
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			DatamatrixBarcodeReadOptions datamatrixBarcodeReadOptions = options as DatamatrixBarcodeReadOptions;
			if (datamatrixBarcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			datamatrixBarcodeReadOptions._enableInvertedSymbols = this._enableInvertedSymbols;
			datamatrixBarcodeReadOptions._enableDoublePass = this._enableDoublePass;
			datamatrixBarcodeReadOptions._enableFastMode = this._enableFastMode;
			datamatrixBarcodeReadOptions._enableSmallSymbols = this._enableSmallSymbols;
			datamatrixBarcodeReadOptions._readSquareSymbolsOnly = this._readSquareSymbolsOnly;
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00010174 File Offset: 0x0000F574
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			bool enableInvertedSymbols = this._enableInvertedSymbols;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableInvertedSymbols", StringHelper.FromBoolean(enableInvertedSymbols)));
			bool enableDoublePass = this._enableDoublePass;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableDoublePass", StringHelper.FromBoolean(enableDoublePass)));
			bool enableFastMode = this._enableFastMode;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableFastMode", StringHelper.FromBoolean(enableFastMode)));
			bool readSquareSymbolsOnly = this._readSquareSymbolsOnly;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ReadSquareSymbolsOnly", StringHelper.FromBoolean(readSquareSymbolsOnly)));
			bool enableSmallSymbols = this._enableSmallSymbols;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "EnableSmallSymbols", StringHelper.FromBoolean(enableSmallSymbols)));
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00010238 File Offset: 0x0000F638
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "EnableInvertedSymbols")
				{
					bool enableInvertedSymbols = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableInvertedSymbols = enableInvertedSymbols;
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
				else if (keyValuePair.Key == "ReadSquareSymbolsOnly")
				{
					bool readSquareSymbolsOnly = StringHelper.ToBoolean(keyValuePair.Value);
					this._readSquareSymbolsOnly = readSquareSymbolsOnly;
				}
				else if (keyValuePair.Key == "EnableSmallSymbols")
				{
					bool enableSmallSymbols = StringHelper.ToBoolean(keyValuePair.Value);
					this._enableSmallSymbols = enableSmallSymbols;
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00006EA0 File Offset: 0x000062A0
		// (set) Token: 0x060003BE RID: 958 RVA: 0x00006EB4 File Offset: 0x000062B4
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00006EC8 File Offset: 0x000062C8
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00006EDC File Offset: 0x000062DC
		[DefaultValue(false)]
		[Description("Forces the Datamatrix reader to search for both inverted and normal (non-inverted) symbols")]
		[DisplayName("Enable Inverted Symbols")]
		[Category("\t\t\tOptions")]
		public bool EnableInvertedSymbols
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._enableInvertedSymbols;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._enableInvertedSymbols = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00006EF0 File Offset: 0x000062F0
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x00006F04 File Offset: 0x00006304
		[DefaultValue(true)]
		[DisplayName("Enable fast mode")]
		[Category("\t\t\tOptions")]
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x00006F18 File Offset: 0x00006318
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x00006F2C File Offset: 0x0000632C
		[Description("Enable reading square symbols only. Otherwise, read recatngular and square symbols")]
		[DefaultValue(false)]
		[DisplayName("Square symbols only")]
		[Category("\t\t\tOptions")]
		public bool ReadSquareSymbolsOnly
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._readSquareSymbolsOnly;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._readSquareSymbolsOnly = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00006F40 File Offset: 0x00006340
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x00006F54 File Offset: 0x00006354
		[Description("Enables reading small symbols that are 20 to 40 pixels")]
		[Category("\t\t\tOptions")]
		[DisplayName("Enable reading small symbols")]
		[DefaultValue(true)]
		public bool EnableSmallSymbols
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._enableSmallSymbols;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._enableSmallSymbols = value;
			}
		}

		// Token: 0x04000620 RID: 1568
		private bool _enableDoublePass = false;

		// Token: 0x04000621 RID: 1569
		private bool _enableInvertedSymbols = false;

		// Token: 0x04000622 RID: 1570
		private bool _enableFastMode = true;

		// Token: 0x04000623 RID: 1571
		private bool _readSquareSymbolsOnly = false;

		// Token: 0x04000624 RID: 1572
		private bool _enableSmallSymbols = true;
	}
}
