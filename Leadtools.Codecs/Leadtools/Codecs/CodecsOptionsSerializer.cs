using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace Leadtools.Codecs
{
	// Token: 0x0200021B RID: 539
	internal static class CodecsOptionsSerializer
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x00021954 File Offset: 0x00020D54
		public static void Save(string fileName, Stream stream, CodecsOptions options)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("leadtools_raster_codecs");
			xmlDocument.AppendChild(xmlElement);
			CodecsOptionsSerializer.SaveOptions(xmlElement, options);
			XmlTextWriter xmlTextWriter = CodecsOptionsSerializer.CreateWriter(fileName, stream);
			try
			{
				xmlDocument.WriteTo(xmlTextWriter);
			}
			finally
			{
				xmlTextWriter.Flush();
				if (fileName != null)
				{
					xmlTextWriter.Close();
				}
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000219C8 File Offset: 0x00020DC8
		private static XmlTextWriter CreateWriter(string fileName, Stream stream)
		{
			XmlTextWriter xmlTextWriter;
			if (fileName != null)
			{
				xmlTextWriter = new XmlTextWriter(fileName, Encoding.UTF8);
			}
			else
			{
				xmlTextWriter = new XmlTextWriter(stream, Encoding.UTF8);
			}
			xmlTextWriter.Indentation = 2;
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"");
			return xmlTextWriter;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00021A18 File Offset: 0x00020E18
		private static void SaveOptions(XmlElement rootElement, CodecsOptions options)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			options.WriteXml(dictionary);
			XmlDocument ownerDocument = rootElement.OwnerDocument;
			XmlElement xmlElement = ownerDocument.CreateElement("options");
			Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					KeyValuePair<string, string> keyValuePair = enumerator.Current;
					XmlElement xmlElement2 = ownerDocument.CreateElement("option");
					XmlAttribute xmlAttribute = ownerDocument.CreateAttribute(keyValuePair.Key);
					xmlAttribute.Value = keyValuePair.Value;
					xmlElement2.Attributes.Append(xmlAttribute);
					xmlElement.AppendChild(xmlElement2);
				}
				while (enumerator.MoveNext());
			}
			rootElement.AppendChild(xmlElement);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00021AB0 File Offset: 0x00020EB0
		private static object GetOption(Dictionary<string, string> dic, string key)
		{
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object result = dic[key];
				dic.Remove(key);
				return result;
			}
			return null;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00022010 File Offset: 0x00021410
		public static void WriteOption(Dictionary<string, string> dic, string key, int[] value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num;
			if (value != null)
			{
				num = value.Length;
			}
			else
			{
				num = 0;
			}
			int num2 = 0;
			if (0 < num)
			{
				int num3 = num - 1;
				do
				{
					stringBuilder.Append(value[num2]);
					if (num2 != num3)
					{
						stringBuilder.Append(",");
					}
					num2++;
				}
				while (num2 < num);
			}
			dic.Add(key, stringBuilder.ToString());
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00021FA8 File Offset: 0x000213A8
		public static void WriteOption(Dictionary<string, string> dic, string key, long value)
		{
			long num = value;
			dic.Add(key, num.ToString());
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00021F30 File Offset: 0x00021330
		public static void WriteOption(Dictionary<string, string> dic, string key, double value)
		{
			double num = value;
			dic.Add(key, num.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00021EB8 File Offset: 0x000212B8
		public static void WriteOption(Dictionary<string, string> dic, string key, float value)
		{
			float num = value;
			dic.Add(key, num.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00021E0C File Offset: 0x0002120C
		public static void WriteOption(Dictionary<string, string> dic, string key, RasterColor value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("#{0:X2}", value.R);
			stringBuilder.AppendFormat("{0:X2}", value.G);
			stringBuilder.AppendFormat("{0:X2}", value.B);
			dic.Add(key, stringBuilder.ToString());
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00021CFC File Offset: 0x000210FC
		public static void WriteOption(Dictionary<string, string> dic, string key, LeadRect value)
		{
			dic.Add(key, string.Format("{0},{1},{2},{3}", new object[]
			{
				value.X,
				value.Y,
				value.Width,
				value.Height
			}));
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00021C40 File Offset: 0x00021040
		public static void WriteOption(Dictionary<string, string> dic, string key, LeadSize value)
		{
			dic.Add(key, string.Format("{0},{1}", value.Width, value.Height));
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00021BD8 File Offset: 0x00020FD8
		public static void WriteOption(Dictionary<string, string> dic, string key, string value)
		{
			string value2;
			if (value != null)
			{
				value2 = value;
			}
			else
			{
				value2 = "";
			}
			dic.Add(key, value2);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00021B70 File Offset: 0x00020F70
		public static void WriteOption(Dictionary<string, string> dic, string key, int value)
		{
			int num = value;
			dic.Add(key, num.ToString());
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00021AE0 File Offset: 0x00020EE0
		public static void WriteOption(Dictionary<string, string> dic, string key, [MarshalAs(UnmanagedType.U1)] bool value)
		{
			string value2;
			if (value)
			{
				value2 = "true";
			}
			else
			{
				value2 = "false";
			}
			dic.Add(key, value2);
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00022068 File Offset: 0x00021468
		public static int[] ReadOption(Dictionary<string, string> dic, string key, int[] defaultValue)
		{
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				char[] separator = new char[]
				{
					','
				};
				string[] array = obj2.ToString().Split(separator);
				int num = array.Length;
				int[] array2 = new int[num];
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						int num3 = 0;
						int.TryParse(array[num2].Trim(), out num3);
						array2[num2] = num3;
						num2++;
					}
					while (num2 < num);
				}
				return array2;
			}
			return defaultValue;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00021FC8 File Offset: 0x000213C8
		public static long ReadOption(Dictionary<string, string> dic, string key, long defaultValue)
		{
			long result = defaultValue;
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				long.TryParse(obj2.ToString(), out result);
			}
			return result;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00021F54 File Offset: 0x00021354
		public static double ReadOption(Dictionary<string, string> dic, string key, double defaultValue)
		{
			double result = defaultValue;
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				double.TryParse(obj2.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
			}
			return result;
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00021EDC File Offset: 0x000212DC
		public static float ReadOption(Dictionary<string, string> dic, string key, float defaultValue)
		{
			float result = defaultValue;
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				float.TryParse(obj2.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
			}
			return result;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00021E74 File Offset: 0x00021274
		public static RasterColor ReadOption(Dictionary<string, string> dic, string key, RasterColor defaultValue)
		{
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				return RasterColorTypeConverter.ConvertFromString(obj2.ToString());
			}
			return defaultValue;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00021D60 File Offset: 0x00021160
		public static LeadRect ReadOption(Dictionary<string, string> dic, string key, LeadRect defaultValue)
		{
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				char[] separator = new char[]
				{
					','
				};
				string[] array = obj2.ToString().Split(separator);
				int left;
				int top;
				int width;
				int height;
				if (array.Length == 4 && int.TryParse(array[0].Trim(), out left) && int.TryParse(array[1].Trim(), out top) && int.TryParse(array[2].Trim(), out width) && int.TryParse(array[3].Trim(), out height))
				{
					LeadRect result = new LeadRect(left, top, width, height);
					return result;
				}
			}
			return defaultValue;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00021C78 File Offset: 0x00021078
		public static LeadSize ReadOption(Dictionary<string, string> dic, string key, LeadSize defaultValue)
		{
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				char[] separator = new char[]
				{
					','
				};
				string[] array = obj2.ToString().Split(separator);
				int width;
				int height;
				if (array.Length == 2 && int.TryParse(array[0].Trim(), out width) && int.TryParse(array[1].Trim(), out height))
				{
					LeadSize result = new LeadSize(width, height);
					return result;
				}
			}
			return defaultValue;
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00021C00 File Offset: 0x00021000
		public static string ReadOption(Dictionary<string, string> dic, string key, string defaultValue)
		{
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				return obj2.ToString();
			}
			return defaultValue;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00021B90 File Offset: 0x00020F90
		public static int ReadOption(Dictionary<string, string> dic, string key, int defaultValue)
		{
			int result = defaultValue;
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				int.TryParse(obj2.ToString(), out result);
			}
			return result;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00021B08 File Offset: 0x00020F08
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool ReadOption(Dictionary<string, string> dic, string key, [MarshalAs(UnmanagedType.U1)] bool defaultValue)
		{
			object obj2;
			if (dic.Count > 0 && dic.ContainsKey(key))
			{
				object obj = dic[key];
				dic.Remove(key);
				obj2 = obj;
			}
			else
			{
				obj2 = null;
			}
			if (obj2 != null)
			{
				int num;
				if (string.Compare(obj2.ToString(), "true", true) != 0 && string.Compare(obj2.ToString(), "1", true) != 0)
				{
					num = 0;
				}
				else
				{
					num = 1;
				}
				return (byte)num != 0;
			}
			return defaultValue;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000220F0 File Offset: 0x000214F0
		public static CodecsOptions Load(string fileName, Stream stream)
		{
			XPathDocument xpathDocument = (!(fileName != null)) ? new XPathDocument(stream) : new XPathDocument(fileName);
			CodecsOptions codecsOptions = new CodecsOptions();
			XPathNavigator xpathNavigator = xpathDocument.CreateNavigator();
			xpathNavigator = xpathNavigator.SelectSingleNode("leadtools_raster_codecs");
			if (xpathNavigator != null)
			{
				CodecsOptionsSerializer.LoadOptions(xpathNavigator, codecsOptions);
			}
			return codecsOptions;
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x00022138 File Offset: 0x00021538
		private static void LoadOptions(XPathNavigator rootNav, CodecsOptions options)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			XPathNodeIterator xpathNodeIterator = rootNav.Select("options/option");
			if (xpathNodeIterator.MoveNext())
			{
				do
				{
					XPathNavigator xpathNavigator = xpathNodeIterator.Current;
					xpathNavigator.MoveToFirstAttribute();
					string name = xpathNavigator.Name;
					if (!string.IsNullOrEmpty(name))
					{
						dictionary.Add(name, xpathNavigator.Value);
					}
				}
				while (xpathNodeIterator.MoveNext());
			}
			options.ReadXml(dictionary);
		}
	}
}
