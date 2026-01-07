using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200020E RID: 526
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public abstract class BarcodeReadOptions : BarcodeOptions
	{
		// Token: 0x060003A6 RID: 934 RVA: 0x0000F4C0 File Offset: 0x0000E8C0
		protected BarcodeReadOptions()
		{
			RasterColor foreColor = RasterColor.FromKnownColor((RasterKnownColor)4278190080U);
			this._foreColor = foreColor;
			RasterColor backColor = RasterColor.FromKnownColor((RasterKnownColor)4294967295U);
			this._backColor = backColor;
			base..ctor();
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060003A7 RID: 935
		[Browsable(false)]
		public abstract string FriendlyName { get; }

		// Token: 0x060003A8 RID: 936 RVA: 0x0000F73C File Offset: 0x0000EB3C
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			BarcodeReadOptions barcodeReadOptions = options as BarcodeReadOptions;
			if (barcodeReadOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			barcodeReadOptions._foreColor = this._foreColor;
			barcodeReadOptions._backColor = this._backColor;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000F528 File Offset: 0x0000E928
		public void Load(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.LoadReadOptionsArray(new BarcodeReadOptions[]
			{
				this
			}, null, stream);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000F4F4 File Offset: 0x0000E8F4
		public void Load(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.LoadReadOptionsArray(new BarcodeReadOptions[]
			{
				this
			}, fileName, null);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000F58C File Offset: 0x0000E98C
		public void Save(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.SaveReadOptionsArray(new BarcodeReadOptions[]
			{
				this
			}, null, stream);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000F558 File Offset: 0x0000E958
		public void Save(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.SaveReadOptionsArray(new BarcodeReadOptions[]
			{
				this
			}, fileName, null);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000F5BC File Offset: 0x0000E9BC
		internal void WriteXml(XmlDocument document, XmlElement element)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			XmlElement xmlElement = document.CreateElement(BarcodeReadOptions._valuesXmlName);
			RasterColor foreColor = this._foreColor;
			xmlElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "ForeColor", StringHelper.FromRasterColor(foreColor)));
			RasterColor backColor = this._backColor;
			xmlElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeReadOptions._valueXmlName, "BackColor", StringHelper.FromRasterColor(backColor)));
			this.WriteXmlValues(document, xmlElement);
			element.AppendChild(xmlElement);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000F674 File Offset: 0x0000EA74
		internal void ReadXml(XPathNavigator navigator)
		{
			if (navigator == null)
			{
				throw new ArgumentNullException("navigator");
			}
			IList<KeyValuePair<string, string>> list = XmlHelper.ReadValues(navigator, BarcodeReadOptions._valuesXmlName, BarcodeReadOptions._valueXmlName);
			foreach (KeyValuePair<string, string> keyValuePair in list)
			{
				if (keyValuePair.Key == "ForeColor")
				{
					RasterColor foreColor = StringHelper.ToRasterColor(keyValuePair.Value);
					this._foreColor = foreColor;
				}
				else if (keyValuePair.Key == "BackColor")
				{
					RasterColor backColor = StringHelper.ToRasterColor(keyValuePair.Value);
					this._backColor = backColor;
				}
			}
			this.ReadXmlValues(navigator, list);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0000F654 File Offset: 0x0000EA54
		internal virtual void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000F664 File Offset: 0x0000EA64
		internal virtual void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00006DF4 File Offset: 0x000061F4
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00006E0C File Offset: 0x0000620C
		[Category("\t\t\t\tColors")]
		[LEADPropertyOrder(1)]
		[DisplayName("Fore color")]
		[Description("Foreground (bar) color to use when searching for barcodes")]
		[TypeConverter(typeof(LEADRasterColorConverter))]
		public RasterColor ForeColor
		{
			get
			{
				return this._foreColor;
			}
			set
			{
				this._foreColor = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00006E20 File Offset: 0x00006220
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00006E38 File Offset: 0x00006238
		[LEADPropertyOrder(2)]
		[Description("Background (space) color to use when searching for barcodes")]
		[DisplayName("Background color")]
		[Category("\t\t\t\tColors")]
		[TypeConverter(typeof(LEADRasterColorConverter))]
		public RasterColor BackColor
		{
			get
			{
				return this._backColor;
			}
			set
			{
				this._backColor = value;
			}
		}

		// Token: 0x0400061C RID: 1564
		internal static readonly string _valuesXmlName = "Values";

		// Token: 0x0400061D RID: 1565
		internal static readonly string _valueXmlName = "Value";

		// Token: 0x0400061E RID: 1566
		private RasterColor _foreColor;

		// Token: 0x0400061F RID: 1567
		private RasterColor _backColor;
	}
}
