using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200022D RID: 557
	[Serializable]
	public class MicroQRBarcodeWriteOptions : BarcodeWriteOptions
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00008FB8 File Offset: 0x000083B8
		public override string FriendlyName
		{
			get
			{
				return "MicroQR";
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00008FCC File Offset: 0x000083CC
		public override BarcodeSymbology[] GetSupportedSymbologies()
		{
			return new BarcodeSymbology[]
			{
				BarcodeSymbology.MicroQR
			};
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001495C File Offset: 0x00013D5C
		public override object Clone()
		{
			MicroQRBarcodeWriteOptions microQRBarcodeWriteOptions = new MicroQRBarcodeWriteOptions();
			this.CopyTo(microQRBarcodeWriteOptions);
			return microQRBarcodeWriteOptions;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00014978 File Offset: 0x00013D78
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			MicroQRBarcodeWriteOptions microQRBarcodeWriteOptions = options as MicroQRBarcodeWriteOptions;
			if (microQRBarcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			base.CopyTo(options);
			microQRBarcodeWriteOptions._symbolModel = this._symbolModel;
			microQRBarcodeWriteOptions._xModule = this._xModule;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000149C8 File Offset: 0x00013DC8
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			int xModule = this._xModule;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "XModule", StringHelper.FromInt32(xModule)));
			MicroQRBarcodeSymbolModel symbolModel = this._symbolModel;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "SymbolModel", StringHelper.FromEnum(symbolModel)));
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00014A24 File Offset: 0x00013E24
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SymbolModel")
				{
					MicroQRBarcodeSymbolModel symbolModel = StringHelper.ToEnum<MicroQRBarcodeSymbolModel>(keyValuePair.Value);
					this._symbolModel = symbolModel;
				}
				else if (keyValuePair.Key == "XModule")
				{
					this.XModule = StringHelper.ToInt32(keyValuePair.Value);
				}
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00008FE8 File Offset: 0x000083E8
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00008FFC File Offset: 0x000083FC
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[DisplayName("\t\t\tSymbol model")]
		[Category("\t\tData")]
		[DefaultValue(MicroQRBarcodeSymbolModel.AutoSize)]
		[Description("MicroQR symbol model")]
		[LEADPropertyOrder(2)]
		public MicroQRBarcodeSymbolModel SymbolModel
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

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00009010 File Offset: 0x00008410
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00009024 File Offset: 0x00008424
		[Category("\tSize")]
		[DefaultValue(10)]
		[Description("Size of the module. If the value is too small, a minimum of 1 pixels will be used. Must be a value greater than or equal to 1 and less than or equal to 100")]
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

		// Token: 0x040006A9 RID: 1705
		private MicroQRBarcodeSymbolModel _symbolModel = MicroQRBarcodeSymbolModel.AutoSize;

		// Token: 0x040006AA RID: 1706
		private int _xModule = 10;
	}
}
