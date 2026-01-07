using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Leadtools.Forms.Internal;

namespace Leadtools.Barcode
{
	// Token: 0x02000231 RID: 561
	internal static class BarcodeSerializer
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x0000FA60 File Offset: 0x0000EE60
		private static XmlTextWriter GetXmlTextWriter(string fileName, Stream stream)
		{
			return (!(fileName != null)) ? new XmlTextWriter(stream, Encoding.Unicode) : new XmlTextWriter(fileName, Encoding.Unicode);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0000FA90 File Offset: 0x0000EE90
		private static XmlTextReader GetXmlTextReader(string fileName, Stream stream)
		{
			return (!(fileName != null)) ? new XmlTextReader(stream) : new XmlTextReader(fileName);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0000FAB4 File Offset: 0x0000EEB4
		private static void PrepareXmlTextWriter(XmlTextWriter writer)
		{
			writer.Indentation = 2;
			writer.Formatting = Formatting.Indented;
			writer.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-16\" standalone=\"yes\"");
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0000FAE0 File Offset: 0x0000EEE0
		public static void SaveData(BarcodeData[] data, string fileName, Stream stream)
		{
			XmlTextWriter xmlTextWriter;
			if (fileName != null)
			{
				xmlTextWriter = new XmlTextWriter(fileName, Encoding.Unicode);
			}
			else
			{
				xmlTextWriter = new XmlTextWriter(stream, Encoding.Unicode);
			}
			XmlTextWriter xmlTextWriter2 = xmlTextWriter;
			try
			{
				BarcodeSerializer.PrepareXmlTextWriter(xmlTextWriter);
				XmlDocument xmlDocument = new XmlDocument();
				XmlElement xmlElement = xmlDocument.CreateElement("Data");
				xmlDocument.AppendChild(xmlElement);
				if (data != null)
				{
					foreach (BarcodeData barcodeData in data)
					{
						if (barcodeData != null)
						{
							XmlElement xmlElement2 = xmlDocument.CreateElement("BarcodeData");
							xmlElement2.Attributes.Append(XmlHelper.CreateAttribute(xmlDocument, "Type", barcodeData.GetType().Name));
							xmlElement.AppendChild(xmlElement2);
							barcodeData.WriteXml(xmlDocument, xmlElement2);
						}
					}
				}
				xmlDocument.WriteTo(xmlTextWriter2);
				if (stream != null)
				{
					xmlTextWriter2.Flush();
				}
			}
			finally
			{
				BarcodeHelper.Dispose(xmlTextWriter2);
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0000FBCC File Offset: 0x0000EFCC
		public static BarcodeData[] LoadData(string fileName, Stream stream)
		{
			XPathNodeIterator xpathNodeIterator = ((!(fileName != null)) ? new XPathDocument(stream) : new XPathDocument(fileName)).CreateNavigator().Select("//Data/BarcodeData");
			List<BarcodeData> list = new List<BarcodeData>();
			if (xpathNodeIterator.MoveNext())
			{
				do
				{
					XPathNavigator xpathNavigator = xpathNodeIterator.Current;
					string attribute = xpathNavigator.GetAttribute("Type", xpathNavigator.NamespaceURI);
					BarcodeData barcodeData = Activator.CreateInstance(Type.GetType("Leadtools.Barcode." + attribute)) as BarcodeData;
					barcodeData.ReadXml(xpathNavigator);
					list.Add(barcodeData);
				}
				while (xpathNodeIterator.MoveNext());
			}
			return list.ToArray();
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0000FC60 File Offset: 0x0000F060
		public static void SaveReadOptions(BarcodeReadOptions options, string fileName, Stream stream)
		{
			BarcodeSerializer.SaveReadOptionsArray(new BarcodeReadOptions[]
			{
				options
			}, fileName, stream);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0000FC80 File Offset: 0x0000F080
		public static void LoadReadOptions(BarcodeReadOptions options, string fileName, Stream stream)
		{
			BarcodeSerializer.LoadReadOptionsArray(new BarcodeReadOptions[]
			{
				options
			}, fileName, stream);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0000FCA0 File Offset: 0x0000F0A0
		public static void SaveReadOptionsArray(BarcodeReadOptions[] options, string fileName, Stream stream)
		{
			XmlTextWriter xmlTextWriter;
			if (fileName != null)
			{
				xmlTextWriter = new XmlTextWriter(fileName, Encoding.Unicode);
			}
			else
			{
				xmlTextWriter = new XmlTextWriter(stream, Encoding.Unicode);
			}
			XmlTextWriter xmlTextWriter2 = xmlTextWriter;
			try
			{
				BarcodeSerializer.PrepareXmlTextWriter(xmlTextWriter);
				XmlDocument xmlDocument = new XmlDocument();
				XmlElement xmlElement = xmlDocument.CreateElement("ReadOptions");
				xmlDocument.AppendChild(xmlElement);
				if (options != null)
				{
					foreach (BarcodeReadOptions barcodeReadOptions in options)
					{
						if (barcodeReadOptions != null)
						{
							XmlElement xmlElement2 = xmlDocument.CreateElement("Options");
							xmlElement2.Attributes.Append(XmlHelper.CreateAttribute(xmlDocument, "Type", barcodeReadOptions.GetType().Name));
							xmlElement.AppendChild(xmlElement2);
							barcodeReadOptions.WriteXml(xmlDocument, xmlElement2);
						}
					}
				}
				xmlDocument.WriteTo(xmlTextWriter2);
				if (stream != null)
				{
					xmlTextWriter2.Flush();
				}
			}
			finally
			{
				BarcodeHelper.Dispose(xmlTextWriter2);
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0000FD8C File Offset: 0x0000F18C
		public static void LoadReadOptionsArray(BarcodeReadOptions[] options, string fileName, Stream stream)
		{
			XPathNavigator xpathNavigator = ((!(fileName != null)) ? new XPathDocument(stream) : new XPathDocument(fileName)).CreateNavigator();
			if (options != null)
			{
				int num = 0;
				if (0 < options.Length)
				{
					do
					{
						BarcodeReadOptions barcodeReadOptions = options[num];
						if (barcodeReadOptions != null)
						{
							object[] args = new object[]
							{
								barcodeReadOptions.GetType().Name
							};
							XPathNavigator xpathNavigator2 = xpathNavigator.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "//ReadOptions/Options[@Type='{0}']", args));
							if (xpathNavigator2 != null)
							{
								barcodeReadOptions.ReadXml(xpathNavigator2);
							}
						}
						num++;
					}
					while (num < options.Length);
				}
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0000FE08 File Offset: 0x0000F208
		public static void SaveWriteOptions(BarcodeWriteOptions options, string fileName, Stream stream)
		{
			BarcodeSerializer.SaveWriteOptionsArray(new BarcodeWriteOptions[]
			{
				options
			}, fileName, stream);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0000FE28 File Offset: 0x0000F228
		public static void LoadWriteOptions(BarcodeWriteOptions options, string fileName, Stream stream)
		{
			BarcodeSerializer.LoadWriteOptionsArray(new BarcodeWriteOptions[]
			{
				options
			}, fileName, stream);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0000FE48 File Offset: 0x0000F248
		public static void SaveWriteOptionsArray(BarcodeWriteOptions[] options, string fileName, Stream stream)
		{
			XmlTextWriter xmlTextWriter;
			if (fileName != null)
			{
				xmlTextWriter = new XmlTextWriter(fileName, Encoding.Unicode);
			}
			else
			{
				xmlTextWriter = new XmlTextWriter(stream, Encoding.Unicode);
			}
			XmlTextWriter xmlTextWriter2 = xmlTextWriter;
			try
			{
				BarcodeSerializer.PrepareXmlTextWriter(xmlTextWriter);
				XmlDocument xmlDocument = new XmlDocument();
				XmlElement xmlElement = xmlDocument.CreateElement("WriteOptions");
				xmlDocument.AppendChild(xmlElement);
				if (options != null)
				{
					foreach (BarcodeWriteOptions barcodeWriteOptions in options)
					{
						if (barcodeWriteOptions != null)
						{
							XmlElement xmlElement2 = xmlDocument.CreateElement("Options");
							xmlElement2.Attributes.Append(XmlHelper.CreateAttribute(xmlDocument, "Type", barcodeWriteOptions.GetType().Name));
							xmlElement.AppendChild(xmlElement2);
							barcodeWriteOptions.WriteXml(xmlDocument, xmlElement2);
						}
					}
				}
				xmlDocument.WriteTo(xmlTextWriter2);
				if (stream != null)
				{
					xmlTextWriter2.Flush();
				}
			}
			finally
			{
				BarcodeHelper.Dispose(xmlTextWriter2);
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0000FF34 File Offset: 0x0000F334
		public static void LoadWriteOptionsArray(BarcodeWriteOptions[] options, string fileName, Stream stream)
		{
			XPathNavigator xpathNavigator = ((!(fileName != null)) ? new XPathDocument(stream) : new XPathDocument(fileName)).CreateNavigator();
			if (options != null)
			{
				int num = 0;
				if (0 < options.Length)
				{
					do
					{
						BarcodeWriteOptions barcodeWriteOptions = options[num];
						if (barcodeWriteOptions != null)
						{
							object[] args = new object[]
							{
								barcodeWriteOptions.GetType().Name
							};
							XPathNavigator xpathNavigator2 = xpathNavigator.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "//WriteOptions/Options[@Type='{0}']", args));
							if (xpathNavigator2 != null)
							{
								barcodeWriteOptions.ReadXml(xpathNavigator2);
							}
						}
						num++;
					}
					while (num < options.Length);
				}
			}
		}
	}
}
