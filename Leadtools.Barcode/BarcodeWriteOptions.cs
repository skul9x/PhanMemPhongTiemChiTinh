using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000210 RID: 528
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public abstract class BarcodeWriteOptions : BarcodeOptions
	{
		// Token: 0x060003C7 RID: 967 RVA: 0x0000F790 File Offset: 0x0000EB90
		protected BarcodeWriteOptions()
		{
			RasterColor foreColor = RasterColor.FromKnownColor((RasterKnownColor)4278190080U);
			this._foreColor = foreColor;
			RasterColor backColor = RasterColor.FromKnownColor((RasterKnownColor)4294967295U);
			this._backColor = backColor;
			base..ctor();
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060003C8 RID: 968
		[Browsable(false)]
		public abstract string FriendlyName { get; }

		// Token: 0x060003C9 RID: 969 RVA: 0x0000FA0C File Offset: 0x0000EE0C
		public override void CopyTo(BarcodeOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			BarcodeWriteOptions barcodeWriteOptions = options as BarcodeWriteOptions;
			if (barcodeWriteOptions == null)
			{
				throw new InvalidOperationException("Invalid options type");
			}
			barcodeWriteOptions._foreColor = this._foreColor;
			barcodeWriteOptions._backColor = this._backColor;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000F7F8 File Offset: 0x0000EBF8
		public void Load(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.LoadWriteOptionsArray(new BarcodeWriteOptions[]
			{
				this
			}, null, stream);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000F7C4 File Offset: 0x0000EBC4
		public void Load(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.LoadWriteOptionsArray(new BarcodeWriteOptions[]
			{
				this
			}, fileName, null);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000F85C File Offset: 0x0000EC5C
		public void Save(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.SaveWriteOptionsArray(new BarcodeWriteOptions[]
			{
				this
			}, null, stream);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000F828 File Offset: 0x0000EC28
		public void Save(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.SaveWriteOptionsArray(new BarcodeWriteOptions[]
			{
				this
			}, fileName, null);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000F88C File Offset: 0x0000EC8C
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
			XmlElement xmlElement = document.CreateElement(BarcodeWriteOptions._valuesXmlName);
			RasterColor foreColor = this._foreColor;
			xmlElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "ForeColor", StringHelper.FromRasterColor(foreColor)));
			RasterColor backColor = this._backColor;
			xmlElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeWriteOptions._valueXmlName, "BackColor", StringHelper.FromRasterColor(backColor)));
			this.WriteXmlValues(document, xmlElement);
			element.AppendChild(xmlElement);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000F944 File Offset: 0x0000ED44
		internal void ReadXml(XPathNavigator navigator)
		{
			if (navigator == null)
			{
				throw new ArgumentNullException("navigator");
			}
			IList<KeyValuePair<string, string>> list = XmlHelper.ReadValues(navigator, BarcodeWriteOptions._valuesXmlName, BarcodeWriteOptions._valueXmlName);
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

		// Token: 0x060003D0 RID: 976 RVA: 0x0000F924 File Offset: 0x0000ED24
		internal virtual void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000F934 File Offset: 0x0000ED34
		internal virtual void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00006F68 File Offset: 0x00006368
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00006F80 File Offset: 0x00006380
		[DisplayName("Fore color")]
		[Category("\t\t\t\tColors")]
		[Description("Foreground (bar) color to use when writing the barcode")]
		[LEADPropertyOrder(1)]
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00006F94 File Offset: 0x00006394
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00006FAC File Offset: 0x000063AC
		[TypeConverter(typeof(LEADRasterColorConverter))]
		[Category("\t\t\t\tColors")]
		[Description("Background (space) color to use when writing the barcode")]
		[DisplayName("Background color")]
		[LEADPropertyOrder(2)]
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

		// Token: 0x04000625 RID: 1573
		internal static readonly string _valuesXmlName = "Values";

		// Token: 0x04000626 RID: 1574
		internal static readonly string _valueXmlName = "Value";

		// Token: 0x04000627 RID: 1575
		private RasterColor _foreColor;

		// Token: 0x04000628 RID: 1576
		private RasterColor _backColor;
	}
}
