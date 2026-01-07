using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000225 RID: 549
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public class QRBarcodeData : BarcodeData
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x00013968 File Offset: 0x00012D68
		public QRBarcodeData() : base(BarcodeSymbology.QR, "DATA")
		{
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x00008A6C File Offset: 0x00007E6C
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x00008A80 File Offset: 0x00007E80
		[Browsable(false)]
		public override BarcodeSymbology Symbology
		{
			get
			{
				return base.Symbology;
			}
			set
			{
				if (value != BarcodeSymbology.QR)
				{
					throw new ArgumentException("Symbology must be of type 'QR'", "value");
				}
				base.Symbology = BarcodeSymbology.QR;
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001398C File Offset: 0x00012D8C
		public override object Clone()
		{
			QRBarcodeData qrbarcodeData = new QRBarcodeData();
			base.CopyTo(qrbarcodeData);
			qrbarcodeData._symbolModel = this._symbolModel;
			return qrbarcodeData;
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x000139B4 File Offset: 0x00012DB4
		internal override void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
			QRBarcodeSymbolModel symbolModel = this._symbolModel;
			valuesElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "SymbolModel", StringHelper.FromEnum(symbolModel)));
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000139EC File Offset: 0x00012DEC
		internal override void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
			foreach (KeyValuePair<string, string> keyValuePair in values)
			{
				if (keyValuePair.Key == "SymbolModel")
				{
					QRBarcodeSymbolModel symbolModel = StringHelper.ToEnum<QRBarcodeSymbolModel>(keyValuePair.Value);
					this._symbolModel = symbolModel;
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00008AAC File Offset: 0x00007EAC
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x00008AC0 File Offset: 0x00007EC0
		[LEADPropertyOrder(2)]
		[TypeConverter(typeof(LEADEnumDescConverter))]
		[Category("\t\tData")]
		[Description("QR symbol model")]
		[DisplayName("\t\t\tSymbol model")]
		[DefaultValue(QRBarcodeSymbolModel.Model2AutoSize)]
		public QRBarcodeSymbolModel SymbolModel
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

		// Token: 0x0400069A RID: 1690
		private QRBarcodeSymbolModel _symbolModel = QRBarcodeSymbolModel.Model2AutoSize;
	}
}
