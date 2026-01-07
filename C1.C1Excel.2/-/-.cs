using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using \u000E;
using C1.C1Excel;
using \u0080\u0083\u0002;
using \u0090\u009F\u0004;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000040 RID: 64
	internal class \u008C\u008F\u0004
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x0001670C File Offset: 0x00012F0C
		public \u008C\u008F\u0004(C1XLBook book)
		{
			this.\u0003 = new Dictionary<string, string>();
			this.\u0002 = new Dictionary<string, string>();
			this.\u0001 = new Dictionary<string, Dictionary<int, string>>();
			this.\u0004 = new Dictionary<string, Color>();
			this.\u0006 = new List<string>();
			this.\u0005 = new Dictionary<string, Image>();
			this.\u0008 = book;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00016768 File Offset: 0x00012F68
		public bool Sst
		{
			get
			{
				return this.\u0003.ContainsKey("/xl/sharedStrings.xml");
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0001677C File Offset: 0x00012F7C
		public void Load(string fileName, bool fillSheets)
		{
			using (\u0083\u0083\u0002 u0083_u0083_u = new \u0083\u0083\u0002(fileName))
			{
				this.Load(u0083_u0083_u, fillSheets);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000167B4 File Offset: 0x00012FB4
		public void Load(Stream stream, bool fillSheets)
		{
			\u0083\u0083\u0002 zipFile = new \u0083\u0083\u0002(stream);
			this.Load(zipFile, fillSheets);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000167D0 File Offset: 0x00012FD0
		private static void \u0014\u009B\u0004(bool condition)
		{
			if (!condition)
			{
				C1XLBook.\u008F("Invalid Excel OpenXml file (*.xlsx).", true);
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000167E0 File Offset: 0x00012FE0
		public void Load(\u0083\u0083\u0002 zipFile, bool fillSheets)
		{
			CompatibilityMode compatibilityMode = this.\u0008.CompatibilityMode;
			this.\u0008.CompatibilityMode = CompatibilityMode.Excel2007;
			try
			{
				this.\u0008.\u0089\u0098\u0004();
				this.\u009F\u0096\u0004(zipFile, fillSheets);
				if (fillSheets)
				{
					this.\u0008.\u008A\u0098\u0004();
				}
			}
			finally
			{
				this.\u0008.CompatibilityMode = compatibilityMode;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00016848 File Offset: 0x00013048
		public void \u009F\u0096\u0004(\u0083\u0083\u0002 zipFile, bool fillSheets)
		{
			this.\u0007 = zipFile;
			this.\u0008.Clear();
			this.\u001A\u0003\u0005(zipFile);
			\u0081\u0083\u0002 u0081_u0083_u = zipFile.Entries["xl/workbook.xml"];
			\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
			using (Stream stream = u0081_u0083_u.\u0095\u0092\u0002())
			{
				using (XmlReader xmlReader = XmlReader.Create(stream))
				{
					this.\u001A\u009B\u0004(xmlReader);
				}
			}
			if (fillSheets)
			{
				for (int i = 0; i < this.\u0008.Sheets.Count; i++)
				{
					this.\u0080\u0096\u0004(zipFile, i);
				}
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000168FC File Offset: 0x000130FC
		private void \u001A\u0003\u0005(\u0083\u0083\u0002 zipFile)
		{
			\u0081\u0083\u0002 u0081_u0083_u = zipFile.Entries["[Content_Types].xml"];
			\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
			using (Stream stream = u0081_u0083_u.\u0095\u0092\u0002())
			{
				using (XmlReader xmlReader = XmlReader.Create(stream))
				{
					this.\u0015\u009B\u0004(xmlReader);
				}
			}
			u0081_u0083_u = zipFile.Entries["_rels/.rels"];
			\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
			using (Stream stream2 = u0081_u0083_u.\u0095\u0092\u0002())
			{
				using (XmlReader xmlReader2 = XmlReader.Create(stream2))
				{
					this.\u0016\u009B\u0004(xmlReader2, string.Empty);
				}
			}
			u0081_u0083_u = zipFile.Entries["xl/_rels/workbook.xml.rels"];
			\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
			using (Stream stream3 = u0081_u0083_u.\u0095\u0092\u0002())
			{
				using (XmlReader xmlReader3 = XmlReader.Create(stream3))
				{
					this.\u0016\u009B\u0004(xmlReader3, "workbook");
				}
			}
			u0081_u0083_u = zipFile.Entries["docProps/core.xml"];
			if (u0081_u0083_u != null)
			{
				using (Stream stream4 = u0081_u0083_u.\u0095\u0092\u0002())
				{
					using (XmlReader xmlReader4 = XmlReader.Create(stream4))
					{
						this.\u0017\u009B\u0004(xmlReader4);
					}
				}
			}
			if (this.Sst)
			{
				u0081_u0083_u = zipFile.Entries["xl/sharedStrings.xml"];
				if (u0081_u0083_u != null)
				{
					using (Stream stream5 = u0081_u0083_u.\u0095\u0092\u0002())
					{
						using (XmlReader xmlReader5 = XmlReader.Create(stream5))
						{
							this.\u0018\u009B\u0004(xmlReader5);
						}
					}
				}
			}
			u0081_u0083_u = zipFile.Entries["xl/theme/theme1.xml"];
			if (u0081_u0083_u != null)
			{
				using (Stream stream6 = u0081_u0083_u.\u0095\u0092\u0002())
				{
					using (XmlReader xmlReader6 = XmlReader.Create(stream6))
					{
						this.\u0015\u008B\u0004(xmlReader6);
					}
				}
			}
			u0081_u0083_u = zipFile.Entries["xl/styles.xml"];
			\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
			using (Stream stream7 = u0081_u0083_u.\u0095\u0092\u0002())
			{
				using (XmlReader xmlReader7 = XmlReader.Create(stream7))
				{
					this.\u0019\u009B\u0004(xmlReader7);
				}
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00016BE0 File Offset: 0x000133E0
		internal void \u0080\u0096\u0004(string fileName, int sheetIndex)
		{
			using (\u0083\u0083\u0002 u0083_u0083_u = new \u0083\u0083\u0002(fileName))
			{
				this.\u001A\u0003\u0005(u0083_u0083_u);
				this.\u0080\u0096\u0004(u0083_u0083_u, sheetIndex);
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00016C20 File Offset: 0x00013420
		internal void \u0080\u0096\u0004(Stream stream, int sheetIndex)
		{
			using (\u0083\u0083\u0002 u0083_u0083_u = new \u0083\u0083\u0002(stream))
			{
				this.\u001A\u0003\u0005(u0083_u0083_u);
				this.\u0080\u0096\u0004(u0083_u0083_u, sheetIndex);
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00016C60 File Offset: 0x00013460
		internal void \u0080\u0096\u0004(\u0083\u0083\u0002 zipFile, int sheetIndex)
		{
			string text = "sheet" + (sheetIndex + 1).ToString();
			\u0081\u0083\u0002 u0081_u0083_u = zipFile.Entries["xl/worksheets/_rels/" + text + ".xml.rels"];
			if (u0081_u0083_u != null)
			{
				using (Stream stream = u0081_u0083_u.\u0095\u0092\u0002())
				{
					using (XmlReader xmlReader = XmlReader.Create(stream))
					{
						this.\u0016\u009B\u0004(xmlReader, text);
					}
				}
			}
			XLSheet sheet = this.\u0008.Sheets[sheetIndex];
			u0081_u0083_u = zipFile.Entries["xl/worksheets/" + text + ".xml"];
			if (u0081_u0083_u == null)
			{
				while (sheetIndex < this.\u0008.Sheets.Count)
				{
					this.\u0008.Sheets.RemoveAt(sheetIndex);
				}
				return;
			}
			List<string> list;
			using (Stream stream2 = u0081_u0083_u.\u0095\u0092\u0002())
			{
				using (XmlReader xmlReader2 = XmlReader.Create(stream2))
				{
					list = this.\u0080\u0096\u0004(xmlReader2, sheet);
				}
			}
			foreach (string text2 in list)
			{
				u0081_u0083_u = zipFile.Entries["xl/drawings/_rels/" + text2 + ".rels"];
				if (u0081_u0083_u != null)
				{
					using (Stream stream3 = u0081_u0083_u.\u0095\u0092\u0002())
					{
						using (XmlReader xmlReader3 = XmlReader.Create(stream3))
						{
							this.\u0016\u009B\u0004(xmlReader3, Path.GetFileNameWithoutExtension(text2));
						}
					}
				}
				u0081_u0083_u = zipFile.Entries["xl/drawings/" + text2];
				\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
				using (Stream stream4 = u0081_u0083_u.\u0095\u0092\u0002())
				{
					using (XmlReader xmlReader4 = XmlReader.Create(stream4))
					{
						if (Path.GetExtension(text2).ToLower().Equals(".vml"))
						{
							this.\u001E\u009B\u0004(xmlReader4, sheet, Path.GetFileNameWithoutExtension(text2));
						}
						else
						{
							this.\u001B\u009B\u0004(xmlReader4, sheet, Path.GetFileNameWithoutExtension(text2));
						}
					}
				}
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00016F5C File Offset: 0x0001375C
		private void \u0015\u009B\u0004(XmlReader reader)
		{
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					string name;
					if ((name = reader.Name) != null)
					{
						if (name == "Types")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 0);
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.MoveToNextAttribute());
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Name == "xmlns");
							continue;
						}
						if (name == "Default")
						{
							string text2;
							string text = text2 = null;
							while (reader.MoveToNextAttribute())
							{
								string name2;
								if ((name2 = reader.Name) != null)
								{
									if (name2 == "Extension")
									{
										text2 = reader.Value;
										continue;
									}
									if (name2 == "ContentType")
									{
										text = reader.Value;
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							\u008C\u008F\u0004.\u0014\u009B\u0004(text2 != null || text != null);
							this.\u0002.Add(text2, text);
							continue;
						}
						if (name == "Override")
						{
							string text3;
							string text = text3 = null;
							while (reader.MoveToNextAttribute())
							{
								string name3;
								if ((name3 = reader.Name) != null)
								{
									if (name3 == "PartName")
									{
										text3 = reader.Value;
										continue;
									}
									if (name3 == "ContentType")
									{
										text = reader.Value;
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							\u008C\u008F\u0004.\u0014\u009B\u0004(text3 != null || text != null);
							this.\u0003.Add(text3, text);
							continue;
						}
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000170E0 File Offset: 0x000138E0
		private void \u0016\u009B\u0004(XmlReader reader, string domain)
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			this.\u0001.Add(domain, dictionary);
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					string name;
					if ((name = reader.Name) != null)
					{
						if (name == "Relationships")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 0);
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.MoveToNextAttribute());
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Name == "xmlns");
							continue;
						}
						if (name == "Relationship")
						{
							string value;
							string text2;
							string text = text2 = (value = null);
							while (reader.MoveToNextAttribute())
							{
								string name2;
								if ((name2 = reader.Name) != null)
								{
									if (name2 == "Id")
									{
										text2 = reader.Value;
										continue;
									}
									if (name2 == "Type")
									{
										text = reader.Value;
										continue;
									}
									if (name2 == "Target")
									{
										value = this.\u0087\u009B\u0004(reader.Value);
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							\u008C\u008F\u0004.\u0014\u009B\u0004(text2 != null || text != null);
							try
							{
								int key = Convert.ToInt32(text2.Substring(3));
								dictionary.Add(key, value);
								continue;
							}
							catch
							{
								\u008C\u008F\u0004.\u0014\u009B\u0004(false);
								continue;
							}
						}
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
				}
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0001723C File Offset: 0x00013A3C
		private void \u0017\u009B\u0004(XmlReader reader)
		{
			bool flag = false;
			while (reader.Read())
			{
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
				{
					string name;
					if ((name = reader.Name) != null && name == "dc:creator")
					{
						flag = true;
						continue;
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					continue;
				}
				case XmlNodeType.Text:
					if (flag)
					{
						this.\u0008.Author = reader.Value;
						flag = false;
						continue;
					}
					continue;
				}
				flag = false;
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000172B0 File Offset: 0x00013AB0
		private void \u0018\u009B\u0004(XmlReader reader)
		{
			int num = 0;
			int num2 = 0;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			StringBuilder stringBuilder = new StringBuilder();
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
				{
					string name;
					switch (name = reader.Name)
					{
					case "sst":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 0);
						while (reader.MoveToNextAttribute())
						{
							string name2;
							if ((name2 = reader.Name) != null)
							{
								if (name2 == "xmlns")
								{
									continue;
								}
								if (name2 == "count")
								{
									num = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
								if (name2 == "uniqueCount")
								{
									num2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						continue;
					case "siItem":
					case "si":
						\u008C\u008F\u0004.\u0014\u009B\u0004(!flag && reader.Depth == 1);
						flag = true;
						continue;
					case "text":
					case "t":
						\u008C\u008F\u0004.\u0014\u009B\u0004(flag && reader.Depth >= 2);
						while (reader.MoveToNextAttribute())
						{
							string name3;
							if ((name3 = reader.Name) != null && name3 == "xml:space")
							{
								flag3 = true;
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						flag2 = true;
						continue;
					case "rPh":
						flag4 = true;
						continue;
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					break;
				}
				case XmlNodeType.Attribute:
					break;
				case XmlNodeType.Text:
					\u008C\u008F\u0004.\u0014\u009B\u0004(flag && reader.Depth >= 3);
					if (flag2 && !flag4)
					{
						if (flag3)
						{
							flag3 = false;
							if (!reader.Value.StartsWith(" ") && !reader.Value.EndsWith(" "))
							{
								stringBuilder.Append(' ');
							}
						}
						stringBuilder.Append(reader.Value);
					}
					break;
				default:
					if (nodeType == XmlNodeType.EndElement)
					{
						string name4;
						if ((name4 = reader.Name) != null)
						{
							if (!(name4 == "si"))
							{
								if (!(name4 == "text") && !(name4 == "t"))
								{
									if (name4 == "rPh")
									{
										flag4 = false;
									}
								}
								else
								{
									if (flag3)
									{
										flag3 = false;
										stringBuilder.Append(' ');
									}
									flag2 = false;
								}
							}
							else
							{
								this.\u0006.Add(stringBuilder.ToString());
								stringBuilder.Remove(0, stringBuilder.Length);
								flag = false;
							}
						}
					}
					break;
				}
			}
			\u008C\u008F\u0004.\u0014\u009B\u0004(num >= this.\u0006.Count);
			\u008C\u008F\u0004.\u0014\u009B\u0004(num2 == this.\u0006.Count);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x000175B8 File Offset: 0x00013DB8
		private void \u0015\u008B\u0004(XmlReader reader)
		{
			string value = string.Empty;
			this.\u0004.Clear();
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				string name2;
				if (nodeType != XmlNodeType.Element)
				{
					string name;
					if (nodeType != XmlNodeType.EndElement)
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					else if ((name = reader.Name) != null && name == "a:clrScheme")
					{
						value = string.Empty;
					}
					else
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						while (reader.MoveToNextAttribute())
						{
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
					}
				}
				else if ((name2 = reader.Name) != null && name2 == "a:clrScheme")
				{
					\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
					value = string.Empty;
					while (reader.MoveToNextAttribute())
					{
						string name3;
						if ((name3 = reader.Name) != null && name3 == "name")
						{
							value = reader.Value;
						}
						else
						{
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
					}
				}
				else if (!string.IsNullOrEmpty(value) && reader.Name.StartsWith("a:"))
				{
					string key = reader.Name.Substring(2);
					Color color = this.\u0084\u009B\u0004(reader);
					if (color != Color.Transparent && !this.\u0004.ContainsKey(key))
					{
						this.\u0004.Add(key, color);
					}
				}
				else
				{
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00017714 File Offset: 0x00013F14
		private void \u0019\u009B\u0004(XmlReader reader)
		{
			this.\u0008.\u0010.Clear();
			int num = 0;
			int num2 = 0;
			List<\u007F\u008F\u0004> list = new List<\u007F\u008F\u0004>();
			List<XLStyle> list2 = new List<XLStyle>();
			List<XLStyle> list3 = new List<XLStyle>();
			this.\u0008.\u0007.Clear();
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					string name;
					switch (name = reader.Name)
					{
					case "numFmts":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						while (reader.MoveToNextAttribute())
						{
							string name2;
							if ((name2 = reader.Name) != null && name2 == "count")
							{
								\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "numFmt":
					{
						int num4 = -1;
						string text = null;
						while (reader.MoveToNextAttribute())
						{
							string name3;
							if ((name3 = reader.Name) != null)
							{
								if (name3 == "numFmtId")
								{
									num4 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
								if (name3 == "formatCode")
								{
									text = reader.Value;
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						\u008C\u008F\u0004.\u0014\u009B\u0004(num4 > 0 && text != null && text.Length > 0);
						if (this.\u0008.\u0005.ContainsKey((short)num4))
						{
							this.\u0008.\u0005[(short)num4] = text;
							continue;
						}
						this.\u0008.\u0005.Add((short)num4, text);
						continue;
					}
					case "fonts":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						while (reader.MoveToNextAttribute())
						{
							string name4;
							if ((name4 = reader.Name) != null && name4 == "count")
							{
								num = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "font":
						if (list.Count >= num)
						{
							continue;
						}
						list.Add(\u008C\u008F\u0004.\u0083\u009B\u0004(reader));
						if (list.Count == 1)
						{
							this.\u0008.DefaultFont = list[0].Font;
							continue;
						}
						continue;
					case "fills":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						while (reader.MoveToNextAttribute())
						{
							string name5;
							if ((name5 = reader.Name) != null && name5 == "count")
							{
								\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "fill":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2 || reader.Depth == 3);
						list2.Add(\u008C\u008F\u0004.\u0082\u009B\u0004(reader, this.\u0008));
						continue;
					case "borders":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						while (reader.MoveToNextAttribute())
						{
							string name6;
							if ((name6 = reader.Name) != null && name6 == "count")
							{
								\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "border":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2 || reader.Depth == 3);
						list3.Add(\u008C\u008F\u0004.\u0081\u009B\u0004(reader, this.\u0008));
						continue;
					case "cellStyleXfs":
						continue;
					case "cellXfs":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						while (reader.MoveToNextAttribute())
						{
							string name7;
							if ((name7 = reader.Name) != null && name7 == "count")
							{
								num2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "xf":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						if (num2 > 0)
						{
							bool isEmptyElement = reader.IsEmptyElement;
							XLStyle xlstyle = new XLStyle(this.\u0008);
							while (reader.MoveToNextAttribute())
							{
								string name8;
								if ((name8 = reader.Name) != null)
								{
									if (!(name8 == "numFmtId"))
									{
										if (name8 == "fontId")
										{
											int num5 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
											\u007F\u008F\u0004 u007F_u008F_u = list[num5];
											xlstyle.ForeColor = XLStyle.\u009C\u009D\u0004(u007F_u008F_u.ColorIndex);
											xlstyle.Font = u007F_u008F_u.Font;
											continue;
										}
										if (!(name8 == "fillId"))
										{
											if (name8 == "borderId")
											{
												XLStyle xlstyle2 = list3[\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value)];
												xlstyle.BorderLeft = xlstyle2.BorderLeft;
												xlstyle.BorderRight = xlstyle2.BorderRight;
												xlstyle.BorderTop = xlstyle2.BorderTop;
												xlstyle.BorderBottom = xlstyle2.BorderBottom;
												xlstyle.BorderColorLeft = xlstyle2.BorderColorLeft;
												xlstyle.BorderColorRight = xlstyle2.BorderColorRight;
												xlstyle.BorderColorTop = xlstyle2.BorderColorTop;
												xlstyle.BorderColorBottom = xlstyle2.BorderColorBottom;
												xlstyle.Diagonal = xlstyle2.Diagonal;
												xlstyle.DiagonalStyle = xlstyle2.DiagonalStyle;
												xlstyle.DiagonalColor = xlstyle2.DiagonalColor;
												continue;
											}
										}
										else
										{
											int num5 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
											if (num5 > 0)
											{
												XLStyle xlstyle2 = list2[num5];
												if (xlstyle2.PatternColor != Color.Transparent)
												{
													xlstyle.PatternColor = xlstyle2.PatternColor;
												}
												if (xlstyle2.BackColor != Color.Transparent)
												{
													xlstyle.BackColor = xlstyle2.BackColor;
												}
												xlstyle.BackPattern = xlstyle2.BackPattern;
												continue;
											}
											continue;
										}
									}
									else
									{
										int num5 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
										if (num5 <= 0)
										{
											continue;
										}
										xlstyle.\u0016 = (short)num5;
										if (this.\u0008.\u0005.ContainsKey((short)num5))
										{
											xlstyle.Format = this.\u0008.\u0005[(short)num5];
											continue;
										}
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							if (!isEmptyElement)
							{
								\u008C\u008F\u0004.\u007F\u009B\u0004(reader, xlstyle);
							}
							this.\u0008.\u0007.Add(xlstyle);
							continue;
						}
						continue;
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00017DC4 File Offset: 0x000145C4
		private void \u001A\u009B\u0004(XmlReader reader)
		{
			int firstIndex = 0;
			int num = 0;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					string name;
					switch (name = reader.Name)
					{
					case "bookViews":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						continue;
					case "workbookView":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						while (reader.MoveToNextAttribute())
						{
							string name2;
							if ((name2 = reader.Name) != null)
							{
								if (!(name2 == "firstSheet"))
								{
									if (name2 == "activeTab")
									{
										num = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									}
								}
								else
								{
									firstIndex = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
								}
							}
						}
						continue;
					case "sheets":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						this.\u0008.Sheets.Clear();
						continue;
					case "sheet":
					{
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						bool visible = true;
						string text = string.Empty;
						while (reader.MoveToNextAttribute())
						{
							string name3;
							if ((name3 = reader.Name) != null)
							{
								if (name3 == "name")
								{
									text = reader.Value;
									continue;
								}
								if (name3 == "sheetId")
								{
									\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
								if (!(name3 == "state"))
								{
									if (name3 == "r:id")
									{
										if (!reader.Value.StartsWith("rId"))
										{
											continue;
										}
										int key = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(3));
										Dictionary<int, string> dictionary = this.\u0001["workbook"];
										if (!dictionary.ContainsKey(key))
										{
											continue;
										}
										string text2 = dictionary[key];
										if (text2.StartsWith("worksheets"))
										{
											XLSheet xlsheet = this.\u0008.Sheets.Add();
											if (text != string.Empty)
											{
												xlsheet.Name = text;
											}
											xlsheet.Visible = visible;
											continue;
										}
										continue;
									}
								}
								else
								{
									if (reader.Value.Equals("hidden"))
									{
										visible = false;
										continue;
									}
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						continue;
					}
					case "definedNames":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						this.\u0008.NamedRanges.Clear();
						continue;
					case "definedName":
					{
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						int value = 0;
						bool flag = false;
						string text3 = string.Empty;
						string text4 = string.Empty;
						while (reader.MoveToNextAttribute())
						{
							string name4;
							if ((name4 = reader.Name) != null)
							{
								if (name4 == "name")
								{
									text3 = reader.Value;
									continue;
								}
								if (name4 == "comment")
								{
									text4 = reader.Value;
									continue;
								}
								if (name4 == "hidden")
								{
									flag = (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1);
									continue;
								}
								if (name4 == "localSheetId")
								{
									value = 1 + \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						if (text3.Length <= 0)
						{
							continue;
						}
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Read());
						int num3 = XLNamedRange.\u0018\u0003\u0005(text3);
						if (num3 == 0)
						{
							continue;
						}
						XLCellRange[] array = null;
						try
						{
							array = XLNamedRange.\u0017\u0003\u0005(\u009D\u008E\u0004.\u0018\u0002\u0005(this.\u0008, reader.Value, \u0094\u009B\u0010.\u0006));
						}
						catch (Exception)
						{
							array = null;
						}
						if (array.Length <= 0)
						{
							continue;
						}
						XLNamedRange xlnamedRange = this.\u0008.NamedRanges.Add(text3, array);
						if (xlnamedRange == null)
						{
							continue;
						}
						xlnamedRange.TabSheet = value;
						if (flag)
						{
							XLNamedRange xlnamedRange2 = xlnamedRange;
							xlnamedRange2.Options |= \u008C\u009F\u0004.\u0002;
						}
						if (text4.Length > 0)
						{
							xlnamedRange.Comment = text4;
							continue;
						}
						continue;
					}
					case "workbookPr":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						this.\u0008.\u0015 = (reader.GetAttribute("date1904") == "1");
						continue;
					case "calcPr":
						while (reader.MoveToNextAttribute())
						{
							string name5;
							if ((name5 = reader.Name) != null)
							{
								if (name5 == "calcId")
								{
									continue;
								}
								if (name5 == "fullCalcOnLoad")
								{
									this.\u0008.CalculationMode = (CalculationMode)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
								if (name5 == "calcMode")
								{
									string value2;
									if ((value2 = reader.Value) != null)
									{
										if (value2 == "manual")
										{
											this.\u0008.CalculationMode = CalculationMode.Manual;
											continue;
										}
										if (value2 == "auto")
										{
											this.\u0008.CalculationMode = CalculationMode.Auto;
											continue;
										}
										if (value2 == "autoNoTable")
										{
											this.\u0008.CalculationMode = CalculationMode.AutoNoTable;
											continue;
										}
									}
									\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						continue;
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
				else
				{
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
				}
			}
			if (num > 0)
			{
				this.\u0008.Sheets.FirstIndex = firstIndex;
				this.\u0008.Sheets.SelectedIndex = num;
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00018374 File Offset: 0x00014B74
		private List<string> \u0080\u0096\u0004(XmlReader reader, XLSheet sheet)
		{
			XLPrintSettings printSettings = sheet.PrintSettings;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int width = -1;
			int num = 0;
			int num2 = 0;
			Color clearColor = Color.Transparent;
			List<string> list = new List<string>();
			sheet.SelectedCells.Clear();
			XLCellRange xlcellRange = null;
			int activeIndex = 0;
			List<XLStyle> list2 = new List<XLStyle>();
			using (List<XLStyle>.Enumerator enumerator = sheet.Book.\u0007.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					XLStyle xlstyle = enumerator.Current;
					if (!xlstyle.IsStyleXF)
					{
						list2.Add(xlstyle);
					}
				}
				goto IL_13DA;
			}
			IL_87:
			switch (reader.NodeType)
			{
			case XmlNodeType.Element:
			{
				string text;
				switch (text = reader.Name)
				{
				case "worksheet":
				case "sheetPr":
				case "outlinePr":
				case "dimension":
				case "mergeCells":
				case "hyperlinks":
				case "phoneticPr":
				case "oleObjects":
				case "oleObject":
					goto IL_13DA;
				case "pageSetUpPr":
					while (reader.MoveToNextAttribute())
					{
						string name;
						if ((name = reader.Name) != null && name == "fitToPage")
						{
							printSettings.AutoScale = reader.Value.Equals("0");
						}
					}
					goto IL_13DA;
				case "tabColor":
					while (reader.MoveToNextAttribute())
					{
						string name2;
						if ((name2 = reader.Name) != null)
						{
							if (!(name2 == "theme"))
							{
								if (!(name2 == "tint"))
								{
									if (!(name2 == "indexed"))
									{
										if (name2 == "rgb")
										{
											sheet.TabColor = Color.FromArgb(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value, 16));
										}
									}
									else
									{
										sheet.TabColor = XLStyle.\u009C\u009D\u0004(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value));
									}
								}
								else
								{
									sheet.TabColor = \u008C\u008F\u0004.\u0093\u009B\u0004(clearColor, \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
								}
							}
							else
							{
								clearColor = \u008C\u008F\u0004.\u0092\u009B\u0004(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value));
							}
						}
					}
					goto IL_13DA;
				case "sheetViews":
					\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
					goto IL_13DA;
				case "sheetView":
					\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
					while (reader.MoveToNextAttribute())
					{
						string name3;
						if ((name3 = reader.Name) != null)
						{
							if (!(name3 == "showGridLines"))
							{
								if (!(name3 == "showRowColHeaders"))
								{
									if (!(name3 == "zoomScale"))
									{
										if (!(name3 == "tabSelected") && !(name3 == "workbookViewId"))
										{
										}
									}
									else
									{
										sheet.Scale = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									}
								}
								else if (reader.Value.Equals("0"))
								{
									sheet.ShowHeaders = false;
								}
							}
							else if (reader.Value.Equals("0"))
							{
								sheet.ShowGridLines = false;
							}
						}
					}
					goto IL_13DA;
				case "defaultGridColor":
					if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 0)
					{
						flag = true;
						goto IL_13DA;
					}
					goto IL_13DA;
				case "colorId":
					if (flag)
					{
						sheet.GridColor = XLStyle.\u009C\u009D\u0004(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value));
						flag = false;
						goto IL_13DA;
					}
					goto IL_13DA;
				case "selection":
					while (reader.MoveToNextAttribute())
					{
						string name4;
						if ((name4 = reader.Name) != null)
						{
							if (!(name4 == "activeCell"))
							{
								if (!(name4 == "activeCellId"))
								{
									if (name4 == "sqref")
									{
										foreach (string reference in reader.Value.Split(new char[]
										{
											' '
										}))
										{
											XLCellRange xlcellRange2 = new XLCellRange(sheet, reference);
											if (xlcellRange != null && xlcellRange.ToString().Equals(xlcellRange2.ToString()))
											{
												activeIndex = sheet.SelectedCells.Count;
											}
											sheet.SelectedCells.Add(xlcellRange2);
										}
										sheet.SelectedCells.ActiveIndex = activeIndex;
									}
								}
								else
								{
									activeIndex = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
								}
							}
							else
							{
								xlcellRange = new XLCellRange(sheet, reader.Value);
							}
						}
					}
					goto IL_13DA;
				case "pane":
				{
					\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 3);
					int frozen = sheet.Columns.Frozen;
					int frozen2 = sheet.Rows.Frozen;
					while (reader.MoveToNextAttribute())
					{
						string name5;
						if ((name5 = reader.Name) != null)
						{
							if (name5 == "xSplit")
							{
								frozen = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
								continue;
							}
							if (name5 == "ySplit")
							{
								frozen2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
								continue;
							}
							if (name5 == "activePane" || name5 == "topLeftCell")
							{
								continue;
							}
							if (name5 == "state")
							{
								if (reader.Value.Equals("frozen"))
								{
									sheet.Columns.Frozen = frozen;
									sheet.Rows.Frozen = frozen2;
									continue;
								}
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				}
				case "sheetFormatPr":
					while (reader.MoveToNextAttribute())
					{
						string name6;
						if ((name6 = reader.Name) != null)
						{
							if (name6 == "defaultColWidth")
							{
								sheet.DefaultColumnWidth = (int)((double)this.\u0008.TwipsPerChar * \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
								continue;
							}
							if (name6 == "defaultRowHeight")
							{
								sheet.DefaultRowHeight = (int)(20.0 * \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
								sheet.\u0012 = 0;
								continue;
							}
							if (!(name6 == "customHeight"))
							{
								if (name6 == "outlineLevelRow")
								{
									\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
								if (name6 == "outlineLevelCol")
								{
									\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
							}
							else
							{
								sheet.\u0012 = 13;
								if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
								{
									sheet.\u0012 |= 4096;
									continue;
								}
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				case "cols":
					\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
					goto IL_13DA;
				case "col":
				{
					\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
					int num4 = -1;
					int num5 = -1;
					while (reader.MoveToNextAttribute())
					{
						switch (text = reader.Name)
						{
						case "min":
							num4 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) - 1;
							continue;
						case "max":
							num5 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) - 1;
							continue;
						case "hidden":
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(num4 > -1 && num5 > -1 && num4 <= num5);
							bool flag4 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1;
							for (int j = num4; j <= Math.Min(18277, num5); j++)
							{
								XLColumn xlcolumn = sheet.Columns[j];
								xlcolumn.Visible = !flag4;
							}
							continue;
						}
						case "style":
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(num4 > -1 && num5 > -1 && num4 <= num5);
							XLStyle u = list2[\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value)];
							for (int k = num4; k <= Math.Min(18277, num5); k++)
							{
								XLColumn xlcolumn2 = sheet.Columns[k];
								xlcolumn2.\u0006 = u;
							}
							continue;
						}
						case "width":
							\u008C\u008F\u0004.\u0014\u009B\u0004(num4 > -1 && num5 > -1 && num4 <= num5);
							width = (int)Math.Round((double)this.\u0008.TwipsPerChar * \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
							continue;
						case "customWidth":
							\u008C\u008F\u0004.\u0014\u009B\u0004(num4 > -1 && num5 > -1 && num4 <= num5);
							for (int l = num4; l <= Math.Min(18277, num5); l++)
							{
								XLColumn xlcolumn3 = sheet.Columns[l];
								xlcolumn3.Width = width;
							}
							continue;
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				}
				case "sheetData":
					this.\u001F\u009B\u0004(reader, sheet, list2);
					goto IL_13DA;
				case "sheetProtection":
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null)
						{
							if (text == "sheet")
							{
								sheet.Locked = reader.Value.Equals("1");
								continue;
							}
							if (text == "objects" || text == "scenarios")
							{
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				case "mergeCell":
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null && text == "ref")
						{
							string[] array2 = reader.Value.Split(new char[]
							{
								':'
							});
							\u008C\u008F\u0004.\u0014\u009B\u0004(array2.Length == 2);
							int rowFrom;
							int colFrom;
							\u008C\u008F\u0004.\u008E\u009B\u0004(array2[0].Trim(), out rowFrom, out colFrom);
							int rowTo;
							int colTo;
							\u008C\u008F\u0004.\u008E\u009B\u0004(array2[1].Trim(), out rowTo, out colTo);
							XLCellRange cr = new XLCellRange(rowFrom, rowTo, colFrom, colTo);
							sheet.MergedCells.Add(cr);
						}
						else
						{
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
					}
					goto IL_13DA;
				case "hyperlink":
				{
					int num6 = -1;
					int num7 = -1;
					int num8 = 0;
					int num9 = 0;
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null)
						{
							if (text == "ref")
							{
								\u008C\u008F\u0004.\u008E\u009B\u0004(reader.Value, out num6, out num7, out num8, out num9);
								continue;
							}
							if (text == "r:id")
							{
								\u008C\u008F\u0004.\u0014\u009B\u0004(num6 >= 0 && num7 >= 0 && num8 > 0 && num9 > 0);
								int key = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(3));
								int num10 = 1 + this.\u0008.Sheets.IndexOf(sheet);
								Dictionary<int, string> dictionary = this.\u0001["sheet" + num10.ToString()];
								\u008C\u008F\u0004.\u0014\u009B\u0004(dictionary != null && dictionary.ContainsKey(key));
								for (int m = 0; m < num8; m++)
								{
									for (int n = 0; n < num9; n++)
									{
										sheet[num6 + m, num7 + n].Hyperlink = dictionary[key];
									}
								}
								continue;
							}
							if (text == "location")
							{
								\u008C\u008F\u0004.\u0014\u009B\u0004(num6 >= 0 && num7 >= 0 && num8 > 0 && num9 > 0);
								for (int num11 = 0; num11 < num8; num11++)
								{
									for (int num12 = 0; num12 < num9; num12++)
									{
										sheet[num6 + num11, num7 + num12].Hyperlink = reader.Value;
									}
								}
								continue;
							}
							if (text == "display")
							{
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				}
				case "pageMargins":
					if (reader.Depth == 1)
					{
						printSettings = sheet.PrintSettings;
						while (reader.MoveToNextAttribute())
						{
							switch (text = reader.Name)
							{
							case "left":
								printSettings.MarginLeft = \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value);
								continue;
							case "right":
								printSettings.MarginRight = \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value);
								continue;
							case "top":
								printSettings.MarginTop = \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value);
								continue;
							case "bottom":
								printSettings.MarginBottom = \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value);
								continue;
							case "header":
								printSettings.MarginHeader = \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value);
								continue;
							case "footer":
								printSettings.MarginFooter = \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value);
								continue;
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						goto IL_13DA;
					}
					goto IL_13DA;
				case "printOptions":
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null)
						{
							if (!(text == "horizontalCentered"))
							{
								if (!(text == "verticalCentered"))
								{
									if (!(text == "headings"))
									{
										if (text == "gridLines")
										{
											if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
											{
												printSettings.PrintGridlines = true;
												continue;
											}
											continue;
										}
									}
									else
									{
										if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
										{
											printSettings.PrintHeaders = true;
											continue;
										}
										continue;
									}
								}
								else
								{
									if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
									{
										printSettings.CenterVertical = true;
										continue;
									}
									continue;
								}
							}
							else
							{
								if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
								{
									printSettings.CenterHorizontal = true;
									continue;
								}
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				case "pageSetup":
					while (reader.MoveToNextAttribute())
					{
						switch (text = reader.Name)
						{
						case "paperSize":
							printSettings.PaperKind = (PaperKind)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							continue;
						case "scale":
							printSettings.ScalingFactor = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							continue;
						case "firstPageNumber":
							printSettings.StartPage = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							continue;
						case "useFirstPageNumber":
						case "r:id":
							continue;
						case "fitToWidth":
							printSettings.FitPagesAcross = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							printSettings.AutoScale = true;
							continue;
						case "fitToHeight":
							printSettings.FitPagesDown = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							printSettings.AutoScale = true;
							continue;
						case "orientation":
							if ((text = reader.Value) == null)
							{
								continue;
							}
							if (text == "portrait")
							{
								printSettings.Landscape = false;
								continue;
							}
							if (!(text == "landscape"))
							{
								continue;
							}
							printSettings.Landscape = true;
							continue;
						case "blackAndWhite":
							if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
							{
								printSettings.BlackAndWhite = true;
								continue;
							}
							continue;
						case "draft":
							if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
							{
								printSettings.DraftQuality = true;
								continue;
							}
							continue;
						case "pageOrder":
							if ((text = reader.Value) != null && text == "overThenDown")
							{
								printSettings.PrintPagesInRows = true;
								continue;
							}
							printSettings.PrintPagesInRows = false;
							continue;
						case "copies":
							printSettings.Copies = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							continue;
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				case "headerFooter":
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) == null || !(text == "alignWithMargins"))
						{
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
					}
					goto IL_13DA;
				case "oddHeader":
					flag2 = true;
					goto IL_13DA;
				case "oddFooter":
					flag3 = true;
					goto IL_13DA;
				case "rowBreaks":
					num = 0;
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null)
						{
							if (text == "count")
							{
								num = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
								continue;
							}
							if (text == "manualBreakCount")
							{
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				case "colBreaks":
					num2 = 0;
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null)
						{
							if (text == "count")
							{
								num2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
								continue;
							}
							if (text == "manualBreakCount")
							{
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				case "brk":
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null)
						{
							if (!(text == "id"))
							{
								if (text == "max" || text == "min")
								{
									continue;
								}
							}
							else
							{
								int num13 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) - 1;
								if (num13 < 0)
								{
									continue;
								}
								if (num > 0)
								{
									sheet.Rows[num13].PageBreak = true;
									num--;
									continue;
								}
								if (num2 > 0)
								{
									sheet.Columns[num13].PageBreak = true;
									num2--;
									continue;
								}
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					goto IL_13DA;
				case "legacyDrawingHF":
				case "legacyDrawing":
				case "drawing":
					while (reader.MoveToNextAttribute())
					{
						if ((text = reader.Name) != null && text == "r:id")
						{
							int key2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(3));
							int num14 = 1 + this.\u0008.Sheets.IndexOf(sheet);
							Dictionary<int, string> dictionary2 = this.\u0001["sheet" + num14.ToString()];
							\u008C\u008F\u0004.\u0014\u009B\u0004(dictionary2 != null && dictionary2.ContainsKey(key2));
							list.Add(Path.GetFileName(dictionary2[key2]));
						}
					}
					goto IL_13DA;
				}
				\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
				while (reader.MoveToNextAttribute())
				{
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
				}
				break;
			}
			case XmlNodeType.Text:
				if (flag2)
				{
					printSettings.Header = reader.Value;
					flag2 = false;
				}
				else if (flag3)
				{
					printSettings.Footer = reader.Value;
					flag3 = false;
				}
				break;
			}
			IL_13DA:
			if (!reader.Read())
			{
				return list;
			}
			goto IL_87;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00019778 File Offset: 0x00015F78
		private void \u001B\u009B\u0004(XmlReader reader, XLSheet sheet, string drawingName)
		{
			bool flag = false;
			int num = -1;
			int num2 = -1;
			int num3 = 0;
			int num4 = 0;
			int col = -1;
			int row = -1;
			int num5 = 0;
			int num6 = 0;
			XLShape xlshape = null;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						string name;
						if ((name = reader.Name) != null)
						{
							if (!(name == "xdr:oneCellAnchor") && !(name == "xdr:twoCellAnchor"))
							{
								if (name == "blip")
								{
									flag = false;
								}
							}
							else
							{
								\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
								XLPictureShape xlpictureShape = xlshape as XLPictureShape;
								xlshape = null;
							}
						}
					}
				}
				else
				{
					string name2;
					switch (name2 = reader.Name)
					{
					case "xdr:wsDr":
					case "xdr:cNvPicPr":
					case "a:picLocks":
					case "xdr:blipFill":
					case "a:stretch":
					case "a:fillRect":
					case "xdr:spPr":
					case "a:miter":
					case "a:headEnd":
					case "a:tailEnd":
					case "a:off":
					case "a:ext":
					case "a:prstGeom":
					case "a:avLst":
					case "a:noFill":
					case "xdr:clientData":
						continue;
					case "xdr:oneCellAnchor":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						xlshape = new XLOpaqueShape();
						continue;
					case "xdr:twoCellAnchor":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
						xlshape = new XLOpaqueShape();
						while (reader.MoveToNextAttribute())
						{
							string name3;
							if ((name3 = reader.Name) == null || !(name3 == "editAs"))
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "xdr:from":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						num = \u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:col"));
						num3 = (int)Math.Round((double)\u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:colOff")) / 635.0);
						num2 = \u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:row"));
						num4 = (int)Math.Round((double)\u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:rowOff")) / 635.0);
						continue;
					case "xdr:to":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						col = \u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:col"));
						num5 = (int)Math.Round((double)\u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:colOff")) / 635.0);
						row = \u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:row"));
						num6 = (int)Math.Round((double)\u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "xdr:rowOff")) / 635.0);
						continue;
					case "xdr:ext":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						col = num;
						row = num2;
						while (reader.MoveToNextAttribute())
						{
							string name4;
							if ((name4 = reader.Name) != null)
							{
								if (name4 == "cx")
								{
									num5 = (int)Math.Round((double)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 635.0);
									continue;
								}
								if (name4 == "cy")
								{
									num6 = (int)Math.Round((double)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 635.0);
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						continue;
					case "xdr:pic":
					{
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 2);
						xlshape = new XLPictureShape(sheet, null);
						xlshape.\u0004 = num;
						xlshape.\u0003 = num2;
						int num8 = num3;
						int num9 = num4;
						xlshape.StartPoint = new Point(num8, num9);
						num8 = sheet.\u0016\u0092\u0003(col) - sheet.\u0016\u0092\u0003(num);
						num9 = sheet.\u0008\u0092\u0003(row) - sheet.\u0008\u0092\u0003(num2);
						num8 += num5;
						num9 += num6;
						xlshape.EndPoint = new Point(num8, num9);
						continue;
					}
					case "xdr:nvPicPr":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 3 && xlshape is XLPictureShape);
						continue;
					case "xdr:cNvPr":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 4);
						while (reader.MoveToNextAttribute())
						{
							string name5;
							if ((name5 = reader.Name) != null)
							{
								if (name5 == "id")
								{
									xlshape.\u0002 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
								if (name5 == "name")
								{
									xlshape.Name = reader.Value;
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						continue;
					case "a:hlinkClick":
						while (reader.MoveToNextAttribute())
						{
							string name6;
							if ((name6 = reader.Name) != null && name6 == "r:id")
							{
								Dictionary<int, string> dictionary = this.\u0001[drawingName];
								int key = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(3));
								xlshape.Hyperlink = dictionary[key];
							}
						}
						continue;
					case "a:blip":
						flag = true;
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 4);
						while (reader.MoveToNextAttribute())
						{
							string name7;
							if ((name7 = reader.Name) != null && name7 == "r:embed")
							{
								Dictionary<int, string> dictionary2 = this.\u0001[drawingName];
								int key2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(3));
								string text = dictionary2[key2];
								if (text.StartsWith(".."))
								{
									text = "xl" + text.Substring(2);
								}
								if (this.\u0005.ContainsKey(text))
								{
									((XLPictureShape)xlshape).\u0006 = this.\u0005[text];
								}
								else
								{
									\u0081\u0083\u0002 u0081_u0083_u = this.\u0007.Entries[text];
									\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
									using (Stream stream = u0081_u0083_u.\u0095\u0092\u0002())
									{
										Image.FromStream(stream);
									}
								}
							}
						}
						continue;
					case "a:clrChange":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 5 && flag);
						continue;
					case "a:clrFrom":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 6 && flag);
						((XLPictureShape)xlshape).Transparent = this.\u0084\u009B\u0004(reader);
						continue;
					case "a:clrTo":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 6 && flag);
						((XLPictureShape)xlshape).Transparent = this.\u0084\u009B\u0004(reader);
						continue;
					case "a:lum":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 5 && flag);
						while (reader.MoveToNextAttribute())
						{
							string name8;
							if ((name8 = reader.Name) != null)
							{
								if (!(name8 == "bright"))
								{
									if (name8 == "contrast")
									{
										float val = (float)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 200000f + 0.5f;
										((XLPictureShape)xlshape).Contrast = Math.Max(0f, Math.Min(val, 1f));
									}
								}
								else
								{
									float val2 = (float)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 200000f + 0.5f;
									((XLPictureShape)xlshape).Brightness = Math.Max(0f, Math.Min(val2, 1f));
								}
							}
						}
						continue;
					case "a:grayscl":
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 5 && flag);
						((XLPictureShape)xlshape).ViewType = XLPictureViewType.GrayScale;
						continue;
					case "a:biLevel":
					{
						\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 5 && flag);
						int num10 = 0;
						while (reader.MoveToNextAttribute())
						{
							string name9;
							if ((name9 = reader.Name) != null && name9 == "thresh")
							{
								num10 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							}
						}
						if (num10 > 30000 && ((XLPictureShape)xlshape).ViewType == XLPictureViewType.GrayScale)
						{
							((XLPictureShape)xlshape).ViewType = XLPictureViewType.BlackAndWhite;
							continue;
						}
						continue;
					}
					case "a:xfrm":
						while (reader.MoveToNextAttribute())
						{
							string name10;
							if ((name10 = reader.Name) != null && name10 == "rot")
							{
								xlshape.Rotation = (float)(\u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value) / 60000.0);
							}
						}
						continue;
					case "a:ln":
						while (reader.MoveToNextAttribute())
						{
							string name11;
							if ((name11 = reader.Name) != null)
							{
								if (!(name11 == "w"))
								{
									if (!(name11 == "cmpd"))
									{
										if (!(name11 == "cap") && !(name11 == "algn"))
										{
										}
									}
									else
									{
										xlshape.LineStyle = \u008C\u008F\u0004.\u008C\u009B\u0004(reader.Value);
									}
								}
								else
								{
									xlshape.LineWidth = (float)(\u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value) / 635.0);
								}
							}
						}
						continue;
					case "a:solidFill":
						xlshape.LineColor = this.\u0084\u009B\u0004(reader);
						continue;
					case "a:prstDash":
						while (reader.MoveToNextAttribute())
						{
							string name12;
							if ((name12 = reader.Name) != null && name12 == "val")
							{
								xlshape.DashedLineStyle = \u008C\u008F\u0004.\u008D\u009B\u0004(reader.Value);
							}
						}
						continue;
					case "a:srcRect":
						while (reader.MoveToNextAttribute())
						{
							string name13;
							if ((name13 = reader.Name) != null)
							{
								if (!(name13 == "l"))
								{
									if (!(name13 == "t"))
									{
										if (!(name13 == "r"))
										{
											if (name13 == "b")
											{
												((XLPictureShape)xlshape).\u000F = (float)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 100000f;
											}
										}
										else
										{
											((XLPictureShape)xlshape).\u000E = (float)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 100000f;
										}
									}
									else
									{
										((XLPictureShape)xlshape).\u0008 = (float)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 100000f;
									}
								}
								else
								{
									((XLPictureShape)xlshape).\u0007 = (float)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) / 100000f;
								}
							}
						}
						continue;
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0001A300 File Offset: 0x00016B00
		private static Color \u001C\u009B\u0004(string vmlValue)
		{
			string[] array = vmlValue.Trim().Split(new char[]
			{
				' '
			});
			Color result;
			try
			{
				result = Color.FromName(array[0]);
			}
			catch (Exception)
			{
				result = Color.Transparent;
			}
			return result;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0001A34C File Offset: 0x00016B4C
		private static int \u001D\u009B\u0004(string vmlValue)
		{
			if (vmlValue.EndsWith("pt"))
			{
				return (int)Math.Round(20.0 * \u008C\u008F\u0004.\u0091\u009B\u0004(vmlValue.Substring(0, vmlValue.Length - 2)));
			}
			if (vmlValue.EndsWith("tw"))
			{
				return (int)Math.Round(\u008C\u008F\u0004.\u0091\u009B\u0004(vmlValue.Substring(0, vmlValue.Length - 2)));
			}
			if (vmlValue.EndsWith("in"))
			{
				return (int)Math.Round(1440.0 * \u008C\u008F\u0004.\u0091\u009B\u0004(vmlValue.Substring(0, vmlValue.Length - 2)));
			}
			return (int)Math.Round(20.0 * \u008C\u008F\u0004.\u0091\u009B\u0004(vmlValue));
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0001A3FC File Offset: 0x00016BFC
		private void \u001E\u009B\u0004(XmlReader reader, XLSheet sheet, string drawingName)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			XLShape xlshape = null;
			string text = string.Empty;
			\u0018\u008F\u0004 u0018_u008F_u = \u0018\u008F\u0004.\u0001;
			try
			{
				while (reader.Read())
				{
					XmlNodeType nodeType = reader.NodeType;
					string name2;
					string name3;
					string name4;
					string value;
					string value2;
					XLPictureShape xlpictureShape2;
					string[] array;
					string[] array3;
					string key;
					int num9;
					int num10;
					string name5;
					string name6;
					Dictionary<int, string> dictionary;
					int key2;
					string text3;
					\u0081\u0083\u0002 u0081_u0083_u;
					string name7;
					string text4;
					int num11;
					int num12;
					int col;
					int dx;
					int row;
					int dy;
					int num13;
					int num14;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType == XmlNodeType.EndElement)
						{
							string name;
							if ((name = reader.Name) != null && name == "v:shape")
							{
								\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
								if (xlshape != null && xlshape.LineWidth > 0f)
								{
									switch (xlshape.LineStyle)
									{
									case XLShapeLineStyleEnum.Simple:
										xlshape.LineWidth = 10f;
										break;
									case XLShapeLineStyleEnum.Double:
										xlshape.LineWidth = 40f;
										break;
									case XLShapeLineStyleEnum.ThickThin:
									case XLShapeLineStyleEnum.ThinThick:
									case XLShapeLineStyleEnum.Triple:
										xlshape.LineWidth = 80f;
										break;
									}
								}
								if (u0018_u008F_u != \u0018\u008F\u0004.\u0081\u0004 || !text.Equals("Note"))
								{
									XLPictureShape xlpictureShape = xlshape as XLPictureShape;
								}
								xlshape = null;
							}
						}
					}
					else
						switch (name2 = reader.Name)
						{
						case "o:shapelayout":
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
							break;
						case "v:stroke":
							if (xlshape != null)
							{
								while (reader.MoveToNextAttribute())
								{
									if ((name3 = reader.Name) != null && name3 == "linestyle")
									{
										xlshape.LineStyle = \u008C\u008F\u0004.\u008C\u009B\u0004(reader.Value);
									}
									else
									{
										\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
									}
								}
							}
							break;
						case "v:shape":
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == 1);
							xlshape = new XLOpaqueShape(sheet);
							xlshape = new XLPictureShape(sheet, null);
							while (reader.MoveToNextAttribute())
							{
								switch (name4 = reader.Name)
								{
								case "id":
									switch (value = reader.Value)
									{
									case "LH":
									case "CH":
									case "RH":
									case "LF":
									case "CF":
									case "RF":
										xlshape.Name = reader.Value;
										continue;
									}
									if (reader.Value.StartsWith("_x0000_s"))
									{
										xlshape.\u0002 = Math.Max(0, \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(8)) - 1024);
										continue;
									}
									xlshape.Name = reader.Value;
									continue;
								case "o:spid":
									if (reader.Value.StartsWith("_x0000_s"))
									{
										xlshape.\u0002 = Math.Max(0, \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(8)) - 1024);
										continue;
									}
									continue;
								case "type":
									if ((value2 = reader.Value) == null)
									{
										continue;
									}
									if (value2 == "#_x0000_t75")
									{
										xlpictureShape2 = new XLPictureShape(sheet, null);
										u0018_u008F_u = \u0018\u008F\u0004.\u0017\u0002;
										xlpictureShape2.Name = xlshape.Name;
										xlpictureShape2.\u0002 = xlshape.Id;
										xlshape = xlpictureShape2;
										continue;
									}
									if (!(value2 == "#_x0000_t202"))
									{
										continue;
									}
									u0018_u008F_u = \u0018\u008F\u0004.\u0081\u0004;
									continue;
								case "style":
									array = reader.Value.Split(new char[]
									{
										';'
									});
									foreach (string text2 in array)
									{
										array3 = text2.Trim(new char[]
										{
											' ',
											'\n',
											'\r'
										}).Split(new char[]
										{
											':'
										});
										\u008C\u008F\u0004.\u0014\u009B\u0004(array3.Length == 2);
										switch (key = array3[0])
										{
										case "margin-left":
											num = \u008C\u008F\u0004.\u001D\u009B\u0004(array3[1]);
											break;
										case "margin-top":
											num2 = \u008C\u008F\u0004.\u001D\u009B\u0004(array3[1]);
											break;
										case "width":
											num3 = \u008C\u008F\u0004.\u001D\u009B\u0004(array3[1]);
											break;
										case "height":
											num4 = \u008C\u008F\u0004.\u001D\u009B\u0004(array3[1]);
											break;
										case "visibility":
											array3[1].Equals("hidden");
											break;
										}
									}
									xlshape.\u0004 = 0;
									xlshape.\u0003 = 0;
									num9 = num;
									num10 = num2;
									xlshape.StartPoint = new Point(num9, num10);
									num9 += num3;
									num10 += num4;
									xlshape.EndPoint = new Point(num9, num10);
									continue;
								case "filled":
								case "o:insetmode":
									continue;
								case "fillcolor":
									xlshape.FillColor = XLStyle.\u009C\u0096\u0015(reader.Value);
									continue;
								case "stroked":
									xlshape.LineStyle = XLShapeLineStyleEnum.Simple;
									xlshape.LineWidth = 20f;
									continue;
								case "strokecolor":
									xlshape.LineColor = \u008C\u008F\u0004.\u001C\u009B\u0004(reader.Value);
									continue;
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							break;
						case "v:fill":
							while (reader.MoveToNextAttribute())
							{
								if ((name5 = reader.Name) != null && name5 == "color2" && xlshape.FillColor.Equals(Color.Black))
								{
									xlshape.FillColor = XLStyle.\u009C\u0096\u0015(reader.Value);
								}
							}
							break;
						case "v:imagedata":
							while (reader.MoveToNextAttribute())
							{
								if ((name6 = reader.Name) != null)
								{
									if (!(name6 == "o:relid"))
									{
										if (!(name6 == "o:title"))
										{
											goto IL_817;
										}
									}
									else
									{
										dictionary = this.\u0001[drawingName];
										key2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value.Substring(3));
										text3 = dictionary[key2];
										if (text3.StartsWith(".."))
										{
											text3 = "xl" + text3.Substring(2);
										}
										if (this.\u0005.ContainsKey(text3))
										{
											((XLPictureShape)xlshape).\u0006 = this.\u0005[text3];
											continue;
										}
										u0081_u0083_u = this.\u0007.Entries[text3];
										\u008C\u008F\u0004.\u0014\u009B\u0004(u0081_u0083_u != null);
										using (Stream stream = u0081_u0083_u.\u0095\u0092\u0002())
										{
											Image.FromStream(stream);
											continue;
										}
									}
									if (xlshape is XLPictureShape)
									{
										((XLPictureShape)xlshape).FileName = reader.Value;
										continue;
									}
									xlshape.Name = reader.Value;
									continue;
								}
								IL_817:
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							break;
						case "x:ClientData":
							while (reader.MoveToNextAttribute())
							{
								if ((name7 = reader.Name) != null && name7 == "ObjectType")
								{
									text = reader.Value;
								}
								else
								{
									\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
								}
							}
							break;
						case "x:Row":
							\u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "x:Row"));
							break;
						case "x:Column":
							\u008C\u008F\u0004.\u0090\u009B\u0004(\u008C\u008F\u0004.\u0087\u001E\u0004(reader, "x:Column"));
							break;
						case "x:Anchor":
							text4 = \u008C\u008F\u0004.\u0087\u001E\u0004(reader, "x:Anchor");
							array = text4.Split(new char[]
							{
								','
							});
							num11 = ((array.Length > 0) ? \u008C\u008F\u0004.\u0090\u009B\u0004(array[0].Trim()) : 0);
							num = ((array.Length > 1) ? sheet.Book.\u008D\u0096\u0015(\u008C\u008F\u0004.\u0090\u009B\u0004(array[1].Trim())) : 0);
							num12 = ((array.Length > 2) ? \u008C\u008F\u0004.\u0090\u009B\u0004(array[2].Trim()) : 0);
							num2 = ((array.Length > 3) ? sheet.Book.\u008D\u0096\u0015(\u008C\u008F\u0004.\u0090\u009B\u0004(array[3].Trim())) : 0);
							col = ((array.Length > 4) ? \u008C\u008F\u0004.\u0090\u009B\u0004(array[4].Trim()) : 0);
							dx = ((array.Length > 5) ? sheet.Book.\u008D\u0096\u0015(\u008C\u008F\u0004.\u0090\u009B\u0004(array[5].Trim())) : 0);
							row = ((array.Length > 6) ? \u008C\u008F\u0004.\u0090\u009B\u0004(array[6].Trim()) : 0);
							dy = ((array.Length > 7) ? sheet.Book.\u008D\u0096\u0015(\u008C\u008F\u0004.\u0090\u009B\u0004(array[7].Trim())) : 0);
							if (xlshape != null)
							{
								xlshape.\u0004 = num11;
								xlshape.\u0003 = num12;
								num13 = (int)sheet.\u0097\u0096\u0015(num11, num);
								num14 = (int)sheet.\u0098\u0096\u0015(num12, num2);
								xlshape.StartPoint = new Point(num13, num14);
								num13 = sheet.\u0016\u0092\u0003(col) - sheet.\u0016\u0092\u0003(num11);
								num14 = sheet.\u0008\u0092\u0003(row) - sheet.\u0008\u0092\u0003(num12);
								num13 += (int)sheet.\u0097\u0096\u0015(col, dx);
								num14 += (int)sheet.\u0098\u0096\u0015(row, dy);
								xlshape.EndPoint = new Point(num13, num14);
							}
							break;
						}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0001AF34 File Offset: 0x00017734
		private void \u001F\u009B\u0004(XmlReader reader, XLSheet sheet, List<XLStyle> xfs)
		{
			if (reader.IsEmptyElement)
			{
				return;
			}
			int depth = reader.Depth;
			string text = string.Empty;
			\u009D\u008E\u0004 u009D_u008E_u = null;
			XLStyle xlstyle = new XLStyle(sheet.Book);
			xlstyle.Font = sheet.Book.DefaultFont;
			XLCell xlcell = null;
			XLRow xlrow = null;
			int num = -1;
			int num2 = -1;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
				{
					string name;
					if ((name = reader.Name) != null)
					{
						if (name == "row")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
							while (reader.MoveToNextAttribute())
							{
								string name2;
								switch (name2 = reader.Name)
								{
								case "r":
									num = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) - 1;
									xlrow = sheet.Rows[num];
									continue;
								case "spans":
								case "thickTop":
								case "thickBot":
									continue;
								case "hidden":
									if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
									{
										xlrow.Visible = false;
										continue;
									}
									continue;
								case "s":
									\u008C\u008F\u0004.\u0014\u009B\u0004(xlrow != null);
									xlrow.\u0006 = xfs[\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value)];
									continue;
								case "customFormat":
								{
									int num4 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									\u008C\u008F\u0004.\u0014\u009B\u0004(xlrow != null);
									continue;
								}
								case "ht":
								{
									\u008C\u008F\u0004.\u0014\u009B\u0004(xlrow != null);
									int height = (int)Math.Round(20.0 * \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
									xlrow.Height = height;
									continue;
								}
								case "customHeight":
								{
									int num4 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									\u008C\u008F\u0004.\u0014\u009B\u0004(xlrow != null);
									continue;
								}
								case "outlineLevel":
									\u008C\u008F\u0004.\u0014\u009B\u0004(xlrow != null);
									xlrow.OutlineLevel = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									continue;
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							continue;
						}
						if (name == "is")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 3 && xlcell != null);
							xlcell.\u0001 = \u008C\u008F\u0004.\u0087\u001E\u0004(reader, "t");
							text = string.Empty;
							continue;
						}
						if (name == "c")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 2);
							while (reader.MoveToNextAttribute())
							{
								string name3;
								if ((name3 = reader.Name) != null)
								{
									if (name3 == "r")
									{
										\u008C\u008F\u0004.\u008E\u009B\u0004(reader.Value, out num, out num2);
										xlcell = sheet[num, num2];
										continue;
									}
									if (name3 == "s")
									{
										\u008C\u008F\u0004.\u0014\u009B\u0004(xlcell != null);
										xlcell.Style = xfs[\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value)];
										continue;
									}
									if (name3 == "t")
									{
										text = reader.Value;
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							continue;
						}
						if (!(name == "f"))
						{
							if (name == "v")
							{
								\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 3 && xlcell != null);
								string text2 = \u008C\u008F\u0004.\u0087\u001E\u0004(reader, reader.Name);
								string a;
								if ((a = text) == null)
								{
									goto IL_9E5;
								}
								if (!(a == "s"))
								{
									if (!(a == "str"))
									{
										if (!(a == "b"))
										{
											if (!(a == "e"))
											{
												goto IL_9E5;
											}
											xlcell.\u0001 = new Exception(text2);
										}
										else
										{
											int num4 = \u008C\u008F\u0004.\u0090\u009B\u0004(text2);
											\u008C\u008F\u0004.\u0014\u009B\u0004(num4 == 0 || num4 == 1);
											xlcell.\u0001 = (num4 == 1);
										}
									}
									else
									{
										xlcell.\u0001 = text2;
									}
								}
								else
								{
									int num5 = \u008C\u008F\u0004.\u0090\u009B\u0004(text2);
									\u008C\u008F\u0004.\u0014\u009B\u0004(num5 >= 0 && num5 < this.\u0006.Count);
									xlcell.\u0001 = this.\u0006[num5];
								}
								IL_A3F:
								if (xlcell.Style == null)
								{
									xlcell.Style = xlstyle;
								}
								if (this.\u0008.KeepFormulas && u009D_u008E_u != null)
								{
									xlcell.\u0005 = u009D_u008E_u;
								}
								u009D_u008E_u = null;
								text = string.Empty;
								continue;
								IL_9E5:
								double num6 = \u008C\u008F\u0004.\u0091\u009B\u0004(text2);
								XLStyle style = xlcell.Style;
								if (style != null && style.Format != null && style.\u0014)
								{
									DateTime dateTime = XLCell.\u0003\u009A\u0004(num6, this.\u0008.\u0015);
									xlcell.\u0001 = dateTime;
									goto IL_A3F;
								}
								xlcell.\u0001 = num6;
								goto IL_A3F;
							}
						}
						else
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 3 && xlcell != null);
							\u0095\u008F\u0004 u0095_u008F_u = null;
							\u0094\u009B\u0010 u0094_u009B_u = \u0094\u009B\u0010.\u0001;
							\u009D\u008E\u0004 u009D_u008E_u2 = null;
							bool flag = false;
							bool flag2 = false;
							bool flag3 = false;
							bool flag4 = false;
							int value = -1;
							int value2 = -1;
							int num7 = -1;
							while (reader.MoveToNextAttribute())
							{
								string name4;
								if ((name4 = reader.Name) != null)
								{
									if (\u0081\u0013\u0018.\u0018 == null)
									{
										\u0081\u0013\u0018.\u0018 = new Dictionary<string, int>(8)
										{
											{
												"ref",
												0
											},
											{
												"si",
												1
											},
											{
												"aca",
												2
											},
											{
												"ca",
												3
											},
											{
												"dt2D",
												4
											},
											{
												"dtr",
												5
											},
											{
												"r1",
												6
											},
											{
												"t",
												7
											}
										};
									}
									int num8;
									if (\u0081\u0013\u0018.\u0018.TryGetValue(name4, out num8))
									{
										switch (num8)
										{
										case 0:
											u0095_u008F_u = new \u0095\u008F\u0004(reader.Value);
											continue;
										case 1:
											num7 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
											continue;
										case 2:
											if (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1)
											{
												u0094_u009B_u = \u0094\u009B\u0010.\u0004;
												continue;
											}
											continue;
										case 3:
											flag2 = (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1);
											continue;
										case 4:
											flag3 = (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1);
											continue;
										case 5:
											flag4 = (\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value) == 1);
											continue;
										case 6:
											try
											{
												\u0094\u008F\u0004 u0094_u008F_u = new \u0094\u008F\u0004(reader.Value);
												value2 = u0094_u008F_u.Column;
												value = u0094_u008F_u.Row;
												continue;
											}
											catch (Exception)
											{
												continue;
											}
											break;
										case 7:
											break;
										default:
											goto IL_5B9;
										}
										if (reader.Value.Equals("shared"))
										{
											u0094_u009B_u = \u0094\u009B\u0010.\u0002;
											continue;
										}
										if (reader.Value.Equals("array"))
										{
											u0094_u009B_u = \u0094\u009B\u0010.\u0003;
											continue;
										}
										if (reader.Value.Equals("dataTable"))
										{
											u0094_u009B_u = \u0094\u009B\u0010.\u0005;
											continue;
										}
										continue;
									}
								}
								IL_5B9:
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							reader.MoveToElement();
							if (u0095_u008F_u == null && num7 >= 0 && num7 < sheet.\u001E.Count)
							{
								u009D_u008E_u = new \u009D\u008E\u0004(this.\u0008);
								u009D_u008E_u.SharedRow = num;
								u009D_u008E_u.SharedColumn = num2;
								u009D_u008E_u2 = sheet.\u001E[num7];
								flag = true;
							}
							else if (u0094_u009B_u == \u0094\u009B\u0010.\u0005)
							{
								u009D_u008E_u = new \u009D\u008E\u0004(this.\u0008);
								if (u0095_u008F_u != null)
								{
									u009D_u008E_u.InputRow = value;
									u009D_u008E_u.InputColumn = value2;
									if (flag3)
									{
										u009D_u008E_u.Options |= \u009E\u008E\u0004.\u0007;
									}
									if (flag4)
									{
										u009D_u008E_u.Options |= \u009E\u008E\u0004.\u0006;
									}
									u009D_u008E_u.SharedArea = u0095_u008F_u;
									u009D_u008E_u.Sheet = sheet;
									flag = true;
								}
							}
							else
							{
								string text3 = \u008C\u008F\u0004.\u0087\u001E\u0004(reader, reader.Name);
								if (u0095_u008F_u != null && (num7 >= 0 || u0094_u009B_u == \u0094\u009B\u0010.\u0002 || u0094_u009B_u == \u0094\u009B\u0010.\u0003 || u0094_u009B_u == \u0094\u009B\u0010.\u0004))
								{
									u009D_u008E_u2 = (u009D_u008E_u = new \u009D\u008E\u0004(this.\u0008));
									try
									{
										u009D_u008E_u.SharedRow = num;
										u009D_u008E_u.SharedColumn = num2;
										u009D_u008E_u.SharedArea = u0095_u008F_u;
										u009D_u008E_u.Sheet = sheet;
										u009D_u008E_u.\u0096\u009B\u0010(text3, u0094_u009B_u);
										sheet.\u001E.Add(u009D_u008E_u);
										flag = true;
										goto IL_72D;
									}
									catch (Exception)
									{
										u009D_u008E_u2 = (u009D_u008E_u = null);
										goto IL_72D;
									}
								}
								if (text3.Length > 0)
								{
									u009D_u008E_u = new \u009D\u008E\u0004(this.\u0008);
									u009D_u008E_u.Sheet = sheet;
									try
									{
										u009D_u008E_u.Text = text3;
										flag = true;
									}
									catch (Exception)
									{
										u009D_u008E_u = null;
									}
								}
							}
							IL_72D:
							if (u009D_u008E_u != null && flag)
							{
								if (flag2)
								{
									u009D_u008E_u.Options |= \u009E\u008E\u0004.\u0001;
								}
								if (num7 >= 0 || u0094_u009B_u == \u0094\u009B\u0010.\u0003 || u0094_u009B_u == \u0094\u009B\u0010.\u0004)
								{
									u009D_u008E_u.Tokens = new \u008F\u009F\u0004[]
									{
										new \u0010\u0001\u0005(this.\u0008)
										{
											Column = u009D_u008E_u2.SharedColumn,
											Row = u009D_u008E_u2.SharedRow
										}
									};
									u009D_u008E_u.Options |= ((u0094_u009B_u == \u0094\u009B\u0010.\u0003 || u0094_u009B_u == \u0094\u009B\u0010.\u0004) ? \u009E\u008E\u0004.\u0005 : \u009E\u008E\u0004.\u0003);
								}
								else if (u0094_u009B_u == \u0094\u009B\u0010.\u0005)
								{
									\u0011\u0001\u0005 u0011_u0001_u = new \u0011\u0001\u0005(this.\u0008);
									u0011_u0001_u.Column = u0095_u008F_u.CellReferences[0].Column;
									u0011_u0001_u.Row = u0095_u008F_u.CellReferences[0].Row;
									u009D_u008E_u.Tokens = new \u008F\u009F\u0004[]
									{
										u0011_u0001_u
									};
									sheet.\u001F.Add(u009D_u008E_u);
									if (this.\u0008.KeepFormulas)
									{
										for (int i = u0095_u008F_u.CellReferences[0].Row; i <= u0095_u008F_u.CellReferences[1].Row; i++)
										{
											for (int j = u0095_u008F_u.CellReferences[0].Column; j <= u0095_u008F_u.CellReferences[1].Column; j++)
											{
												if (u0011_u0001_u.Row != i || u0011_u0001_u.Column != j)
												{
													\u009D\u008E\u0004 u009D_u008E_u3 = new \u009D\u008E\u0004(sheet);
													u009D_u008E_u3.Tokens = new \u008F\u009F\u0004[]
													{
														u0011_u0001_u.Clone(this.\u0008)
													};
													sheet[i, j].\u0005 = u009D_u008E_u3;
												}
											}
										}
									}
								}
								u009D_u008E_u.Sheet = sheet;
								continue;
							}
							continue;
						}
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					continue;
				}
				case XmlNodeType.Attribute:
					break;
				case XmlNodeType.Text:
					continue;
				default:
					if (nodeType == XmlNodeType.EndElement)
					{
						if (reader.Depth == depth)
						{
							return;
						}
						continue;
					}
					break;
				}
				\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
			}
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0001BA10 File Offset: 0x00018210
		private static void \u007F\u009B\u0004(XmlReader reader, XLStyle style)
		{
			int depth = reader.Depth;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.EndElement)
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					else if (reader.Depth <= depth)
					{
						return;
					}
				}
				else
				{
					string name;
					if ((name = reader.Name) != null)
					{
						if (name == "alignment")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth);
							while (reader.MoveToNextAttribute())
							{
								string name2;
								if ((name2 = reader.Name) != null)
								{
									if (name2 == "horizontal")
									{
										style.AlignHorz = \u008C\u008F\u0004.\u0088\u009B\u0004(reader.Value);
										continue;
									}
									if (name2 == "vertical")
									{
										style.AlignVert = \u008C\u008F\u0004.\u0089\u009B\u0004(reader.Value);
										continue;
									}
									if (name2 == "textRotation")
									{
										style.Rotation = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
										continue;
									}
									if (name2 == "wrapText")
									{
										style.WordWrap = (reader.Value == "1");
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							continue;
						}
						if (name == "protection")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth);
							while (reader.MoveToNextAttribute())
							{
								string name3;
								if ((name3 = reader.Name) != null && name3 == "locked")
								{
									style.Locked = (reader.Value == "1");
								}
								else
								{
									\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
								}
							}
							continue;
						}
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0001BBBC File Offset: 0x000183BC
		private static string \u0087\u001E\u0004(XmlReader reader, string name)
		{
			string result = null;
			if (reader.IsEmptyElement)
			{
				return string.Empty;
			}
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.Element:
				{
					if (name != string.Empty && !name.Equals(reader.Name))
					{
						return string.Empty;
					}
					string name2 = reader.Name;
					continue;
				}
				case XmlNodeType.Attribute:
					break;
				case XmlNodeType.Text:
					result = reader.Value;
					continue;
				default:
					if (nodeType == XmlNodeType.EndElement)
					{
						return result;
					}
					break;
				}
				\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
			}
			\u008C\u008F\u0004.\u0014\u009B\u0004(false);
			return string.Empty;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0001BC4C File Offset: 0x0001844C
		private static void \u0080\u009B\u0004(XmlReader reader, out XLLineStyleEnum lineStyle, out Color lineColor)
		{
			int depth = reader.Depth;
			lineStyle = XLLineStyleEnum.None;
			Color clearColor = Color.Transparent;
			lineColor = Color.Transparent;
			if (reader.IsEmptyElement)
			{
				return;
			}
			while (reader.MoveToNextAttribute())
			{
				string name;
				if ((name = reader.Name) != null && name == "style")
				{
					lineStyle = \u008C\u008F\u0004.\u008B\u009B\u0004(reader.Value);
				}
				else
				{
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
				}
			}
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				string name2;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.EndElement)
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					else if (reader.Depth == depth)
					{
						return;
					}
				}
				else if ((name2 = reader.Name) != null && name2 == "color")
				{
					\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
					while (reader.MoveToNextAttribute())
					{
						string name3;
						if ((name3 = reader.Name) != null)
						{
							if (name3 == "theme")
							{
								clearColor = \u008C\u008F\u0004.\u0092\u009B\u0004(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value));
								continue;
							}
							if (name3 == "tint")
							{
								lineColor = \u008C\u008F\u0004.\u0093\u009B\u0004(clearColor, \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
								continue;
							}
							if (name3 == "indexed")
							{
								int index = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
								lineColor = XLStyle.\u009C\u009D\u0004(index);
								continue;
							}
							if (name3 == "rgb")
							{
								uint argb = Convert.ToUInt32(reader.Value, 16);
								lineColor = Color.FromArgb((int)argb);
								continue;
							}
						}
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
				else
				{
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001BDF8 File Offset: 0x000185F8
		private static XLStyle \u0081\u009B\u0004(XmlReader reader, C1XLBook book)
		{
			XLStyle xlstyle = new XLStyle(book);
			int depth = reader.Depth;
			while (reader.MoveToNextAttribute())
			{
				string name;
				if ((name = reader.Name) != null)
				{
					if (!(name == "diagonalUp"))
					{
						if (name == "diagonalDown")
						{
							xlstyle.Diagonal = XLDiagonalFlags.Forward;
						}
					}
					else
					{
						xlstyle.Diagonal = XLDiagonalFlags.Backward;
					}
				}
			}
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					string name2;
					if (nodeType != XmlNodeType.EndElement)
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					else if ((name2 = reader.Name) != null && name2 == "border")
					{
						return xlstyle;
					}
				}
				else
				{
					string name3;
					if ((name3 = reader.Name) != null)
					{
						if (name3 == "left")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
							XLLineStyleEnum xllineStyleEnum;
							Color color;
							\u008C\u008F\u0004.\u0080\u009B\u0004(reader, out xllineStyleEnum, out color);
							xlstyle.BorderColorLeft = color;
							xlstyle.BorderLeft = xllineStyleEnum;
							continue;
						}
						if (name3 == "right")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
							XLLineStyleEnum xllineStyleEnum;
							Color color;
							\u008C\u008F\u0004.\u0080\u009B\u0004(reader, out xllineStyleEnum, out color);
							xlstyle.BorderColorRight = color;
							xlstyle.BorderRight = xllineStyleEnum;
							continue;
						}
						if (name3 == "top")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
							XLLineStyleEnum xllineStyleEnum;
							Color color;
							\u008C\u008F\u0004.\u0080\u009B\u0004(reader, out xllineStyleEnum, out color);
							xlstyle.BorderColorTop = color;
							xlstyle.BorderTop = xllineStyleEnum;
							continue;
						}
						if (name3 == "bottom")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
							XLLineStyleEnum xllineStyleEnum;
							Color color;
							\u008C\u008F\u0004.\u0080\u009B\u0004(reader, out xllineStyleEnum, out color);
							xlstyle.BorderColorBottom = color;
							xlstyle.BorderBottom = xllineStyleEnum;
							continue;
						}
						if (name3 == "diagonal")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
							XLLineStyleEnum xllineStyleEnum;
							Color color;
							\u008C\u008F\u0004.\u0080\u009B\u0004(reader, out xllineStyleEnum, out color);
							xlstyle.DiagonalColor = color;
							xlstyle.DiagonalStyle = xllineStyleEnum;
							continue;
						}
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
			return xlstyle;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001BFF8 File Offset: 0x000187F8
		private static XLStyle \u0082\u009B\u0004(XmlReader reader, C1XLBook book)
		{
			XLStyle xlstyle = new XLStyle(book);
			XLPatternEnum backPattern = XLPatternEnum.Solid;
			int depth = reader.Depth;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					string name;
					if (nodeType != XmlNodeType.EndElement)
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					else if ((name = reader.Name) != null && name == "fill")
					{
						xlstyle.BackPattern = backPattern;
						return xlstyle;
					}
				}
				else
				{
					string name2;
					if ((name2 = reader.Name) != null)
					{
						if (name2 == "patternFill")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 1);
							while (reader.MoveToNextAttribute())
							{
								string name3;
								if ((name3 = reader.Name) != null && name3 == "patternType")
								{
									backPattern = \u008C\u008F\u0004.\u008A\u009B\u0004(reader.Value);
								}
								else
								{
									\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
								}
							}
							continue;
						}
						if (name2 == "bgColor")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 2);
							while (reader.MoveToNextAttribute())
							{
								string name4;
								if ((name4 = reader.Name) != null)
								{
									if (name4 == "theme")
									{
										xlstyle.PatternColor = \u008C\u008F\u0004.\u0092\u009B\u0004(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value));
										continue;
									}
									if (name4 == "tint")
									{
										xlstyle.PatternColor = \u008C\u008F\u0004.\u0093\u009B\u0004(xlstyle.PatternColor, \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
										continue;
									}
									if (name4 == "rgb")
									{
										xlstyle.PatternColor = Color.FromArgb(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value, 16));
										continue;
									}
									if (name4 == "indexed")
									{
										int index = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
										xlstyle.PatternColor = XLStyle.\u009C\u009D\u0004(index);
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							continue;
						}
						if (name2 == "fgColor")
						{
							\u008C\u008F\u0004.\u0014\u009B\u0004(reader.Depth == depth + 2);
							while (reader.MoveToNextAttribute())
							{
								string name5;
								if ((name5 = reader.Name) != null)
								{
									if (name5 == "theme")
									{
										xlstyle.BackColor = \u008C\u008F\u0004.\u0092\u009B\u0004(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value));
										continue;
									}
									if (name5 == "tint")
									{
										xlstyle.BackColor = \u008C\u008F\u0004.\u0093\u009B\u0004(xlstyle.BackColor, \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
										continue;
									}
									if (name5 == "rgb")
									{
										xlstyle.BackColor = Color.FromArgb(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value, 16));
										continue;
									}
									if (name5 == "indexed")
									{
										int index2 = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
										xlstyle.BackColor = XLStyle.\u009C\u009D\u0004(index2);
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							continue;
						}
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
			return xlstyle;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0001C2C8 File Offset: 0x00018AC8
		private static \u007F\u008F\u0004 \u0083\u009B\u0004(XmlReader reader)
		{
			byte gdiCharSet = 0;
			float emSize = 10f;
			string familyName = "Arial";
			Color color = Color.Black;
			FontStyle fontStyle = FontStyle.Regular;
			bool flag = false;
			bool flag2 = false;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					string name;
					if (nodeType != XmlNodeType.EndElement)
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
					else if ((name = reader.Name) != null && (name == "font" || name == "rPr"))
					{
						Font font = null;
						try
						{
							font = new Font(familyName, emSize, fontStyle, GraphicsUnit.Point, gdiCharSet);
						}
						catch (ArgumentException)
						{
							font = new Font("Arial", emSize, fontStyle, GraphicsUnit.Point, gdiCharSet);
						}
						\u007F\u008F\u0004 u007F_u008F_u = new \u007F\u008F\u0004(font, color);
						if (flag || flag2)
						{
							u007F_u008F_u.\u0005 = (flag ? 1 : 2);
						}
						if (color != Color.Black)
						{
							u007F_u008F_u.\u0003 = XLStyle.\u009D\u009D\u0004(color);
						}
						return u007F_u008F_u;
					}
				}
				else
				{
					string name2;
					switch (name2 = reader.Name)
					{
					case "vertAlign":
						while (reader.MoveToNextAttribute())
						{
							string name3;
							if ((name3 = reader.Name) != null && name3 == "val")
							{
								string value;
								if ((value = reader.Value) != null)
								{
									if (value == "superscript")
									{
										flag = true;
										continue;
									}
									if (value == "subscript")
									{
										flag2 = true;
										continue;
									}
								}
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "sz":
						while (reader.MoveToNextAttribute())
						{
							string name4;
							if ((name4 = reader.Name) != null && name4 == "val")
							{
								emSize = (float)\u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "name":
					case "rFont":
						while (reader.MoveToNextAttribute())
						{
							string name5;
							if ((name5 = reader.Name) != null && name5 == "val")
							{
								familyName = reader.Value;
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "charset":
						while (reader.MoveToNextAttribute())
						{
							string name6;
							if ((name6 = reader.Name) != null && name6 == "val")
							{
								gdiCharSet = (byte)\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
							}
							else
							{
								\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
							}
						}
						continue;
					case "color":
						while (reader.MoveToNextAttribute())
						{
							string name7;
							if ((name7 = reader.Name) != null)
							{
								if (name7 == "theme")
								{
									color = \u008C\u008F\u0004.\u0092\u009B\u0004(\u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value));
									continue;
								}
								if (name7 == "tint")
								{
									color = \u008C\u008F\u0004.\u0093\u009B\u0004(color, \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value));
									continue;
								}
								if (name7 == "indexed")
								{
									int index = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									color = XLStyle.\u009C\u009D\u0004(index);
									continue;
								}
								if (name7 == "rgb")
								{
									uint argb = Convert.ToUInt32(reader.Value, 16);
									color = Color.FromArgb((int)argb);
									continue;
								}
							}
							\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
						}
						continue;
					case "b":
						fontStyle |= FontStyle.Bold;
						continue;
					case "i":
						fontStyle |= FontStyle.Italic;
						continue;
					case "u":
						fontStyle |= FontStyle.Underline;
						continue;
					}
					\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					while (reader.MoveToNextAttribute())
					{
						\u008C\u008F\u0004.\u0086\u009B\u0004(reader);
					}
				}
			}
			return null;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001C69C File Offset: 0x00018E9C
		private Color \u0084\u009B\u0004(XmlReader reader)
		{
			int num = 255;
			string name = reader.Name;
			Color color = Color.Empty;
			string text = string.Empty;
			double num2 = 0.0;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				string name2;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						if (reader.Name.Equals(name))
						{
							if (color != Color.Empty)
							{
								if (num2 != 0.0)
								{
									return \u008C\u008F\u0004.\u0093\u009B\u0004(color, num2);
								}
								return color;
							}
							else
							{
								if (text != string.Empty && text.Length == 6)
								{
									int num3 = \u008C\u008F\u0004.\u0090\u009B\u0004(text.Substring(0, 2), 16);
									int num4 = \u008C\u008F\u0004.\u0090\u009B\u0004(text.Substring(2, 2), 16);
									int num5 = \u008C\u008F\u0004.\u0090\u009B\u0004(text.Substring(4, 2), 16);
									return Color.FromArgb((int)((byte)num), (int)((byte)num5), (int)((byte)num4), (int)((byte)num3));
								}
								return Color.Transparent;
							}
						}
					}
				}
				else if ((name2 = reader.Name) != null)
				{
					if (!(name2 == "a:sysClr"))
					{
						if (!(name2 == "a:srgbClr"))
						{
							if (!(name2 == "a:alpha"))
							{
								if (!(name2 == "a:tint"))
								{
									if (name2 == "a:schemeClr")
									{
										while (reader.MoveToNextAttribute())
										{
											string name3;
											if ((name3 = reader.Name) != null && name3 == "val" && this.\u0004.ContainsKey(reader.Value))
											{
												color = this.\u0004[reader.Value];
											}
										}
									}
								}
								else
								{
									while (reader.MoveToNextAttribute())
									{
										string name4;
										if ((name4 = reader.Name) != null && name4 == "val")
										{
											num2 = \u008C\u008F\u0004.\u0091\u009B\u0004(reader.Value) / 100000.0;
										}
									}
								}
							}
							else
							{
								while (reader.MoveToNextAttribute())
								{
									string name5;
									if ((name5 = reader.Name) != null && name5 == "val")
									{
										num = \u008C\u008F\u0004.\u0090\u009B\u0004(reader.Value);
									}
								}
							}
						}
						else
						{
							while (reader.MoveToNextAttribute())
							{
								string name6;
								if ((name6 = reader.Name) != null && name6 == "val")
								{
									text = reader.Value;
								}
							}
						}
					}
					else
					{
						while (reader.MoveToNextAttribute())
						{
							string name7;
							if ((name7 = reader.Name) != null && !(name7 == "val") && name7 == "lastClr")
							{
								text = reader.Value;
							}
						}
					}
				}
			}
			return Color.Transparent;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0001C91C File Offset: 0x0001911C
		internal static void \u0086\u009B\u0004(XmlReader reader)
		{
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0001C920 File Offset: 0x00019120
		private string \u0087\u009B\u0004(string path)
		{
			StringBuilder stringBuilder = new StringBuilder(path);
			stringBuilder.Replace("%20", " ");
			return stringBuilder.ToString();
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0001C94C File Offset: 0x0001914C
		private static XLAlignHorzEnum \u0088\u009B\u0004(string alignment)
		{
			string key;
			switch (key = alignment.ToLower())
			{
			case "none":
				return XLAlignHorzEnum.Undefined;
			case "left":
				return XLAlignHorzEnum.Left;
			case "right":
				return XLAlignHorzEnum.Right;
			case "center":
				return XLAlignHorzEnum.Center;
			case "justify":
				return XLAlignHorzEnum.Justify;
			case "fill":
				return XLAlignHorzEnum.Fill;
			case "general":
				return XLAlignHorzEnum.General;
			case "centercontinuous":
				return XLAlignHorzEnum.Selection;
			case "distributed":
				return (XLAlignHorzEnum)7;
			}
			return XLAlignHorzEnum.Undefined;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0001CA3C File Offset: 0x0001923C
		private static XLAlignVertEnum \u0089\u009B\u0004(string alignment)
		{
			string a;
			if ((a = alignment.ToLower()) != null)
			{
				if (a == "none")
				{
					return XLAlignVertEnum.Undefined;
				}
				if (a == "top")
				{
					return XLAlignVertEnum.Top;
				}
				if (a == "bottom")
				{
					return XLAlignVertEnum.Bottom;
				}
				if (a == "center")
				{
					return XLAlignVertEnum.Center;
				}
				if (a == "justify")
				{
					return XLAlignVertEnum.Justify;
				}
			}
			return XLAlignVertEnum.Undefined;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0001CAA4 File Offset: 0x000192A4
		private static XLPatternEnum \u008A\u009B\u0004(string pattern)
		{
			switch (pattern)
			{
			case "none":
				return XLPatternEnum.None;
			case "solid":
				return XLPatternEnum.Solid;
			case "mediumGray":
				return XLPatternEnum.Gray50;
			case "darkGray":
				return XLPatternEnum.Gray75;
			case "lightGray":
				return XLPatternEnum.Gray25;
			case "darkHorizontal":
				return XLPatternEnum.HorizontalStripe;
			case "darkVertical":
				return XLPatternEnum.VerticalStripe;
			case "darkDown":
				return XLPatternEnum.ReverseDiagonalStripe;
			case "darkUp":
				return XLPatternEnum.DiagonalStripe;
			case "darkGrid":
				return XLPatternEnum.DiagonalCrosshatch;
			case "darkTrellis":
				return XLPatternEnum.ThickDiagonalCrosshatch;
			case "lightHorizontal":
				return XLPatternEnum.ThinHorizontalStripe;
			case "lightVertical":
				return XLPatternEnum.ThinVerticalStripe;
			case "lightDown":
				return XLPatternEnum.ThinReverseDiagonalStripe;
			case "lightUp":
				return XLPatternEnum.ThinDiagonalStripe;
			case "lightGrid":
				return XLPatternEnum.ThinHorizontalCrosshatch;
			case "lightTrellis":
				return XLPatternEnum.ThinDiagonalCrosshatch;
			case "gray0625":
				return XLPatternEnum.Gray06;
			case "gray125":
				return XLPatternEnum.Gray12;
			}
			return XLPatternEnum.None;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0001CC5C File Offset: 0x0001945C
		private static XLLineStyleEnum \u008B\u009B\u0004(string lineStyle)
		{
			switch (lineStyle)
			{
			case "none":
				return XLLineStyleEnum.None;
			case "thin":
				return XLLineStyleEnum.Thin;
			case "medium":
				return XLLineStyleEnum.Medium;
			case "dashed":
				return XLLineStyleEnum.Dashed;
			case "dotted":
				return XLLineStyleEnum.Dotted;
			case "thick":
				return XLLineStyleEnum.Thick;
			case "double":
				return XLLineStyleEnum.Double;
			case "hair":
				return XLLineStyleEnum.Hair;
			case "mediumDashed":
				return XLLineStyleEnum.MediumDashed;
			case "dashDot":
				return XLLineStyleEnum.ThinDashDotted;
			case "mediumDashDot":
				return XLLineStyleEnum.MediumDashDotted;
			case "dashDotDot":
				return XLLineStyleEnum.ThinDashDotDotted;
			case "mediumDashDotDot":
				return XLLineStyleEnum.MediumDashDotDotted;
			case "slantDashDot":
				return XLLineStyleEnum.SlantedMediumDashDotted;
			}
			return XLLineStyleEnum.None;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0001CDAC File Offset: 0x000195AC
		private static XLShapeLineStyleEnum \u008C\u009B\u0004(string lineStyle)
		{
			if (lineStyle != null)
			{
				if (lineStyle == "sng")
				{
					return XLShapeLineStyleEnum.Simple;
				}
				if (lineStyle == "dbl")
				{
					return XLShapeLineStyleEnum.Double;
				}
				if (lineStyle == "thickThin")
				{
					return XLShapeLineStyleEnum.ThickThin;
				}
				if (lineStyle == "thinThick")
				{
					return XLShapeLineStyleEnum.ThinThick;
				}
				if (lineStyle == "tri")
				{
					return XLShapeLineStyleEnum.Triple;
				}
			}
			return XLShapeLineStyleEnum.Simple;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0001CE0C File Offset: 0x0001960C
		private static XLShapeDashedLineStyleEnum \u008D\u009B\u0004(string lineStyle)
		{
			switch (lineStyle)
			{
			case "solid":
				return XLShapeDashedLineStyleEnum.Solid;
			case "sysDash":
				return XLShapeDashedLineStyleEnum.Dash;
			case "sysDot":
				return XLShapeDashedLineStyleEnum.Dot;
			case "sysDashDot":
				return XLShapeDashedLineStyleEnum.DashDot;
			case "sysDashDotDot":
				return XLShapeDashedLineStyleEnum.DashDotDot;
			case "dot":
				return XLShapeDashedLineStyleEnum.SquareDot;
			case "dash":
				return XLShapeDashedLineStyleEnum.ShortDash;
			case "lgDash":
				return XLShapeDashedLineStyleEnum.LongDash;
			case "dashDot":
				return XLShapeDashedLineStyleEnum.ShortDashDot;
			case "lgDashDot":
				return XLShapeDashedLineStyleEnum.LongDashDot;
			case "lgDashDotDot":
				return XLShapeDashedLineStyleEnum.LongDashDotDot;
			}
			return XLShapeDashedLineStyleEnum.Solid;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0001CF20 File Offset: 0x00019720
		internal static void \u008E\u009B\u0004(string a1format, out int row, out int col)
		{
			int num;
			int num2;
			\u008C\u008F\u0004.\u008E\u009B\u0004(a1format, out row, out col, out num, out num2);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0001CF3C File Offset: 0x0001973C
		internal static void \u008E\u009B\u0004(string a1format, out int row, out int col, out int rows, out int cols)
		{
			rows = (cols = (row = (col = 0)));
			\u008C\u008F\u0004.\u0014\u009B\u0004(a1format != null && a1format.Length > 0);
			\u0095\u008F\u0004 u0095_u008F_u = new \u0095\u008F\u0004(a1format);
			\u0094\u008F\u0004[] array = u0095_u008F_u.CellReferences;
			\u008C\u008F\u0004.\u0014\u009B\u0004(array.Length > 0 && array.Length <= 2);
			col = array[0].Column;
			row = array[0].Row;
			rows = (cols = 1);
			if (array.Length > 1)
			{
				cols = array[1].Column - col + 1;
				rows = array[1].Row - row + 1;
				\u008C\u008F\u0004.\u0014\u009B\u0004(rows >= 1 && cols >= 1);
			}
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0001CFF4 File Offset: 0x000197F4
		private static DateTime \u008F\u009B\u0004(string value)
		{
			DateTime result = DateTime.Now;
			try
			{
				result = DateTime.ParseExact(value.Replace('T', ' ').Trim(), "u", CultureInfo.InvariantCulture);
			}
			catch
			{
				\u008C\u008F\u0004.\u0014\u009B\u0004(false);
			}
			return result;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0001D044 File Offset: 0x00019844
		private static int \u0090\u009B\u0004(string value)
		{
			return \u008C\u008F\u0004.\u0090\u009B\u0004(value, 10);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0001D050 File Offset: 0x00019850
		private static int \u0090\u009B\u0004(string value, int fromBase)
		{
			long num = 0L;
			try
			{
				num = Convert.ToInt64(value, fromBase);
			}
			catch
			{
				\u008C\u008F\u0004.\u0014\u009B\u0004(false);
			}
			return (int)num;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001D088 File Offset: 0x00019888
		private static double \u0091\u009B\u0004(string value)
		{
			double result = 0.0;
			try
			{
				result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			}
			catch
			{
				\u008C\u008F\u0004.\u0014\u009B\u0004(false);
			}
			return result;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0001D0C8 File Offset: 0x000198C8
		private static Color \u0092\u009B\u0004(int theme)
		{
			switch (theme)
			{
			case 0:
				return Color.White;
			case 1:
				return Color.Black;
			case 2:
				return Color.FromArgb(255, 238, 236, 225);
			case 3:
				return Color.FromArgb(255, 31, 73, 125);
			case 4:
				return Color.FromArgb(255, 79, 129, 189);
			case 5:
				return Color.FromArgb(255, 192, 80, 77);
			case 6:
				return Color.FromArgb(255, 155, 187, 89);
			case 7:
				return Color.FromArgb(255, 128, 100, 162);
			case 8:
				return Color.FromArgb(255, 75, 172, 198);
			case 9:
				return Color.FromArgb(255, 247, 150, 70);
			case 10:
				return Color.FromArgb(255, 0, 72, 255);
			default:
				return Color.White;
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001D1E4 File Offset: 0x000199E4
		private static Color \u0093\u009B\u0004(Color clearColor, double tint)
		{
			if (tint == 0.0 || double.IsNaN(tint))
			{
				return clearColor;
			}
			int num = (int)clearColor.A;
			int num2 = (int)clearColor.R;
			int num3 = (int)clearColor.G;
			int num4 = (int)clearColor.B;
			if (tint > 0.0)
			{
				num2 = (int)Math.Round(255.0 - (1.0 - tint) * (double)(255 - num2));
				num3 = (int)Math.Round(255.0 - (1.0 - tint) * (double)(255 - num3));
				num4 = (int)Math.Round(255.0 - (1.0 - tint) * (double)(255 - num4));
			}
			else
			{
				num = (int)Math.Round((1.0 + tint) * (double)num);
				num2 = (int)Math.Round((1.0 + tint) * (double)num2);
				num3 = (int)Math.Round((1.0 + tint) * (double)num3);
				num4 = (int)Math.Round((1.0 + tint) * (double)num4);
			}
			Bitmap bitmap = new Bitmap(1, 1);
			Color pixel;
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				Rectangle rect = new Rectangle(0, 0, 2, 2);
				graphics.FillRectangle(Brushes.White, rect);
				using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(num, num2, num3, num4)))
				{
					graphics.FillRectangle(solidBrush, rect);
				}
				pixel = bitmap.GetPixel(0, 0);
			}
			return pixel;
		}

		// Token: 0x040002DE RID: 734
		private Dictionary<string, Dictionary<int, string>> \u0001;

		// Token: 0x040002DF RID: 735
		private Dictionary<string, string> \u0002;

		// Token: 0x040002E0 RID: 736
		private Dictionary<string, string> \u0003;

		// Token: 0x040002E1 RID: 737
		private Dictionary<string, Color> \u0004;

		// Token: 0x040002E2 RID: 738
		private Dictionary<string, Image> \u0005;

		// Token: 0x040002E3 RID: 739
		private List<string> \u0006;

		// Token: 0x040002E4 RID: 740
		private \u0083\u0083\u0002 \u0007;

		// Token: 0x040002E5 RID: 741
		private C1XLBook \u0008;
	}
}
