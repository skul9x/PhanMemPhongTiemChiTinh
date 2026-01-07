using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Leadtools.Forms;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x0200020C RID: 524
	[TypeConverter(typeof(LEADPropertySorter))]
	[Serializable]
	public class BarcodeData : ICloneable
	{
		// Token: 0x06000384 RID: 900 RVA: 0x000098C4 File Offset: 0x00008CC4
		public static BarcodeData CreateDefaultBarcodeData(BarcodeSymbology symbology)
		{
			return BarcodeHelper.CreateDefaultBarcodeData(symbology);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000098D8 File Offset: 0x00008CD8
		public static Type GetBarcodeDataType(BarcodeSymbology symbology)
		{
			return BarcodeHelper.GetBarcodeDataType(symbology);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00009C44 File Offset: 0x00009044
		public BarcodeData(BarcodeSymbology symbology, string value)
		{
			this._symbology = symbology;
			this._bounds = LogicalRectangle.Empty;
			this._rotationAngle = 0;
			this._tag = null;
			base..ctor();
			if (value == null)
			{
				this._data = null;
			}
			else
			{
				this._data = Encoding.ASCII.GetBytes(value);
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00009C20 File Offset: 0x00009020
		public BarcodeData(BarcodeSymbology symbology, byte[] data)
		{
			this._symbology = symbology;
			this._data = data;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000098EC File Offset: 0x00008CEC
		public BarcodeData()
		{
			this._symbology = BarcodeSymbology.Unknown;
			this._bounds = LogicalRectangle.Empty;
			this._rotationAngle = 0;
			this._data = null;
			this._tag = null;
			base..ctor();
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00009C9C File Offset: 0x0000909C
		public virtual object Clone()
		{
			BarcodeData barcodeData = new BarcodeData();
			this.CopyTo(barcodeData);
			return barcodeData;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00009CB8 File Offset: 0x000090B8
		protected virtual void CopyTo(BarcodeData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			data._symbology = this._symbology;
			data._bounds = this._bounds;
			data._rotationAngle = this._rotationAngle;
			byte[] data2 = this._data;
			byte[] data3;
			if (data2 != null)
			{
				data3 = (data2.Clone() as byte[]);
			}
			else
			{
				data3 = null;
			}
			data._data = data3;
			data._tag = this._tag;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00009954 File Offset: 0x00008D54
		public static void Save(Stream stream, BarcodeData[] data)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			BarcodeSerializer.SaveData(data, null, stream);
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00009928 File Offset: 0x00008D28
		public static void Save(string fileName, BarcodeData[] data)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			BarcodeSerializer.SaveData(data, fileName, null);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000099A0 File Offset: 0x00008DA0
		public static BarcodeData[] Load(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			return BarcodeSerializer.LoadData(null, stream);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00009978 File Offset: 0x00008D78
		public static BarcodeData[] Load(string fileName)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			return BarcodeSerializer.LoadData(fileName, null);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x000099C4 File Offset: 0x00008DC4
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
			XmlElement xmlElement = document.CreateElement(BarcodeData._valuesXmlName);
			xmlElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "Symbology", StringHelper.FromEnum(this.Symbology)));
			LogicalRectangle bounds = this.Bounds;
			xmlElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "Bounds", StringHelper.FromLogicalRectangle(bounds)));
			string text = BarcodeHelper.SerializeObject(this._tag);
			if (text != null)
			{
				xmlElement.AppendChild(XmlHelper.CreateValueElement(document, BarcodeData._valueXmlName, "Tag", text));
			}
			this.WriteXmlValues(document, xmlElement);
			element.AppendChild(xmlElement);
			byte[] data = this.GetData();
			string text2;
			if (data != null)
			{
				int num = data.Length;
				if (num > 0)
				{
					text2 = Convert.ToBase64String(data, 0, num, Base64FormattingOptions.InsertLineBreaks);
					goto IL_DB;
				}
			}
			text2 = string.Empty;
			IL_DB:
			XmlElement xmlElement2 = document.CreateElement(BarcodeData._dataXmlName);
			XmlText newChild = document.CreateTextNode(text2);
			xmlElement2.AppendChild(newChild);
			element.AppendChild(xmlElement2);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00009AD4 File Offset: 0x00008ED4
		internal void ReadXml(XPathNavigator navigator)
		{
			if (navigator == null)
			{
				throw new ArgumentNullException("navigator");
			}
			IList<KeyValuePair<string, string>> list = XmlHelper.ReadValues(navigator, BarcodeData._valuesXmlName, BarcodeData._valueXmlName);
			foreach (KeyValuePair<string, string> keyValuePair in list)
			{
				if (keyValuePair.Key == "Symbology")
				{
					this.Symbology = StringHelper.ToEnum<BarcodeSymbology>(keyValuePair.Value);
				}
				else if (keyValuePair.Key == "Bounds")
				{
					LogicalRectangle bounds = StringHelper.ToLogicalRectangle(keyValuePair.Value);
					this.Bounds = bounds;
				}
				else if (keyValuePair.Key == "Tag")
				{
					object tag = BarcodeHelper.DeserializeObject(keyValuePair.Value);
					this._tag = tag;
				}
			}
			if (navigator.SelectSingleNode(BarcodeData._dataXmlName) != null)
			{
				string text = navigator.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					byte[] data = Convert.FromBase64String(text);
					this.SetData(data);
				}
				else
				{
					this.SetData(null);
				}
			}
			this.ReadXmlValues(navigator, list);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00009C00 File Offset: 0x00009000
		internal virtual void WriteXmlValues(XmlDocument document, XmlElement valuesElement)
		{
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00009C10 File Offset: 0x00009010
		internal virtual void ReadXmlValues(XPathNavigator navigator, IList<KeyValuePair<string, string>> values)
		{
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00006CD4 File Offset: 0x000060D4
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00006CE8 File Offset: 0x000060E8
		[Browsable(false)]
		public virtual BarcodeSymbology Symbology
		{
			get
			{
				return this._symbology;
			}
			set
			{
				this._symbology = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00006CFC File Offset: 0x000060FC
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00006D14 File Offset: 0x00006114
		[Description("Bounds (location) of the barcode in the image")]
		[TypeConverter(typeof(LEADLogicalRectangleConverter))]
		[Category("\tBounds")]
		[DisplayName("Bounds")]
		public virtual LogicalRectangle Bounds
		{
			get
			{
				return this._bounds;
			}
			set
			{
				this._bounds = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00006D28 File Offset: 0x00006128
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00006D3C File Offset: 0x0000613C
		[Browsable(false)]
		public virtual int RotationAngle
		{
			get
			{
				return this._rotationAngle;
			}
			set
			{
				this._rotationAngle = value;
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00006D50 File Offset: 0x00006150
		public virtual byte[] GetData()
		{
			return this._data;
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00006D64 File Offset: 0x00006164
		public virtual void SetData(byte[] data)
		{
			this._data = data;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00009D2C File Offset: 0x0000912C
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00009D54 File Offset: 0x00009154
		[Description("Data as an ASCII string value")]
		[LEADPropertyOrder(1)]
		[Category("\t\tData")]
		[DisplayName("\t\t\t\tValue")]
		public virtual string Value
		{
			get
			{
				byte[] data = this._data;
				return (data == null) ? null : Encoding.ASCII.GetString(data);
			}
			set
			{
				if (value == null)
				{
					this._data = null;
				}
				else
				{
					this._data = Encoding.ASCII.GetBytes(value);
				}
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00006D78 File Offset: 0x00006178
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00006D8C File Offset: 0x0000618C
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00006DA0 File Offset: 0x000061A0
		[XmlIgnore]
		[Browsable(false)]
		public object Tag
		{
			get
			{
				return this._tag;
			}
			set
			{
				this._tag = value;
			}
		}

		// Token: 0x04000614 RID: 1556
		internal static readonly string _valuesXmlName = "Values";

		// Token: 0x04000615 RID: 1557
		internal static readonly string _valueXmlName = "Value";

		// Token: 0x04000616 RID: 1558
		internal static readonly string _dataXmlName = "Data";

		// Token: 0x04000617 RID: 1559
		private BarcodeSymbology _symbology;

		// Token: 0x04000618 RID: 1560
		private LogicalRectangle _bounds;

		// Token: 0x04000619 RID: 1561
		private int _rotationAngle;

		// Token: 0x0400061A RID: 1562
		private byte[] _data;

		// Token: 0x0400061B RID: 1563
		private object _tag;
	}
}
