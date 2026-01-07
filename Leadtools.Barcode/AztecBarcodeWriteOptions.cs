using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000227 RID: 551
	[Serializable]
	public class AztecBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00008B04 File Offset: 0x00007F04
		public override string FriendlyName
		{
			get
			{
				return "Aztec";
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00008B18 File Offset: 0x00007F18
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.Aztec
			};
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00014540 File Offset: 0x00013940
		public override object Clone()
		{
			AztecBarcodeWriteOptions aztecBarcodeWriteOptions = new AztecBarcodeWriteOptions();
			this.CopyTo(aztecBarcodeWriteOptions);
			return aztecBarcodeWriteOptions;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001455C File Offset: 0x0001395C
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			AztecBarcodeWriteOptions aztecBarcodeWriteOptions = options as AztecBarcodeWriteOptions;
			if (aztecBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			aztecBarcodeWriteOptions._symbolModel = this._symbolModel;
			aztecBarcodeWriteOptions._xModule = this._xModule;
			aztecBarcodeWriteOptions._QuietZone = this._QuietZone;
			aztecBarcodeWriteOptions._ErrorCorrectionRate = this._ErrorCorrectionRate;
			aztecBarcodeWriteOptions._AztecRune = this._AztecRune;
			aztecBarcodeWriteOptions._AztecRuneValue = this._AztecRuneValue;
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x000145DC File Offset: 0x000139DC
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			AztecBarcodeSymbolModel symbolModel = this._symbolModel;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SymbolModel", StringHelper.FromEnum(symbolModel)));
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			int quietZone = this._QuietZone;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "QuietZone", StringHelper.FromInt32(quietZone)));
			int errorCorrectionRate = this._ErrorCorrectionRate;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "ErrorCorrectionRate", StringHelper.FromInt32(errorCorrectionRate)));
			bool aztecRune = this._AztecRune;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "AztecRune", StringHelper.FromBoolean(aztecRune)));
			int aztecRuneValue = this._AztecRuneValue;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "AztecRuneValue", StringHelper.FromInt32(aztecRuneValue)));
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000146CC File Offset: 0x00013ACC
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SymbolModel")
				{
					AztecBarcodeSymbolModel symbolModel = StringHelper.ToEnum<AztecBarcodeSymbolModel>(keyValuePair.Value);
					this._symbolModel = symbolModel;
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "QuietZone")
				{
					this.QuietZone = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "ErrorCorrectionRate")
				{
					this.ErrorCorrectionRate = StringHelper.ToInt32(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "AztecRune")
				{
					bool aztecRune = StringHelper.ToBoolean(keyValuePair.Value);
					this._AztecRune = aztecRune;
				}
				else if (keyValuePair.Key == "AztecRuneValue")
				{
					this.AztecRuneValue = StringHelper.ToInt32(keyValuePair.Value);
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00008B34 File Offset: 0x00007F34
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00008B48 File Offset: 0x00007F48
		[DefaultValue(AztecBarcodeSymbolModel.AutoSize)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Description("Aztec symbol model")]
		[LEADPropertyOrder(2)]
		[DisplayName("\t\t\tSymbol model")]
		[Category("\t\tData")]
		public AztecBarcodeSymbolModel SymbolModel
		{
			get
			{
				return this._symbolModel;
			}
			set
			{
				this._symbolModel = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00008B5C File Offset: 0x00007F5C
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x00008B70 File Offset: 0x00007F70
		[DefaultValue(10)]
		[Description("Size of the module. If the value is too small, a minimum of 1 pixels will be used. Must be a value greater than or equal to 1 and less than or equal to 100")]
		[Category("\tSize")]
		[DisplayName("XModule")]
		public int XModule
		{
			get
			{
				return this._xModule;
			}
			set
			{
				if (value - 1 <= 99)
				{
					this._xModule = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 1 and less than or equal to 100");
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00008BA4 File Offset: 0x00007FA4
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00008BB8 File Offset: 0x00007FB8
		[Description("Number of pixels on each side of QuietZone. Must be a value greater than or equal to 0 and less than or equal to 100")]
		[DisplayName("QuietZone")]
		[DefaultValue(10)]
		[Category("\tAztec Code Options")]
		public int QuietZone
		{
			get
			{
				return this._QuietZone;
			}
			set
			{
				if (value <= 100)
				{
					this._QuietZone = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 100");
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00008BEC File Offset: 0x00007FEC
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x00008C00 File Offset: 0x00008000
		[DisplayName("ErrorCorrectionRate")]
		[Category("\tAztec Code Options")]
		[DefaultValue(23)]
		[Description("Percentage of codewords used as error detection and correction codewords. Must be a value greater than or equal to 5 and less than or equal to 95")]
		public int ErrorCorrectionRate
		{
			get
			{
				return this._ErrorCorrectionRate;
			}
			set
			{
				if (value - 5 <= 90)
				{
					this._ErrorCorrectionRate = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 5 and less than or equal to 95");
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x00008C34 File Offset: 0x00008034
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x00008C48 File Offset: 0x00008048
		[Category("\tAztec Code Options")]
		[Description("Set the L_L_BarCodeWrite to write Aztec Rune")]
		[DisplayName("AztecRune")]
		[DefaultValue(false)]
		public bool AztecRune
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._AztecRune;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._AztecRune = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x00008C5C File Offset: 0x0000805C
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00008C70 File Offset: 0x00008070
		[DisplayName("AztecRuneValue")]
		[Category("\tAztec Code Options")]
		[Description("The Value used in AztecRune. Must be a value greater than or equal to 0 and less than or equal to 255")]
		[DefaultValue(0)]
		public int AztecRuneValue
		{
			get
			{
				return this._AztecRuneValue;
			}
			set
			{
				if (value <= 255)
				{
					this._AztecRuneValue = value;
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "Must be a value greater than or equal to 0 and less than or equal to 255");
			}
		}

		// Token: 0x0400069B RID: 1691
		private AztecBarcodeSymbolModel _symbolModel = AztecBarcodeSymbolModel.AutoSize;

		// Token: 0x0400069C RID: 1692
		private int _xModule = 10;

		// Token: 0x0400069D RID: 1693
		private int _QuietZone = 10;

		// Token: 0x0400069E RID: 1694
		private int _ErrorCorrectionRate = 23;

		// Token: 0x0400069F RID: 1695
		private bool _AztecRune = false;

		// Token: 0x040006A0 RID: 1696
		private int _AztecRuneValue = 0;
	}
}
