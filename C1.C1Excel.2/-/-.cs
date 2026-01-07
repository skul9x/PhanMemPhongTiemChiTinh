using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using C1.C1Excel;
using \u0080\u0083\u0002;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000041 RID: 65
	internal class \u008D\u008F\u0004
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0001D384 File Offset: 0x00019B84
		public \u008D\u008F\u0004(C1XLBook book)
		{
			this.\u0019 = new Dictionary<int, string>();
			this.\u0018 = new Dictionary<string, List<string>>();
			this.\u0017 = new Dictionary<string, string>();
			this.\u0017.Add("rels", "application/vnd.openxmlformats-package.relationships+xml");
			this.\u0017.Add("xml", "application/xml");
			this.\u001B = book;
			this.\u001C = "xl";
			this.\u0018.Add(this.\u001C, new List<string>());
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001D40C File Offset: 0x00019C0C
		public void Save(string fileName)
		{
			using (\u0083\u0083\u0002 u0083_u0083_u = new \u0083\u0083\u0002(fileName, true))
			{
				u0083_u0083_u.CompressionLevel = \u0088\u0083\u0002.\u0003;
				this.Save(u0083_u0083_u);
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0001D44C File Offset: 0x00019C4C
		public void Save(Stream stream)
		{
			this.Save(new \u0083\u0083\u0002(stream, true)
			{
				CompressionLevel = \u0088\u0083\u0002.\u0003
			});
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0001D470 File Offset: 0x00019C70
		public void Save(\u0083\u0083\u0002 zipFile)
		{
			if (this.\u001B.Sheets.Count == 0)
			{
				C1XLBook.\u008F("Cannot save empty book (need at least one sheet).", true);
			}
			bool chain = false;
			bool sst = false;
			this.\u001A = zipFile;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream))
				{
					this.\u0001\u009C\u0004(xmlWriter);
					xmlWriter.Flush();
					memoryStream.Position = 3L;
					zipFile.Entries.Add(memoryStream, "_rels\\.rels");
				}
			}
			using (MemoryStream memoryStream2 = new MemoryStream())
			{
				using (XmlWriter xmlWriter2 = XmlWriter.Create(memoryStream2))
				{
					this.\u0002\u009C\u0004(xmlWriter2);
					xmlWriter2.Flush();
					memoryStream2.Position = 3L;
					zipFile.Entries.Add(memoryStream2, "docProps\\app.xml");
				}
			}
			using (MemoryStream memoryStream3 = new MemoryStream())
			{
				using (XmlWriter xmlWriter3 = XmlWriter.Create(memoryStream3))
				{
					this.\u0003\u009C\u0004(xmlWriter3);
					xmlWriter3.Flush();
					memoryStream3.Position = 3L;
					zipFile.Entries.Add(memoryStream3, "docProps\\core.xml");
				}
			}
			using (MemoryStream memoryStream4 = new MemoryStream())
			{
				using (XmlWriter xmlWriter4 = XmlWriter.Create(memoryStream4))
				{
					this.\u0008\u009C\u0004(xmlWriter4);
					xmlWriter4.Flush();
					memoryStream4.Position = 3L;
					zipFile.Entries.Add(memoryStream4, "xl\\workbook.xml");
				}
			}
			using (MemoryStream memoryStream5 = new MemoryStream())
			{
				using (XmlWriter xmlWriter5 = XmlWriter.Create(memoryStream5))
				{
					this.\u0005\u009C\u0004(xmlWriter5);
					xmlWriter5.Flush();
					memoryStream5.Position = 3L;
					zipFile.Entries.Add(memoryStream5, "xl\\theme\\theme1.xml");
				}
			}
			string tempFileName = Path.GetTempFileName();
			for (int i = 0; i < this.\u001B.Sheets.Count; i++)
			{
				string u001C = this.\u001C;
				this.\u001C = "sheet" + (i + 1).ToString();
				XLSheet xlsheet = this.\u001B.Sheets[i];
				List<\u008D\u008F\u0004.\u008E\u008F\u0004> list = null;
				using (FileStream fileStream = new FileStream(tempFileName, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))
				{
					using (XmlWriter xmlWriter6 = new XmlTextWriter(fileStream, Encoding.UTF8))
					{
						list = this.\u0083\u0096\u0004(xmlWriter6, xlsheet);
						xmlWriter6.Flush();
						fileStream.Position = 3L;
						this.\u0018[u001C].Add("worksheets/" + this.\u001C + ".xml");
						zipFile.Entries.Add(fileStream, "xl\\worksheets\\" + this.\u001C + ".xml");
					}
				}
				if (xlsheet.Shapes.Count > 0)
				{
					string u001C2 = this.\u001C;
					int num = 0;
					foreach (string text in this.\u0018.Keys)
					{
						if (text.StartsWith("drawing"))
						{
							num++;
						}
					}
					this.\u001C = "drawing" + (num + 1).ToString();
					this.\u0018.Add(this.\u001C, new List<string>());
					list.Add(new \u008D\u008F\u0004.\u008E\u008F\u0004(string.Format("../drawings/{0}.xml", this.\u001C), 0, 0));
					List<\u008D\u008F\u0004.\u008E\u008F\u0004> list2 = null;
					using (FileStream fileStream2 = new FileStream(tempFileName, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))
					{
						using (XmlWriter xmlWriter7 = new XmlTextWriter(fileStream2, Encoding.UTF8))
						{
							list2 = this.\u0010\u009C\u0004(xmlWriter7, xlsheet);
							xmlWriter7.Flush();
							fileStream2.Position = 3L;
							this.\u0018[u001C].Add("drawings/" + this.\u001C + ".xml");
							zipFile.Entries.Add(fileStream2, "xl\\drawings\\" + this.\u001C + ".xml");
						}
					}
					if (list2 != null && list2.Count > 0)
					{
						using (MemoryStream memoryStream6 = new MemoryStream())
						{
							using (XmlWriter xmlWriter8 = new XmlTextWriter(memoryStream6, Encoding.UTF8))
							{
								this.\u0011\u009C\u0004(xmlWriter8, list2);
								xmlWriter8.Flush();
								memoryStream6.Position = 3L;
								zipFile.Entries.Add(memoryStream6, "xl\\drawings\\_rels\\" + this.\u001C + ".xml.rels");
							}
						}
					}
					this.\u001C = u001C2;
				}
				if (xlsheet.HasDrawingEx)
				{
					string u001C3 = this.\u001C;
					int num2 = 0;
					foreach (string text2 in this.\u0018.Keys)
					{
						if (text2.StartsWith("vmlDrawing"))
						{
							num2++;
						}
					}
					this.\u001C = "vmlDrawing" + (num2 + 1).ToString();
					this.\u0018.Add(this.\u001C, new List<string>());
					list.Add(new \u008D\u008F\u0004.\u008E\u008F\u0004(string.Format("../drawings/{0}.vml", this.\u001C), 0, 0));
					List<\u008D\u008F\u0004.\u008E\u008F\u0004> list3 = null;
					if (!this.\u0017.ContainsKey("vml"))
					{
						this.\u0017.Add("vml", "application/vnd.openxmlformats-officedocument.vmlDrawing");
					}
					using (MemoryStream memoryStream7 = new MemoryStream())
					{
						using (XmlWriter xmlWriter9 = new XmlTextWriter(memoryStream7, Encoding.UTF8))
						{
							list3 = this.\u0012\u009C\u0004(xmlWriter9, xlsheet, false);
							xmlWriter9.Flush();
							memoryStream7.Position = 3L;
							zipFile.Entries.Add(memoryStream7, "xl\\drawings\\" + this.\u001C + ".vml");
						}
					}
					if (list3 != null && list3.Count > 0)
					{
						using (MemoryStream memoryStream8 = new MemoryStream())
						{
							using (XmlWriter xmlWriter10 = new XmlTextWriter(memoryStream8, Encoding.UTF8))
							{
								this.\u0011\u009C\u0004(xmlWriter10, list3);
								xmlWriter10.Flush();
								memoryStream8.Position = 3L;
								zipFile.Entries.Add(memoryStream8, "xl\\drawings\\_rels\\" + this.\u001C + ".vml.rels");
							}
						}
					}
					this.\u001C = u001C3;
				}
				if (list != null && list.Count > 0)
				{
					using (MemoryStream memoryStream9 = new MemoryStream())
					{
						using (XmlWriter xmlWriter11 = XmlWriter.Create(memoryStream9))
						{
							this.\u000F\u009C\u0004(xmlWriter11, list);
							xmlWriter11.Flush();
							memoryStream9.Position = 3L;
							zipFile.Entries.Add(memoryStream9, "xl\\worksheets\\_rels\\" + this.\u001C + ".xml.rels");
						}
					}
				}
				this.\u001C = u001C;
			}
			File.Delete(tempFileName);
			using (MemoryStream memoryStream10 = new MemoryStream())
			{
				using (XmlWriter xmlWriter12 = XmlWriter.Create(memoryStream10))
				{
					this.\u0007\u009C\u0004(xmlWriter12);
					xmlWriter12.Flush();
					memoryStream10.Position = 3L;
					zipFile.Entries.Add(memoryStream10, "xl\\styles.xml");
				}
			}
			if (this.\u001B.\u0006.Count > 0)
			{
				using (MemoryStream memoryStream11 = new MemoryStream())
				{
					using (XmlWriter xmlWriter13 = XmlWriter.Create(memoryStream11))
					{
						this.\u0013\u009C\u0004(xmlWriter13);
						xmlWriter13.Flush();
						memoryStream11.Position = 3L;
						this.\u0018[this.\u001C].Add("sharedStrings.xml");
						zipFile.Entries.Add(memoryStream11, "xl\\sharedStrings.xml");
						sst = true;
					}
				}
			}
			using (MemoryStream memoryStream12 = new MemoryStream())
			{
				using (XmlWriter xmlWriter14 = XmlWriter.Create(memoryStream12))
				{
					this.\u000E\u009C\u0004(xmlWriter14, chain, sst);
					xmlWriter14.Flush();
					memoryStream12.Position = 3L;
					zipFile.Entries.Add(memoryStream12, "xl\\_rels\\workbook.xml.rels");
				}
			}
			using (MemoryStream memoryStream13 = new MemoryStream())
			{
				using (XmlWriter xmlWriter15 = XmlWriter.Create(memoryStream13))
				{
					this.\u0004\u009C\u0004(xmlWriter15);
					xmlWriter15.Flush();
					memoryStream13.Position = 3L;
					zipFile.Entries.Add(memoryStream13, "[Content_Types].xml");
				}
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001E008 File Offset: 0x0001A808
		private static bool \u0094\u009B\u0004(XLStyle s1, XLStyle s2)
		{
			return !(s1.ForeColor != s2.ForeColor) && ((s1.Font == null && s2.Font == null) || (s1.Font != null && s2.Font != null && s1.Font.Equals(s2.Font)));
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0001E064 File Offset: 0x0001A864
		private static bool \u0095\u009B\u0004(XLStyle s1, XLStyle s2)
		{
			return s1.BackPattern == s2.BackPattern && s1.PatternColor == s2.PatternColor && s1.BackColor == s2.BackColor;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0001E0A0 File Offset: 0x0001A8A0
		private static bool \u0096\u009B\u0004(XLStyle s1, XLStyle s2)
		{
			return s1.BorderLeft == s2.BorderLeft && s1.BorderColorLeft == s2.BorderColorLeft && s1.BorderRight == s2.BorderRight && s1.BorderColorRight == s2.BorderColorRight && s1.BorderTop == s2.BorderTop && s1.BorderColorTop == s2.BorderColorTop && s1.BorderBottom == s2.BorderBottom && s1.BorderColorBottom == s2.BorderColorBottom && s1.Diagonal == s2.Diagonal && s1.DiagonalStyle == s2.DiagonalStyle && s1.DiagonalColor == s2.DiagonalColor;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0001E16C File Offset: 0x0001A96C
		private static string \u0097\u009B\u0004(XLAlignHorzEnum alignment)
		{
			switch (alignment)
			{
			case XLAlignHorzEnum.Undefined:
				return "none";
			case XLAlignHorzEnum.General:
				return "general";
			case XLAlignHorzEnum.Left:
				return "left";
			case XLAlignHorzEnum.Center:
				return "center";
			case XLAlignHorzEnum.Right:
				return "right";
			case XLAlignHorzEnum.Fill:
				return "fill";
			case XLAlignHorzEnum.Justify:
				return "justify";
			case XLAlignHorzEnum.Selection:
				return "centerContinuous";
			case (XLAlignHorzEnum)7:
				return "distributed";
			default:
				return "none";
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0001E1E4 File Offset: 0x0001A9E4
		private static string \u0097\u009B\u0004(XLAlignVertEnum alignment)
		{
			switch (alignment)
			{
			case XLAlignVertEnum.Undefined:
				return "none";
			case XLAlignVertEnum.Top:
				return "top";
			case XLAlignVertEnum.Center:
				return "center";
			case XLAlignVertEnum.Bottom:
				return "bottom";
			case XLAlignVertEnum.Justify:
				return "justify";
			default:
				return "none";
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0001E234 File Offset: 0x0001AA34
		private static string \u0098\u009B\u0004(XLPatternEnum pattern)
		{
			switch (pattern)
			{
			case XLPatternEnum.None:
				return "none";
			case XLPatternEnum.Solid:
				return "solid";
			case XLPatternEnum.Gray50:
				return "mediumGray";
			case XLPatternEnum.Gray75:
				return "darkGray";
			case XLPatternEnum.Gray25:
				return "lightGray";
			case XLPatternEnum.HorizontalStripe:
				return "darkHorizontal";
			case XLPatternEnum.VerticalStripe:
				return "darkVertical";
			case XLPatternEnum.ReverseDiagonalStripe:
				return "darkDown";
			case XLPatternEnum.DiagonalStripe:
				return "darkUp";
			case XLPatternEnum.DiagonalCrosshatch:
				return "darkGrid";
			case XLPatternEnum.ThickDiagonalCrosshatch:
				return "darkTrellis";
			case XLPatternEnum.ThinHorizontalStripe:
				return "lightHorizontal";
			case XLPatternEnum.ThinVerticalStripe:
				return "lightVertical";
			case XLPatternEnum.ThinReverseDiagonalStripe:
				return "lightDown";
			case XLPatternEnum.ThinDiagonalStripe:
				return "lightUp";
			case XLPatternEnum.ThinHorizontalCrosshatch:
				return "lightGrid";
			case XLPatternEnum.ThinDiagonalCrosshatch:
				return "lightTrellis";
			case XLPatternEnum.Gray12:
				return "gray125";
			case XLPatternEnum.Gray06:
				return "gray0625";
			default:
				return "none";
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0001E310 File Offset: 0x0001AB10
		private static string \u0099\u009B\u0004(XLLineStyleEnum lineStyle)
		{
			switch (lineStyle)
			{
			case XLLineStyleEnum.None:
				return "none";
			case XLLineStyleEnum.Thin:
				return "thin";
			case XLLineStyleEnum.Medium:
				return "medium";
			case XLLineStyleEnum.Dashed:
				return "dashed";
			case XLLineStyleEnum.Dotted:
				return "dotted";
			case XLLineStyleEnum.Thick:
				return "thick";
			case XLLineStyleEnum.Double:
				return "double";
			case XLLineStyleEnum.Hair:
				return "hair";
			case XLLineStyleEnum.MediumDashed:
				return "mediumDashed";
			case XLLineStyleEnum.ThinDashDotted:
				return "dashDot";
			case XLLineStyleEnum.MediumDashDotted:
				return "mediumDashDot";
			case XLLineStyleEnum.ThinDashDotDotted:
				return "dashDotDot";
			case XLLineStyleEnum.MediumDashDotDotted:
				return "mediumDashDotDot";
			case XLLineStyleEnum.SlantedMediumDashDotted:
				return "slantDashDot";
			default:
				return "none";
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0001E3B8 File Offset: 0x0001ABB8
		private static string \u009A\u009B\u0004(XLShapeLineStyleEnum lineStyle)
		{
			switch (lineStyle)
			{
			case XLShapeLineStyleEnum.Simple:
				return "sng";
			case XLShapeLineStyleEnum.Double:
				return "dbl";
			case XLShapeLineStyleEnum.ThickThin:
				return "thickThin";
			case XLShapeLineStyleEnum.ThinThick:
				return "thinThick";
			case XLShapeLineStyleEnum.Triple:
				return "tri";
			default:
				return "";
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0001E408 File Offset: 0x0001AC08
		private static string \u009B\u009B\u0004(XLShapeDashedLineStyleEnum lineStyle)
		{
			switch (lineStyle)
			{
			case XLShapeDashedLineStyleEnum.Solid:
				return "solid";
			case XLShapeDashedLineStyleEnum.Dash:
				return "sysDash";
			case XLShapeDashedLineStyleEnum.Dot:
				return "sysDot";
			case XLShapeDashedLineStyleEnum.DashDot:
				return "sysDashDot";
			case XLShapeDashedLineStyleEnum.DashDotDot:
				return "sysDashDotDot";
			case XLShapeDashedLineStyleEnum.SquareDot:
				return "dot";
			case XLShapeDashedLineStyleEnum.ShortDash:
				return "dash";
			case XLShapeDashedLineStyleEnum.LongDash:
				return "lgDash";
			case XLShapeDashedLineStyleEnum.ShortDashDot:
				return "dashDot";
			case XLShapeDashedLineStyleEnum.LongDashDot:
				return "lgDashDot";
			case XLShapeDashedLineStyleEnum.LongDashDotDot:
				return "lgDashDotDot";
			default:
				return "";
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0001E494 File Offset: 0x0001AC94
		private string \u0087\u009B\u0004(string path)
		{
			StringBuilder stringBuilder = new StringBuilder(path);
			stringBuilder.Replace(" ", "%20");
			return stringBuilder.ToString();
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0001E4C0 File Offset: 0x0001ACC0
		private string \u009C\u009B\u0004(string relation)
		{
			string text = relation;
			if (relation.StartsWith("../") || relation.StartsWith("..\\"))
			{
				text = text.Replace('\\', '/');
				while (text.StartsWith("../"))
				{
					text = text.Substring(3);
				}
			}
			bool flag = false;
			foreach (object obj in ((IEnumerable)this.\u001A.Entries))
			{
				\u0081\u0083\u0002 u0081_u0083_u = (\u0081\u0083\u0002)obj;
				if (u0081_u0083_u.FileName.EndsWith(text))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (char c in relation)
				{
					if (char.IsDigit(c) || (c == '.' && stringBuilder.Length > 0))
					{
						break;
					}
					if (c == '.' || c == '/' || c == '\\')
					{
						stringBuilder.Remove(0, stringBuilder.Length);
					}
					else
					{
						stringBuilder.Append(c);
					}
				}
				return stringBuilder.ToString();
			}
			return "hyperlink";
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0001E5EC File Offset: 0x0001ADEC
		private static string \u009D\u009B\u0004(DateTime dt)
		{
			StringBuilder stringBuilder = new StringBuilder(dt.ToUniversalTime().ToString("u"));
			stringBuilder.Replace(' ', 'T');
			return stringBuilder.ToString();
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0001E624 File Offset: 0x0001AE24
		private static string \u009E\u009B\u0004(int row, int col)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = col;
			for (;;)
			{
				char c = (char)(num % 26 + 65);
				stringBuilder.Insert(0, new string(c, 1));
				num /= 26;
				if (num == 0)
				{
					break;
				}
				num--;
			}
			stringBuilder.Append(row + 1);
			return stringBuilder.ToString();
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0001E670 File Offset: 0x0001AE70
		private static bool \u009F\u009B\u0004(string hlink, C1XLBook book)
		{
			string[] array = hlink.Split(new char[]
			{
				'!'
			});
			return array.Length == 2 && book.Sheets.Contains(array[0]);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0001E6AC File Offset: 0x0001AEAC
		private static string \u0083\u0097\u0015(XLNamedRange nr)
		{
			if (nr.IsBuiltInName)
			{
				return string.Format("_xlnm.{0}", XLNamedRange.\u0016\u0003\u0005((int)nr.\u0011));
			}
			return nr.Name.Replace(' ', '_');
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0001E6DC File Offset: 0x0001AEDC
		private void \u0001\u009C\u0004(XmlWriter writer)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement(string.Empty, "Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
			writer.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/package/2006/relationships");
			string[,] array = new string[3, 2];
			array[0, 0] = "docProps/app.xml";
			array[0, 1] = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties";
			array[1, 0] = "docProps/core.xml";
			array[1, 1] = "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties";
			array[2, 0] = "xl/workbook.xml";
			array[2, 1] = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";
			string[,] array2 = array;
			int length = array2.GetLength(0);
			for (int i = 0; i < length; i++)
			{
				writer.WriteStartElement("Relationship");
				writer.WriteAttributeString("Id", "rId" + (length - i).ToString());
				writer.WriteAttributeString("Type", array2[i, 1]);
				writer.WriteAttributeString("Target", array2[i, 0]);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0001E7F0 File Offset: 0x0001AFF0
		private void \u0002\u009C\u0004(XmlWriter writer)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement(string.Empty, "Properties", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties");
			writer.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties");
			writer.WriteAttributeString("xmlns", "vt", null, "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			writer.WriteStartElement("Application");
			writer.WriteString("ComponentOne Excel");
			writer.WriteEndElement();
			writer.WriteStartElement("DocSecurity");
			writer.WriteString("0");
			writer.WriteEndElement();
			writer.WriteStartElement("ScaleCrop");
			writer.WriteString("false");
			writer.WriteEndElement();
			writer.WriteStartElement("HeadingPairs");
			writer.WriteStartElement("vector", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			writer.WriteAttributeString("size", "2");
			writer.WriteAttributeString("baseType", "variant");
			writer.WriteStartElement("variant", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			writer.WriteStartElement("lpstr", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			writer.WriteString("Worksheets");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("variant", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			writer.WriteStartElement("i4", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			writer.WriteString(this.\u001B.Sheets.Count.ToString());
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("TitlesOfParts");
			writer.WriteStartElement("vector", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			writer.WriteAttributeString("size", this.\u001B.Sheets.Count.ToString());
			writer.WriteAttributeString("baseType", "lpstr");
			foreach (object obj in ((IEnumerable)this.\u001B.Sheets))
			{
				XLSheet xlsheet = (XLSheet)obj;
				writer.WriteStartElement("lpstr", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
				writer.WriteString(xlsheet.Name);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("Company");
			writer.WriteString(Environment.UserDomainName);
			writer.WriteEndElement();
			writer.WriteStartElement("LinksUpToDate");
			writer.WriteString("false");
			writer.WriteEndElement();
			writer.WriteStartElement("SharedDoc");
			writer.WriteString("false");
			writer.WriteEndElement();
			writer.WriteStartElement("HyperlinksChanged");
			writer.WriteString("false");
			writer.WriteEndElement();
			writer.WriteStartElement("AppVersion");
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string[] array = executingAssembly.FullName.Split(new char[]
			{
				','
			});
			string text = "2.0000";
			if (array.Length > 1)
			{
				array = array[1].Trim().Split(new char[]
				{
					'='
				});
				if (array.Length > 1)
				{
					array = array[1].Trim().Split(new char[]
					{
						'.'
					});
					if (array.Length > 1)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(array[0]).Append('.');
						for (int i = 1; i < array.Length; i++)
						{
							stringBuilder.Append(array[i]);
						}
						try
						{
							text = Convert.ToDecimal(stringBuilder.ToString(), CultureInfo.InvariantCulture).ToString("0.0000", CultureInfo.InvariantCulture);
						}
						catch
						{
						}
					}
				}
			}
			writer.WriteString(text);
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0001EBB4 File Offset: 0x0001B3B4
		private void \u0003\u009C\u0004(XmlWriter writer)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement("cp", "coreProperties", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
			writer.WriteAttributeString("xmlns", "cp", null, "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
			writer.WriteAttributeString("xmlns", "dc", null, "http://purl.org/dc/elements/1.1/");
			writer.WriteAttributeString("xmlns", "dcterms", null, "http://purl.org/dc/terms/");
			writer.WriteAttributeString("xmlns", "dcmitype", null, "http://purl.org/dc/dcmitype/");
			writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
			writer.WriteStartElement("creator", "http://purl.org/dc/elements/1.1/");
			writer.WriteString("ComponentOne Excel");
			writer.WriteEndElement();
			writer.WriteStartElement("lastModifiedBy", "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
			writer.WriteString(string.IsNullOrEmpty(this.\u001B.Author) ? "Oleg" : this.\u001B.Author);
			writer.WriteEndElement();
			DateTime now = DateTime.Now;
			writer.WriteStartElement("created", "http://purl.org/dc/terms/");
			writer.WriteAttributeString("xsi", "type", "http://www.w3.org/2001/XMLSchema-instance", "dcterms:W3CDTF");
			writer.WriteString(\u008D\u008F\u0004.\u009D\u009B\u0004(now));
			writer.WriteEndElement();
			writer.WriteStartElement("modified", "http://purl.org/dc/terms/");
			writer.WriteAttributeString("xsi", "type", "http://www.w3.org/2001/XMLSchema-instance", "dcterms:W3CDTF");
			writer.WriteString(\u008D\u008F\u0004.\u009D\u009B\u0004(now));
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0001ED44 File Offset: 0x0001B544
		private string \u0083\u001F\u0003(Image img, ImageFormat imgFormat)
		{
			if (this.\u0019.ContainsKey(img.GetHashCode()))
			{
				return this.\u0019[img.GetHashCode()];
			}
			string text = \u008D\u008F\u0004.\u0016\u009C\u0004(imgFormat);
			if (!this.\u0017.ContainsKey(text))
			{
				this.\u0017.Add(text, "image/" + text);
			}
			string str = string.Format("media/image{0}.{1}", 1 + this.\u0019.Count, text);
			this.\u0018[this.\u001C].Add("../" + str);
			using (MemoryStream memoryStream = new MemoryStream())
			{
				byte[] array = \u008D\u008F\u0004.\u0006\u009B\u0004(img, imgFormat);
				memoryStream.Write(array, 0, array.Length);
				memoryStream.Position = 0L;
				this.\u001A.Entries.Add(memoryStream, "xl\\" + str);
			}
			this.\u0019.Add(img.GetHashCode(), "../" + str);
			return "../" + str;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0001EE64 File Offset: 0x0001B664
		private void \u0004\u009C\u0004(XmlWriter writer)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement(string.Empty, "Types", "http://schemas.openxmlformats.org/package/2006/content-types");
			writer.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/package/2006/content-types");
			writer.WriteStartElement("Override");
			writer.WriteAttributeString("PartName", "/xl/theme/theme1.xml");
			writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument.theme+xml");
			writer.WriteEndElement();
			writer.WriteStartElement("Override");
			writer.WriteAttributeString("PartName", "/xl/styles.xml");
			writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml");
			writer.WriteEndElement();
			foreach (string text in this.\u0017.Keys)
			{
				writer.WriteStartElement("Default");
				writer.WriteAttributeString("Extension", text);
				writer.WriteAttributeString("ContentType", this.\u0017[text]);
				writer.WriteEndElement();
			}
			writer.WriteStartElement("Override");
			writer.WriteAttributeString("PartName", "/xl/workbook.xml");
			writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml");
			writer.WriteEndElement();
			writer.WriteStartElement("Override");
			writer.WriteAttributeString("PartName", "/docProps/app.xml");
			writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument.extended-properties+xml");
			writer.WriteEndElement();
			foreach (string text2 in this.\u0018[this.\u001C])
			{
				string text3 = this.\u009C\u009B\u0004(text2);
				if (!text3.StartsWith("hyperlink") && !text3.Equals("image"))
				{
					if (text3.Equals("sheet"))
					{
						text3 = "worksheet";
					}
					writer.WriteStartElement("Override");
					writer.WriteAttributeString("PartName", "/" + this.\u001C + "/" + text2);
					if (text3.Equals("drawing"))
					{
						writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument." + text3 + "+xml");
					}
					else
					{
						writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml." + text3 + "+xml");
					}
					writer.WriteEndElement();
				}
			}
			writer.WriteStartElement("Override");
			writer.WriteAttributeString("PartName", "/docProps/core.xml");
			writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-package.core-properties+xml");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0001F120 File Offset: 0x0001B920
		private void \u0005\u009C\u0004(XmlWriter writer)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement("a", "theme", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("xmlns", "a", null, "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("name", "Office Theme");
			writer.WriteStartElement("themeElements", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("clrScheme", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("name", "Office");
			writer.WriteStartElement("dk1", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("sysClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "windowText");
			writer.WriteAttributeString("lastClr", "000000");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("lt1", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("sysClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "window");
			writer.WriteAttributeString("lastClr", "FFFFFF");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("dk2", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "1F497D");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("lt2", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "EEECE1");
			writer.WriteEndElement();
			writer.WriteEndElement();
			string[] array = new string[]
			{
				"4F81BD",
				"C0504D",
				"9BBB59",
				"8064A2",
				"4BACC6",
				"F79646"
			};
			for (int i = 0; i < array.Length; i++)
			{
				writer.WriteStartElement("accent" + (i + 1).ToString(), "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("val", array[i]);
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			writer.WriteStartElement("hlink", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "0000FF");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("folHlink", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "800080");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("fontScheme", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("name", "Office");
			string[,] array2 = new string[30, 3];
			array2[0, 0] = "Grek";
			array2[0, 1] = string.Empty;
			array2[0, 2] = string.Empty;
			array2[1, 0] = "Cyrl";
			array2[1, 1] = string.Empty;
			array2[1, 2] = string.Empty;
			array2[2, 0] = "Jpan";
			array2[2, 1] = "ＭＳ Ｐゴシック";
			array2[2, 2] = string.Empty;
			array2[3, 0] = "Hang";
			array2[3, 1] = "맑은 고딕";
			array2[3, 2] = string.Empty;
			array2[4, 0] = "Hans";
			array2[4, 1] = "宋体";
			array2[4, 2] = string.Empty;
			array2[5, 0] = "Hant";
			array2[5, 1] = "微軟正黑體";
			array2[5, 2] = "新細明體";
			array2[6, 0] = "Arab";
			array2[6, 1] = "Times New Roman";
			array2[6, 2] = "Arial";
			array2[7, 0] = "Hebr";
			array2[7, 1] = "Times New Roman";
			array2[7, 2] = "Arial";
			array2[8, 0] = "Thai";
			array2[8, 1] = "Angsana New";
			array2[8, 2] = "Cordia New";
			array2[9, 0] = "Ethi";
			array2[9, 1] = "Nyala";
			array2[9, 2] = string.Empty;
			array2[10, 0] = "Beng";
			array2[10, 1] = "Vrinda";
			array2[10, 2] = string.Empty;
			array2[11, 0] = "Gujr";
			array2[11, 1] = "Shruti";
			array2[11, 2] = string.Empty;
			array2[12, 0] = "Khmr";
			array2[12, 1] = "MoolBoran";
			array2[12, 2] = "DaunPenh";
			array2[13, 0] = "Knda";
			array2[13, 1] = "Tunga";
			array2[13, 2] = string.Empty;
			array2[14, 0] = "Guru";
			array2[14, 1] = "Raavi";
			array2[14, 2] = string.Empty;
			array2[15, 0] = "Cans";
			array2[15, 1] = "Euphemia";
			array2[15, 2] = string.Empty;
			array2[16, 0] = "Cher";
			array2[16, 1] = "Plantagenet Cherokee";
			array2[16, 2] = string.Empty;
			array2[17, 0] = "Yiii";
			array2[17, 1] = "Microsoft Yi Baiti";
			array2[17, 2] = string.Empty;
			array2[18, 0] = "Tibt";
			array2[18, 1] = "Microsoft Himalaya";
			array2[18, 2] = string.Empty;
			array2[19, 0] = "Thaa";
			array2[19, 1] = "MV Boli";
			array2[19, 2] = string.Empty;
			array2[20, 0] = "Deva";
			array2[20, 1] = "Mangal";
			array2[20, 2] = string.Empty;
			array2[21, 0] = "Telu";
			array2[21, 1] = "Gautami";
			array2[21, 2] = string.Empty;
			array2[22, 0] = "Taml";
			array2[22, 1] = "Latha";
			array2[22, 2] = string.Empty;
			array2[23, 0] = "Syrc";
			array2[23, 1] = "Estrangelo Edessa";
			array2[23, 2] = string.Empty;
			array2[24, 0] = "Orya";
			array2[24, 1] = "Kalinga";
			array2[24, 2] = string.Empty;
			array2[25, 0] = "Mlym";
			array2[25, 1] = "Kartika";
			array2[25, 2] = string.Empty;
			array2[26, 0] = "Laoo";
			array2[26, 1] = "DokChampa";
			array2[26, 2] = string.Empty;
			array2[27, 0] = "Sinh";
			array2[27, 1] = "Iskoola Pota";
			array2[27, 2] = string.Empty;
			array2[28, 0] = "Mong";
			array2[28, 1] = "Mongolian Baiti";
			array2[28, 2] = string.Empty;
			array2[29, 0] = "Viet";
			array2[29, 1] = "Times New Roman";
			array2[29, 2] = "Arial";
			string[,] array3 = array2;
			writer.WriteStartElement("majorFont", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("latin", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("typeface", "Cambria");
			writer.WriteEndElement();
			writer.WriteStartElement("ea", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("typeface", string.Empty);
			writer.WriteEndElement();
			writer.WriteStartElement("cs", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("typeface", string.Empty);
			writer.WriteEndElement();
			for (int j = 0; j < array3.GetLength(0); j++)
			{
				writer.WriteStartElement("font", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("script", array3[j, 0]);
				writer.WriteAttributeString("typeface", array3[j, 1]);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteStartElement("minorFont", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("latin", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("typeface", "Calibri");
			writer.WriteEndElement();
			writer.WriteStartElement("ea", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("typeface", string.Empty);
			writer.WriteEndElement();
			writer.WriteStartElement("cs", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("typeface", string.Empty);
			writer.WriteEndElement();
			for (int k = 0; k < array3.GetLength(0); k++)
			{
				writer.WriteStartElement("font", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("script", array3[k, 0]);
				string text = array3[k, 2];
				if (text != string.Empty)
				{
					writer.WriteAttributeString("typeface", text);
				}
				else
				{
					writer.WriteAttributeString("typeface", array3[k, 1]);
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("fmtScheme", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("name", "Office");
			writer.WriteStartElement("fillStyleLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("solidFill", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("schemeClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "phClr");
			writer.WriteEndElement();
			writer.WriteEndElement();
			string[,] array4 = new string[3, 4];
			array4[0, 0] = "0";
			array4[0, 1] = "50000";
			array4[0, 2] = "98000";
			array4[0, 3] = "300000";
			array4[1, 0] = "25000";
			array4[1, 1] = "37000";
			array4[1, 2] = "98000";
			array4[1, 3] = "300000";
			array4[2, 0] = "100000";
			array4[2, 1] = "5000";
			array4[2, 2] = string.Empty;
			array4[2, 3] = "350000";
			string[,] gfills = array4;
			this.\u0006\u009C\u0004(writer, gfills, true);
			string[,] array5 = new string[3, 4];
			array5[0, 0] = "0";
			array5[0, 1] = string.Empty;
			array5[0, 2] = "75000";
			array5[0, 3] = "160000";
			array5[1, 0] = "62000";
			array5[1, 1] = string.Empty;
			array5[1, 2] = string.Empty;
			array5[1, 3] = "125000";
			array5[2, 0] = "100000";
			array5[2, 1] = "80000";
			array5[2, 2] = string.Empty;
			array5[2, 3] = "140000";
			string[,] array6 = array5;
			this.\u0006\u009C\u0004(writer, array6, false);
			writer.WriteEndElement();
			string[,] array7 = new string[3, 2];
			array7[0, 0] = "6350";
			array7[0, 1] = "solid";
			array7[1, 0] = "25400";
			array7[1, 1] = "solid";
			array7[2, 0] = "34925";
			array7[2, 1] = "solid";
			string[,] array8 = array7;
			writer.WriteStartElement("lnStyleLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
			for (int l = 0; l < array6.GetLength(0); l++)
			{
				writer.WriteStartElement("ln", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("w", array8[l, 0]);
				writer.WriteAttributeString("cap", "rnd");
				writer.WriteAttributeString("cmpd", "sng");
				writer.WriteAttributeString("algn", "ctr");
				writer.WriteStartElement("solidFill", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteStartElement("schemeClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("val", "phClr");
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteStartElement("prstDash", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("val", array8[l, 1]);
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			string[,] array9 = new string[3, 13];
			array9[0, 0] = "63500";
			array9[0, 1] = string.Empty;
			array9[0, 2] = string.Empty;
			array9[0, 3] = "25400";
			array9[0, 4] = "5400000";
			array9[0, 5] = string.Empty;
			array9[0, 6] = "43137";
			array9[0, 7] = string.Empty;
			array9[0, 8] = string.Empty;
			array9[0, 9] = string.Empty;
			array9[0, 10] = string.Empty;
			array9[0, 11] = string.Empty;
			array9[0, 12] = string.Empty;
			array9[1, 0] = "50800";
			array9[1, 1] = string.Empty;
			array9[1, 2] = string.Empty;
			array9[1, 3] = "38100";
			array9[1, 4] = "5400000";
			array9[1, 5] = string.Empty;
			array9[1, 6] = "45882";
			array9[1, 7] = "0";
			array9[1, 8] = "16500000";
			array9[1, 9] = "12700";
			array9[1, 10] = "powder";
			array9[1, 11] = string.Empty;
			array9[1, 12] = "50800";
			array9[2, 0] = "12700";
			array9[2, 1] = "25000";
			array9[2, 2] = "28000";
			array9[2, 3] = "38100";
			array9[2, 4] = "5400000";
			array9[2, 5] = "-100000";
			array9[2, 6] = string.Empty;
			array9[2, 7] = "0";
			array9[2, 8] = "0";
			array9[2, 9] = string.Empty;
			array9[2, 10] = string.Empty;
			array9[2, 11] = "139700";
			array9[2, 12] = "38100";
			string[,] array10 = array9;
			writer.WriteStartElement("effectStyleLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
			for (int m = 0; m < array10.GetLength(0); m++)
			{
				writer.WriteStartElement("effectStyle", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteStartElement("effectLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
				string text2 = array10[m, 0];
				string text3 = array10[m, 1];
				string text4 = array10[m, 2];
				string text5 = array10[m, 3];
				string text6 = array10[m, 4];
				string text7 = array10[m, 5];
				writer.WriteStartElement((text3 != string.Empty) ? "reflection" : "outerShdw", "http://schemas.openxmlformats.org/drawingml/2006/main");
				if (text2 != string.Empty)
				{
					writer.WriteAttributeString("blurRad", text2);
				}
				if (text3 != string.Empty)
				{
					writer.WriteAttributeString("stA", text3);
				}
				if (text4 != string.Empty)
				{
					writer.WriteAttributeString("endPos", text4);
				}
				if (text5 != string.Empty)
				{
					writer.WriteAttributeString("dist", text5);
				}
				if (text6 != string.Empty)
				{
					writer.WriteAttributeString("dir", text6);
				}
				if (text7 != string.Empty)
				{
					writer.WriteAttributeString("sy", text7);
				}
				string text8 = array10[m, 6];
				if (text8 != string.Empty)
				{
					writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
					writer.WriteAttributeString("val", "000000");
					writer.WriteStartElement("alpha", "http://schemas.openxmlformats.org/drawingml/2006/main");
					writer.WriteAttributeString("val", text8);
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
				writer.WriteEndElement();
				string text9 = array10[m, 7];
				string text10 = array10[m, 8];
				string text11 = array10[m, 9];
				string text12 = array10[m, 10];
				string text13 = array10[m, 11];
				string text14 = array10[m, 12];
				if (text9 != string.Empty || text10 != string.Empty)
				{
					writer.WriteStartElement("scene3d", "http://schemas.openxmlformats.org/drawingml/2006/main");
					if (text9 != string.Empty)
					{
						writer.WriteStartElement("camera", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("prst", "orthographicFront");
						writer.WriteAttributeString("fov", "0");
						writer.WriteStartElement("rot", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("lat", "0");
						writer.WriteAttributeString("lon", "0");
						writer.WriteAttributeString("rev", text9);
						writer.WriteEndElement();
						writer.WriteEndElement();
					}
					if (text10 != string.Empty)
					{
						writer.WriteStartElement("lightRig", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("rig", (text10 != "0") ? "contrasting" : "threePt");
						writer.WriteAttributeString("dir", "t");
						writer.WriteStartElement("rot", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("lat", "0");
						writer.WriteAttributeString("lon", "0");
						writer.WriteAttributeString("rev", text10);
						writer.WriteEndElement();
						writer.WriteEndElement();
					}
					writer.WriteEndElement();
					writer.WriteStartElement("sp3d", "http://schemas.openxmlformats.org/drawingml/2006/main");
					if (text11 != string.Empty)
					{
						writer.WriteAttributeString("contourW", text11);
					}
					if (text12 != string.Empty)
					{
						writer.WriteAttributeString("prstMaterial", text12);
					}
					writer.WriteStartElement("bevelT", "http://schemas.openxmlformats.org/drawingml/2006/main");
					if (text13 != string.Empty)
					{
						writer.WriteAttributeString("w", text13);
					}
					if (text14 != string.Empty)
					{
						writer.WriteAttributeString("h", text14);
					}
					writer.WriteEndElement();
					writer.WriteStartElement("contourClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
					writer.WriteStartElement("schemeClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
					writer.WriteAttributeString("val", "phClr");
					writer.WriteEndElement();
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteStartElement("bgFillStyleLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("solidFill", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteStartElement("schemeClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("val", "phClr");
			writer.WriteEndElement();
			writer.WriteEndElement();
			string[,] array11 = new string[3, 4];
			array11[0, 0] = "0";
			array11[0, 1] = string.Empty;
			array11[0, 2] = "75000";
			array11[0, 3] = "250000";
			array11[1, 0] = "20000";
			array11[1, 1] = string.Empty;
			array11[1, 2] = "85000";
			array11[1, 3] = "175000";
			array11[2, 0] = "100000";
			array11[2, 1] = "5000";
			array11[2, 2] = string.Empty;
			array11[2, 3] = "350000";
			string[,] gfills2 = array11;
			this.\u0006\u009C\u0004(writer, gfills2, true);
			string[,] array12 = new string[3, 4];
			array12[0, 0] = "0";
			array12[0, 1] = string.Empty;
			array12[0, 2] = "50000";
			array12[0, 3] = "145000";
			array12[1, 0] = "30000";
			array12[1, 1] = string.Empty;
			array12[1, 2] = "65000";
			array12[1, 3] = "155000";
			array12[2, 0] = "100000";
			array12[2, 1] = "60000";
			array12[2, 2] = string.Empty;
			array12[2, 3] = "170000";
			string[,] gfills3 = array12;
			this.\u0006\u009C\u0004(writer, gfills3, true);
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("objectDefaults", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteEndElement();
			writer.WriteStartElement("extraClrSchemeLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000206F4 File Offset: 0x0001CEF4
		private void \u0006\u009C\u0004(XmlWriter writer, string[,] gfills, bool scaled)
		{
			writer.WriteStartElement("gradFill", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("rotWithShape", "1");
			writer.WriteStartElement("gsLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
			for (int i = 0; i < gfills.GetLength(0); i++)
			{
				writer.WriteStartElement("gs", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("pos", gfills[i, 0]);
				writer.WriteStartElement("schemeClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
				writer.WriteAttributeString("val", "phClr");
				if (gfills[i, 1].Length > 0)
				{
					writer.WriteStartElement("tint", "http://schemas.openxmlformats.org/drawingml/2006/main");
					writer.WriteAttributeString("val", gfills[i, 1]);
					writer.WriteEndElement();
				}
				if (gfills[i, 2].Length > 0)
				{
					writer.WriteStartElement("shade", "http://schemas.openxmlformats.org/drawingml/2006/main");
					writer.WriteAttributeString("val", gfills[i, 2]);
					writer.WriteEndElement();
				}
				if (gfills[i, 3].Length > 0)
				{
					writer.WriteStartElement("satMod", "http://schemas.openxmlformats.org/drawingml/2006/main");
					writer.WriteAttributeString("val", gfills[i, 3]);
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteStartElement("lin", "http://schemas.openxmlformats.org/drawingml/2006/main");
			writer.WriteAttributeString("ang", "16200000");
			writer.WriteAttributeString("scaled", scaled ? "1" : "0");
			writer.WriteEndElement();
			writer.WriteEndElement();
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00020890 File Offset: 0x0001D090
		private void \u0007\u009C\u0004(XmlWriter writer)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement("styleSheet", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			int num = 0;
			foreach (short num2 in this.\u001B.\u0005.Keys)
			{
				if (num2 >= 176)
				{
					num++;
				}
			}
			if (num > 0)
			{
				writer.WriteStartElement("numFmts");
				writer.WriteAttributeString("count", num.ToString());
				foreach (short num3 in this.\u001B.\u0005.Keys)
				{
					if (num3 >= 176)
					{
						writer.WriteStartElement("numFmt");
						writer.WriteAttributeString("numFmtId", num3.ToString());
						writer.WriteAttributeString("formatCode", this.\u001B.\u0005[num3]);
						writer.WriteEndElement();
					}
				}
				writer.WriteEndElement();
			}
			List<XLStyle> list = new List<XLStyle>();
			List<XLStyle> list2 = new List<XLStyle>();
			List<XLStyle> list3 = new List<XLStyle>();
			List<XLStyle> list4 = new List<XLStyle>();
			XLStyle item = new XLStyle(this.\u001B);
			XLStyle xlstyle = new XLStyle(this.\u001B);
			xlstyle.BackPattern = XLPatternEnum.Gray12;
			list3.Add(item);
			list3.Add(xlstyle);
			Font font = null;
			foreach (XLStyle xlstyle2 in this.\u001B.\u0007)
			{
				if (!xlstyle2.IsStyleXF)
				{
					list.Add(xlstyle2);
				}
				bool flag = false;
				foreach (XLStyle s in list2)
				{
					if (\u008D\u008F\u0004.\u0094\u009B\u0004(xlstyle2, s))
					{
						flag = true;
						break;
					}
				}
				if ((xlstyle2.Font != null || font != null) && !flag)
				{
					if (font == null)
					{
						font = xlstyle2.Font;
					}
					list2.Add(xlstyle2);
				}
				bool flag2 = false;
				foreach (XLStyle s2 in list3)
				{
					if (\u008D\u008F\u0004.\u0095\u009B\u0004(xlstyle2, s2))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					list3.Add(xlstyle2);
				}
				bool flag3 = false;
				foreach (XLStyle s3 in list4)
				{
					if (\u008D\u008F\u0004.\u0096\u009B\u0004(xlstyle2, s3))
					{
						flag3 = true;
						break;
					}
				}
				if (!flag3)
				{
					list4.Add(xlstyle2);
				}
			}
			writer.WriteStartElement("fonts");
			writer.WriteAttributeString("count", list2.Count.ToString());
			foreach (XLStyle xlstyle3 in list2)
			{
				Font obj = (xlstyle3.Font != null) ? xlstyle3.Font : font;
				for (int i = 0; i < this.\u001B.\u0010.Count; i++)
				{
					\u007F\u008F\u0004 u007F_u008F_u = this.\u001B.\u0010[i];
					if (u007F_u008F_u.Font.Equals(obj))
					{
						this.\u001C\u0003\u0005(writer, u007F_u008F_u, xlstyle3.ForeColor);
						break;
					}
				}
			}
			writer.WriteEndElement();
			writer.WriteStartElement("fills");
			writer.WriteAttributeString("count", list3.Count.ToString());
			foreach (XLStyle xlstyle4 in list3)
			{
				writer.WriteStartElement("fill");
				writer.WriteStartElement("patternFill");
				writer.WriteAttributeString("patternType", \u008D\u008F\u0004.\u0098\u009B\u0004(xlstyle4.BackPattern));
				Color left = (xlstyle4.BackColor != Color.Transparent) ? xlstyle4.BackColor : Color.White;
				if (left != Color.Transparent)
				{
					writer.WriteStartElement("fgColor");
					if (xlstyle4.PatternColor != Color.Transparent)
					{
						writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle4.BackColor));
					}
					else
					{
						int index = (int)XLStyle.\u009D\u009D\u0004(xlstyle4.BackColor);
						if (xlstyle4.BackColor == XLStyle.\u009C\u009D\u0004(index))
						{
							writer.WriteAttributeString("indexed", index.ToString());
						}
						else
						{
							writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle4.BackColor));
						}
					}
					writer.WriteEndElement();
				}
				if (xlstyle4.PatternColor != Color.Transparent)
				{
					writer.WriteStartElement("bgColor");
					int index2 = (int)XLStyle.\u009D\u009D\u0004(xlstyle4.PatternColor);
					if (xlstyle4.PatternColor == XLStyle.\u009C\u009D\u0004(index2))
					{
						writer.WriteAttributeString("indexed", index2.ToString());
					}
					else
					{
						writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle4.PatternColor));
					}
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteStartElement("borders");
			writer.WriteAttributeString("count", list4.Count.ToString());
			foreach (XLStyle xlstyle5 in list4)
			{
				writer.WriteStartElement("border");
				if (xlstyle5.Diagonal != XLDiagonalFlags.None)
				{
					switch (xlstyle5.Diagonal)
					{
					case XLDiagonalFlags.Forward:
						writer.WriteAttributeString("diagonalDown", "1");
						break;
					case XLDiagonalFlags.Backward:
						writer.WriteAttributeString("diagonalUp", "1");
						break;
					}
				}
				writer.WriteStartElement("left");
				if (xlstyle5.BorderLeft != XLLineStyleEnum.None)
				{
					writer.WriteAttributeString("style", \u008D\u008F\u0004.\u0099\u009B\u0004(xlstyle5.BorderLeft));
					if (xlstyle5.BorderColorLeft != Color.Transparent)
					{
						writer.WriteStartElement("color");
						int index3 = (int)XLStyle.\u009D\u009D\u0004(xlstyle5.BorderColorLeft);
						if (xlstyle5.BorderColorLeft == XLStyle.\u009C\u009D\u0004(index3))
						{
							writer.WriteAttributeString("indexed", index3.ToString());
						}
						else
						{
							writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle5.BorderColorLeft));
						}
						writer.WriteEndElement();
					}
				}
				writer.WriteEndElement();
				writer.WriteStartElement("right");
				if (xlstyle5.BorderRight != XLLineStyleEnum.None)
				{
					writer.WriteAttributeString("style", \u008D\u008F\u0004.\u0099\u009B\u0004(xlstyle5.BorderRight));
					if (xlstyle5.BorderColorRight != Color.Transparent)
					{
						writer.WriteStartElement("color");
						int index4 = (int)XLStyle.\u009D\u009D\u0004(xlstyle5.BorderColorRight);
						if (xlstyle5.BorderColorRight == XLStyle.\u009C\u009D\u0004(index4))
						{
							writer.WriteAttributeString("indexed", index4.ToString());
						}
						else
						{
							writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle5.BorderColorRight));
						}
						writer.WriteEndElement();
					}
				}
				writer.WriteEndElement();
				writer.WriteStartElement("top");
				if (xlstyle5.BorderTop != XLLineStyleEnum.None)
				{
					writer.WriteAttributeString("style", \u008D\u008F\u0004.\u0099\u009B\u0004(xlstyle5.BorderTop));
					if (xlstyle5.BorderColorTop != Color.Transparent)
					{
						writer.WriteStartElement("color");
						int index5 = (int)XLStyle.\u009D\u009D\u0004(xlstyle5.BorderColorTop);
						if (xlstyle5.BorderColorTop == XLStyle.\u009C\u009D\u0004(index5))
						{
							writer.WriteAttributeString("indexed", index5.ToString());
						}
						else
						{
							writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle5.BorderColorTop));
						}
						writer.WriteEndElement();
					}
				}
				writer.WriteEndElement();
				writer.WriteStartElement("bottom");
				if (xlstyle5.BorderBottom != XLLineStyleEnum.None)
				{
					writer.WriteAttributeString("style", \u008D\u008F\u0004.\u0099\u009B\u0004(xlstyle5.BorderBottom));
					if (xlstyle5.BorderColorBottom != Color.Transparent)
					{
						writer.WriteStartElement("color");
						int index6 = (int)XLStyle.\u009D\u009D\u0004(xlstyle5.BorderColorBottom);
						if (xlstyle5.BorderColorBottom == XLStyle.\u009C\u009D\u0004(index6))
						{
							writer.WriteAttributeString("indexed", index6.ToString());
						}
						else
						{
							writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle5.BorderColorBottom));
						}
						writer.WriteEndElement();
					}
				}
				writer.WriteEndElement();
				writer.WriteStartElement("diagonal");
				if (xlstyle5.DiagonalStyle != XLLineStyleEnum.None)
				{
					writer.WriteAttributeString("style", \u008D\u008F\u0004.\u0099\u009B\u0004(xlstyle5.DiagonalStyle));
					if (xlstyle5.DiagonalColor != Color.Transparent)
					{
						writer.WriteStartElement("color");
						int index7 = (int)XLStyle.\u009D\u009D\u0004(xlstyle5.DiagonalColor);
						if (xlstyle5.DiagonalColor == XLStyle.\u009C\u009D\u0004(index7))
						{
							writer.WriteAttributeString("indexed", index7.ToString());
						}
						else
						{
							writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(xlstyle5.DiagonalColor));
						}
						writer.WriteEndElement();
					}
				}
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteStartElement("cellStyleXfs");
			writer.WriteAttributeString("count", "1");
			writer.WriteStartElement("xf");
			writer.WriteAttributeString("numFmtId", "0");
			writer.WriteAttributeString("fontId", "0");
			writer.WriteAttributeString("fillId", "0");
			writer.WriteAttributeString("borderId", "0");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("cellXfs");
			writer.WriteAttributeString("count", list.Count.ToString());
			for (int j = 0; j < list.Count; j++)
			{
				XLStyle xlstyle6 = list[j];
				writer.WriteStartElement("xf");
				int num4 = 0;
				if (xlstyle6.Format != string.Empty)
				{
					num4 = (int)xlstyle6.\u0016;
				}
				writer.WriteAttributeString("numFmtId", num4.ToString());
				int num5 = 0;
				for (int k = 0; k < list2.Count; k++)
				{
					XLStyle s4 = list2[k];
					if (\u008D\u008F\u0004.\u0094\u009B\u0004(xlstyle6, s4))
					{
						num5 = k;
						break;
					}
				}
				writer.WriteAttributeString("fontId", num5.ToString());
				int num6 = 0;
				for (int l = 0; l < list3.Count; l++)
				{
					XLStyle s5 = list3[l];
					if (\u008D\u008F\u0004.\u0095\u009B\u0004(xlstyle6, s5))
					{
						num6 = l;
						break;
					}
				}
				writer.WriteAttributeString("fillId", num6.ToString());
				int num7 = 0;
				for (int m = 0; m < list4.Count; m++)
				{
					XLStyle s6 = list4[m];
					if (\u008D\u008F\u0004.\u0096\u009B\u0004(xlstyle6, s6))
					{
						num7 = m;
						break;
					}
				}
				writer.WriteAttributeString("borderId", num7.ToString());
				writer.WriteAttributeString("xfId", "0");
				if (num5 != 0)
				{
					writer.WriteAttributeString("applyFont", "1");
				}
				if (num6 != 0)
				{
					writer.WriteAttributeString("applyFill", "1");
				}
				if (num7 != 0)
				{
					writer.WriteAttributeString("applyBorder", "1");
				}
				if (num4 != 0)
				{
					writer.WriteAttributeString("applyNumberFormat", "1");
				}
				bool flag4 = xlstyle6.WordWrap || xlstyle6.Rotation != 0 || (xlstyle6.AlignHorz != XLAlignHorzEnum.Undefined && xlstyle6.AlignHorz != XLAlignHorzEnum.General) || (xlstyle6.AlignVert != XLAlignVertEnum.Undefined && xlstyle6.AlignVert != XLAlignVertEnum.Bottom);
				if (flag4)
				{
					writer.WriteAttributeString("applyAlignment", "1");
				}
				if (!xlstyle6.Locked)
				{
					writer.WriteAttributeString("applyProtection", "1");
				}
				if (flag4)
				{
					writer.WriteStartElement("alignment");
					if (xlstyle6.AlignHorz != XLAlignHorzEnum.Undefined && xlstyle6.AlignHorz != XLAlignHorzEnum.General)
					{
						writer.WriteAttributeString("horizontal", \u008D\u008F\u0004.\u0097\u009B\u0004(xlstyle6.AlignHorz));
					}
					if (xlstyle6.AlignVert != XLAlignVertEnum.Undefined && xlstyle6.AlignVert != XLAlignVertEnum.Bottom)
					{
						writer.WriteAttributeString("vertical", \u008D\u008F\u0004.\u0097\u009B\u0004(xlstyle6.AlignVert));
					}
					if (xlstyle6.Rotation != 0 && xlstyle6.AlignHorz != XLAlignHorzEnum.Fill && xlstyle6.AlignHorz != XLAlignHorzEnum.Selection)
					{
						writer.WriteAttributeString("textRotation", xlstyle6.Rotation.ToString());
					}
					if (xlstyle6.WordWrap)
					{
						writer.WriteAttributeString("wrapText", "1");
					}
					writer.WriteEndElement();
				}
				if (!xlstyle6.Locked)
				{
					writer.WriteStartElement("protection");
					writer.WriteAttributeString("locked", "0");
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteStartElement("cellStyles");
			bool flag5 = false;
			writer.WriteAttributeString("count", flag5 ? "2" : "1");
			writer.WriteStartElement("cellStyle");
			if (flag5)
			{
				writer.WriteAttributeString("name", "Hyperlink");
				writer.WriteAttributeString("xfId", "1");
				writer.WriteAttributeString("builtinId", "8");
			}
			writer.WriteAttributeString("name", "Normal");
			writer.WriteAttributeString("xfId", "0");
			writer.WriteAttributeString("builtinId", "0");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("dxfs");
			writer.WriteAttributeString("count", "0");
			writer.WriteEndElement();
			writer.WriteStartElement("tableStyles");
			writer.WriteAttributeString("count", "0");
			writer.WriteAttributeString("defaultTableStyle", "TableStyleMedium9");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00021748 File Offset: 0x0001DF48
		private void \u0008\u009C\u0004(XmlWriter writer)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement(string.Empty, "workbook", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			writer.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			writer.WriteAttributeString("xmlns", "r", null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			writer.WriteStartElement("fileVersion");
			writer.WriteAttributeString("appName", "xl");
			writer.WriteAttributeString("lastEdited", "4");
			writer.WriteAttributeString("lowestEdited", "4");
			writer.WriteAttributeString("rupBuild", "4505");
			writer.WriteEndElement();
			writer.WriteStartElement("workbookPr");
			writer.WriteEndElement();
			writer.WriteStartElement("bookViews");
			writer.WriteStartElement("workbookView");
			writer.WriteAttributeString("xWindow", "100");
			writer.WriteAttributeString("yWindow", "100");
			writer.WriteAttributeString("windowWidth", "9000");
			writer.WriteAttributeString("windowHeight", "8000");
			if (this.\u001B.Sheets.FirstIndex > 0)
			{
				writer.WriteAttributeString("firstSheet", this.\u001B.Sheets.FirstIndex.ToString());
			}
			if (this.\u001B.Sheets.SelectedIndex > 0)
			{
				writer.WriteAttributeString("activeTab", this.\u001B.Sheets.SelectedIndex.ToString());
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("sheets");
			for (int i = 0; i < this.\u001B.Sheets.Count; i++)
			{
				string text = (i + 1).ToString();
				XLSheet xlsheet = this.\u001B.Sheets[i];
				writer.WriteStartElement("sheet");
				writer.WriteAttributeString("name", xlsheet.Name);
				writer.WriteAttributeString("sheetId", text);
				if (!xlsheet.Visible)
				{
					writer.WriteAttributeString("state", "hidden");
				}
				writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", "rId" + text);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			if (this.\u001B.NamedRanges.Count > 0)
			{
				writer.WriteStartElement("definedNames");
				foreach (object obj in ((IEnumerable)this.\u001B.NamedRanges))
				{
					XLNamedRange xlnamedRange = (XLNamedRange)obj;
					if (xlnamedRange.Corrected && !xlnamedRange.IsNameOnly)
					{
						writer.WriteStartElement("definedName");
						writer.WriteAttributeString("name", \u008D\u008F\u0004.\u0083\u0097\u0015(xlnamedRange));
						if (xlnamedRange.Comment.Length > 0)
						{
							writer.WriteAttributeString("comment", xlnamedRange.Comment);
						}
						if (xlnamedRange.TabSheet > 0)
						{
							writer.WriteAttributeString("localSheetId", (xlnamedRange.TabSheet - 1).ToString());
						}
						if ((short)(xlnamedRange.Options & \u008C\u009F\u0004.\u0002) != 0)
						{
							writer.WriteAttributeString("hidden", "1");
						}
						StringBuilder stringBuilder = new StringBuilder();
						foreach (XLCellRange xlcellRange in xlnamedRange.CellRanges)
						{
							if (stringBuilder.Length > 0)
							{
								stringBuilder.Append(',');
							}
							stringBuilder.Append(xlcellRange.ToString());
						}
						writer.WriteValue(stringBuilder.ToString());
						writer.WriteEndElement();
					}
				}
				writer.WriteEndElement();
			}
			string value;
			switch (this.\u001B.CalculationMode)
			{
			case CalculationMode.Manual:
				value = "manual";
				goto IL_3CF;
			case CalculationMode.AutoNoTable:
				value = "autoNoTable";
				goto IL_3CF;
			}
			value = "auto";
			IL_3CF:
			writer.WriteStartElement("calcPr");
			writer.WriteAttributeString("calcId", "124519");
			writer.WriteAttributeString("calcMode", value);
			writer.WriteEndElement();
			writer.WriteStartElement("webPublishing");
			writer.WriteAttributeString("codePage", C1XLBook.\u008D\u0011\u0018(CultureInfo.CurrentUICulture).ToString());
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00021BAC File Offset: 0x0001E3AC
		private void \u000E\u009C\u0004(XmlWriter writer, bool chain, bool sst)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement(string.Empty, "Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
			writer.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/package/2006/relationships");
			for (int i = 0; i < this.\u001B.Sheets.Count; i++)
			{
				string str = (this.\u001B.Sheets.Count - i).ToString();
				writer.WriteStartElement("Relationship");
				writer.WriteAttributeString("Id", "rId" + str);
				writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet");
				writer.WriteAttributeString("Target", "worksheets/sheet" + str + ".xml");
				writer.WriteEndElement();
			}
			string[,] array = new string[4, 2];
			array[0, 0] = "calcChain.xml";
			array[0, 1] = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/calcChain";
			array[1, 0] = "sharedStrings.xml";
			array[1, 1] = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings";
			array[2, 0] = "styles.xml";
			array[2, 1] = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles";
			array[3, 0] = "theme/theme1.xml";
			array[3, 1] = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme";
			string[,] array2 = array;
			int length = array2.GetLength(0);
			int num = this.\u001B.Sheets.Count + length - (chain ? 0 : 1) - (sst ? 0 : 1);
			for (int j = 0; j < length; j++)
			{
				string text = array2[j, 0];
				if ((!(text == "calcChain.xml") || chain) && (!(text == "sharedStrings.xml") || sst))
				{
					writer.WriteStartElement("Relationship");
					writer.WriteAttributeString("Id", "rId" + num.ToString());
					writer.WriteAttributeString("Type", array2[j, 1]);
					writer.WriteAttributeString("Target", this.\u0087\u009B\u0004(text));
					writer.WriteEndElement();
					num--;
				}
			}
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00021DD0 File Offset: 0x0001E5D0
		internal List<\u008D\u008F\u0004.\u008E\u008F\u0004> \u0083\u0096\u0004(XmlWriter writer, XLSheet sheet)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement(string.Empty, "worksheet", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			writer.WriteAttributeString("xmlns", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			writer.WriteAttributeString("xmlns", "r", null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			int num = 0;
			int num2 = 0;
			int num3 = sheet.Rows.Count;
			int num4 = sheet.Columns.Count;
			List<\u008D\u008F\u0004.\u008F\u008F\u0004> list = new List<\u008D\u008F\u0004.\u008F\u008F\u0004>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			XLPrintSettings printSettings = sheet.PrintSettings;
			for (int i = 0; i < sheet.Columns.Count; i++)
			{
				XLColumn xlcolumn = sheet.Columns[i];
				if (xlcolumn != null && xlcolumn.PageBreak)
				{
					list3.Add(i);
				}
			}
			for (int j = 0; j < sheet.Rows.Count; j++)
			{
				XLRow xlrow = sheet.Rows[j];
				if (xlrow != null)
				{
					if (xlrow.PageBreak)
					{
						list2.Add(j);
					}
					int num5 = (xlrow.\u000E != null) ? xlrow.\u000E.Count : 0;
					if (num5 != 0 || xlrow.\u0006 != null || xlrow.Height != -1 || !xlrow.Visible)
					{
						int num6 = num5;
						int num7 = 0;
						for (int k = 0; k < num5; k++)
						{
							XLCell cell = sheet.GetCell(j, k);
							if (cell != null && ((cell.Value != null && !(cell.Value is XLPictureShape) && !(cell.Value is Image)) || cell.Hyperlink != null || (cell.Style != null && !cell.Style.IsStyleXF)))
							{
								if (j < num3)
								{
									num3 = j;
								}
								if (k < num4)
								{
									num4 = k;
								}
								if (j > num)
								{
									num = j;
								}
								if (k > num2)
								{
									num2 = k;
								}
								if (k < num6)
								{
									num6 = k;
								}
								if (k > num7)
								{
									num7 = k;
								}
							}
						}
						if (num6 > num7)
						{
							num6 = num7;
						}
						list.Add(new \u008D\u008F\u0004.\u008F\u008F\u0004(j, num6, num7));
					}
				}
			}
			if (num3 > num)
			{
				num3 = num;
			}
			if (num4 > num2)
			{
				num4 = num2;
			}
			writer.WriteStartElement("sheetPr");
			writer.WriteAttributeString("codeName", sheet.Name);
			if (sheet.TabColor != Color.Transparent)
			{
				writer.WriteStartElement("tabColor");
				int index = (int)XLStyle.\u009D\u009D\u0004(sheet.TabColor);
				if (sheet.TabColor == XLStyle.\u009C\u009D\u0004(index))
				{
					writer.WriteAttributeString("indexed", index.ToString());
				}
				else
				{
					writer.WriteAttributeString("rgb", XLStyle.\u0090\u0011\u0018(sheet.TabColor));
				}
				writer.WriteEndElement();
			}
			if (printSettings.AutoScale)
			{
				writer.WriteStartElement("pageSetUpPr");
				writer.WriteAttributeString("fitToPage", "1");
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteStartElement("dimension");
			writer.WriteAttributeString("ref", \u008D\u008F\u0004.\u009E\u009B\u0004(num3, num4) + ":" + \u008D\u008F\u0004.\u009E\u009B\u0004(num, num2));
			writer.WriteEndElement();
			writer.WriteStartElement("sheetViews");
			writer.WriteStartElement("sheetView");
			if (!sheet.ShowGridLines)
			{
				writer.WriteAttributeString("showGridLines", "0");
			}
			if (!sheet.ShowHeaders)
			{
				writer.WriteAttributeString("showRowColHeaders", "0");
			}
			if (sheet.Scale != 100)
			{
				writer.WriteAttributeString("zoomScale", sheet.Scale.ToString());
			}
			if (sheet.Book.Sheets.IndexOf(sheet) == sheet.Book.Sheets.SelectedIndex)
			{
				writer.WriteAttributeString("tabSelected", "1");
			}
			if (sheet.GridColor != Color.Transparent)
			{
				writer.WriteAttributeString("defaultGridColor", "0");
				writer.WriteAttributeString("colorId", XLStyle.\u009D\u009D\u0004(sheet.GridColor).ToString());
			}
			writer.WriteAttributeString("workbookViewId", "0");
			if (sheet.Rows.Frozen > 0 || sheet.Columns.Frozen > 0)
			{
				int frozen = sheet.Columns.Frozen;
				int frozen2 = sheet.Rows.Frozen;
				int num8 = sheet.TopRow;
				int num9 = sheet.LeftColumn;
				if (frozen2 < num8 || frozen < num9)
				{
					writer.WriteAttributeString("topLeftCell", \u008D\u008F\u0004.\u009E\u009B\u0004(frozen2, frozen));
				}
				writer.WriteStartElement("pane");
				if (frozen > 0)
				{
					writer.WriteAttributeString("xSplit", frozen.ToString());
				}
				if (frozen2 > 0)
				{
					writer.WriteAttributeString("ySplit", frozen2.ToString());
				}
				writer.WriteAttributeString("topLeftCell", \u008D\u008F\u0004.\u009E\u009B\u0004(num8, num9));
				switch (sheet.PaneIndex)
				{
				case XLSheet.\u008E\u009F\u0004.\u0001:
					writer.WriteAttributeString("activePane", "bottomRight");
					break;
				case XLSheet.\u008E\u009F\u0004.\u0002:
					writer.WriteAttributeString("activePane", "topRight");
					break;
				case XLSheet.\u008E\u009F\u0004.\u0003:
					writer.WriteAttributeString("activePane", "bottomLeft");
					break;
				}
				writer.WriteAttributeString("state", "frozen");
				writer.WriteEndElement();
			}
			if (sheet.SelectedCells.Count > 0)
			{
				int activeIndex = sheet.SelectedCells.ActiveIndex;
				string text = string.Empty;
				string text2 = string.Empty;
				string text3 = string.Empty;
				string text4 = string.Empty;
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				StringBuilder stringBuilder3 = new StringBuilder();
				StringBuilder stringBuilder4 = new StringBuilder();
				for (int l = 0; l < sheet.SelectedCells.Count; l++)
				{
					XLCellRange xlcellRange = sheet.SelectedCells[l];
					string text5 = xlcellRange.\u008C\u009D\u0010();
					int num10 = text5.IndexOf('!');
					if (num10 != -1)
					{
						text5 = text5.Substring(num10 + 1);
					}
					switch (sheet.\u0081\u0003\u0005(xlcellRange))
					{
					case XLSheet.\u008D\u009F\u0004.\u0001:
						if (l == activeIndex || text == string.Empty)
						{
							text = text5.Split(new char[]
							{
								':'
							})[0];
						}
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(' ');
						}
						stringBuilder.Append(text5);
						break;
					case XLSheet.\u008D\u009F\u0004.\u0002:
						if (l == activeIndex || text2 == string.Empty)
						{
							text2 = text5.Split(new char[]
							{
								':'
							})[0];
						}
						if (stringBuilder2.Length > 0)
						{
							stringBuilder2.Append(' ');
						}
						stringBuilder2.Append(text5);
						break;
					case XLSheet.\u008D\u009F\u0004.\u0003:
						if (l == activeIndex || text3 == string.Empty)
						{
							text3 = text5.Split(new char[]
							{
								':'
							})[0];
						}
						if (stringBuilder3.Length > 0)
						{
							stringBuilder3.Append(' ');
						}
						stringBuilder3.Append(text5);
						break;
					case XLSheet.\u008D\u009F\u0004.\u0004:
						if (l == activeIndex || text4 == string.Empty)
						{
							text4 = text5.Split(new char[]
							{
								':'
							})[0];
						}
						if (stringBuilder4.Length > 0)
						{
							stringBuilder4.Append(' ');
						}
						stringBuilder4.Append(text5);
						break;
					}
				}
				if (stringBuilder.Length > 0)
				{
					writer.WriteStartElement("selection");
					writer.WriteAttributeString("activeCell", text);
					if (activeIndex > 0 && stringBuilder2.Length == 0 && stringBuilder3.Length == 0 && stringBuilder4.Length == 0)
					{
						writer.WriteAttributeString("activeCellId", activeIndex.ToString());
					}
					writer.WriteAttributeString("sqref", stringBuilder.ToString());
					writer.WriteEndElement();
				}
				if (stringBuilder2.Length > 0)
				{
					writer.WriteStartElement("selection");
					writer.WriteAttributeString("pane", "topRight");
					writer.WriteAttributeString("activeCell", text2);
					writer.WriteAttributeString("sqref", stringBuilder2.ToString());
					writer.WriteEndElement();
				}
				if (stringBuilder3.Length > 0)
				{
					writer.WriteStartElement("selection");
					writer.WriteAttributeString("pane", "bottomLeft");
					writer.WriteAttributeString("activeCell", text3);
					writer.WriteAttributeString("sqref", stringBuilder3.ToString());
					writer.WriteEndElement();
				}
				if (stringBuilder4.Length > 0)
				{
					writer.WriteStartElement("selection");
					writer.WriteAttributeString("pane", "bottomRight");
					writer.WriteAttributeString("activeCell", text4);
					writer.WriteAttributeString("sqref", stringBuilder4.ToString());
					writer.WriteEndElement();
				}
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement("sheetFormatPr");
			float num11 = (float)sheet.DefaultColumnWidth / (float)this.\u001B.TwipsPerChar;
			if (num11 != 8f)
			{
				writer.WriteAttributeString("defaultColWidth", num11.ToString(CultureInfo.InvariantCulture));
			}
			float num12 = (float)sheet.DefaultRowHeight / 20f;
			writer.WriteAttributeString("defaultRowHeight", num12.ToString(CultureInfo.InvariantCulture));
			if (num12 != 12.75f || (sheet.\u0012 & 4096) != 0)
			{
				writer.WriteAttributeString("customHeight", "1");
			}
			if (sheet.RowMaxLevel > 0)
			{
				writer.WriteAttributeString("outlineLevelRow", sheet.RowMaxLevel.ToString());
			}
			if (sheet.ColumnMaxLevel > 0)
			{
				writer.WriteAttributeString("outlineLevelCol", sheet.ColumnMaxLevel.ToString());
			}
			writer.WriteEndElement();
			List<XLStyle> list4 = new List<XLStyle>();
			foreach (XLStyle xlstyle in this.\u001B.\u0007)
			{
				if (!xlstyle.IsStyleXF)
				{
					list4.Add(xlstyle);
				}
			}
			\u008D\u008F\u0004.\u008F\u008F\u0004 u008F_u008F_u = null;
			List<\u008D\u008F\u0004.\u008F\u008F\u0004> list5 = new List<\u008D\u008F\u0004.\u008F\u008F\u0004>();
			int m = 0;
			while (m < sheet.Columns.Count)
			{
				XLColumn xlcolumn2 = sheet.Columns[m];
				if (u008F_u008F_u == null)
				{
					goto IL_A20;
				}
				XLColumn xlcolumn3 = sheet.Columns[u008F_u008F_u.\u0003];
				if (xlcolumn3.Visible != xlcolumn2.Visible || xlcolumn3.Width != xlcolumn2.Width || xlcolumn3.\u0006 != xlcolumn2.\u0006)
				{
					goto IL_A20;
				}
				u008F_u008F_u.\u0002++;
				IL_A57:
				m++;
				continue;
				IL_A20:
				if (xlcolumn2.Visible && xlcolumn2.Width == -1 && xlcolumn2.\u0006 == null)
				{
					u008F_u008F_u = null;
					goto IL_A57;
				}
				u008F_u008F_u = new \u008D\u008F\u0004.\u008F\u008F\u0004(m, m, m);
				list5.Add(u008F_u008F_u);
				goto IL_A57;
			}
			if (list5.Count > 0)
			{
				writer.WriteStartElement("cols");
				foreach (\u008D\u008F\u0004.\u008F\u008F\u0004 u008F_u008F_u2 in list5)
				{
					writer.WriteStartElement("col");
					XLColumn xlcolumn4 = sheet.Columns[u008F_u008F_u2.\u0003];
					writer.WriteAttributeString("min", (1 + u008F_u008F_u2.\u0001).ToString());
					writer.WriteAttributeString("max", (1 + u008F_u008F_u2.\u0002).ToString());
					if (xlcolumn4.Visible)
					{
						writer.WriteAttributeString("width", ((float)((xlcolumn4.Width != -1) ? xlcolumn4.Width : sheet.DefaultColumnWidth) / (float)this.\u001B.\u0012).ToString(CultureInfo.InvariantCulture));
					}
					else
					{
						writer.WriteAttributeString("width", "0");
						writer.WriteAttributeString("hidden", "1");
					}
					if (xlcolumn4.Style != null)
					{
						int num13 = list4.IndexOf(xlcolumn4.Style);
						if (num13 != -1)
						{
							writer.WriteAttributeString("style", num13.ToString());
						}
					}
					if (xlcolumn4.Width != -1 || !xlcolumn4.Visible)
					{
						writer.WriteAttributeString("customWidth", "1");
					}
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			int num14 = 0;
			List<\u008D\u008F\u0004.\u008E\u008F\u0004> list6 = new List<\u008D\u008F\u0004.\u008E\u008F\u0004>();
			writer.WriteStartElement("sheetData");
			foreach (\u008D\u008F\u0004.\u008F\u008F\u0004 u008F_u008F_u3 in list)
			{
				int u = u008F_u008F_u3.\u0003;
				int num15 = u008F_u008F_u3.\u0001;
				int num16 = u008F_u008F_u3.\u0002;
				if (num15 == num16 && num16 == 0)
				{
					num15 = num4;
					num16 = num2;
				}
				XLRow xlrow2 = sheet.Rows[u];
				writer.WriteStartElement("row");
				writer.WriteAttributeString("r", (u + 1).ToString());
				writer.WriteAttributeString("spans", (num15 + 1).ToString() + ":" + (num16 + 1).ToString());
				if (!xlrow2.Visible)
				{
					writer.WriteAttributeString("hidden", "1");
				}
				if (xlrow2.\u0006 != null)
				{
					int num17 = list4.IndexOf(xlrow2.\u0006);
					if (num17 != -1)
					{
						writer.WriteAttributeString("s", num17.ToString());
						writer.WriteAttributeString("customFormat", "1");
					}
				}
				if (xlrow2.Height != -1)
				{
					writer.WriteAttributeString("ht", ((float)xlrow2.Height / 20f).ToString(CultureInfo.InvariantCulture));
					writer.WriteAttributeString("customHeight", "1");
				}
				if (xlrow2.IsSubtotal)
				{
					writer.WriteAttributeString("outlineLevel", xlrow2.OutlineLevel.ToString());
				}
				for (int n = num15; n <= num16; n++)
				{
					XLCell cell2 = sheet.GetCell(u, n);
					if (cell2 != null)
					{
						XLStyle xlstyle2 = cell2.Style;
						if (xlstyle2 == null)
						{
							xlstyle2 = xlrow2.\u0006;
						}
						if (xlstyle2 == null)
						{
							xlstyle2 = sheet.Columns[n].\u0006;
						}
						if ((cell2.Value != null && !(cell2.Value is Image) && !(cell2.Value is XLPictureShape)) || cell2.Hyperlink != null || (cell2.Style != null && !cell2.Style.IsStyleXF))
						{
							writer.WriteStartElement("c");
							writer.WriteAttributeString("r", \u008D\u008F\u0004.\u009E\u009B\u0004(u, n));
							if (xlstyle2 != null && !xlstyle2.IsStyleXF)
							{
								int num18 = list4.IndexOf(xlstyle2);
								if (num18 != -1)
								{
									writer.WriteAttributeString("s", num18.ToString());
								}
							}
							if (cell2.Value != null || cell2.\u0005 != null)
							{
								this.\u0015\u009C\u0004(writer, cell2.Value, cell2.\u0005);
							}
							if (cell2.Hyperlink != null)
							{
								bool flag = false;
								string text6 = cell2.Hyperlink.Trim(new char[]
								{
									' ',
									'\0',
									'\u0001',
									'\b',
									'\t',
									'\''
								});
								foreach (\u008D\u008F\u0004.\u008E\u008F\u0004 u008E_u008F_u in list6)
								{
									if (u008E_u008F_u.\u0001.Equals(text6) && u008E_u008F_u.\u0002 <= u && u <= u008E_u008F_u.\u0002 + u008E_u008F_u.Rows && u008E_u008F_u.\u0003 <= n && n <= u008E_u008F_u.\u0003 + u008E_u008F_u.Columns)
									{
										if (n == u008E_u008F_u.\u0003 + u008E_u008F_u.Columns)
										{
											u008E_u008F_u.Columns++;
										}
										if (u == u008E_u008F_u.\u0002 + u008E_u008F_u.Rows)
										{
											u008E_u008F_u.Rows++;
										}
										flag = true;
									}
								}
								if (!flag)
								{
									list6.Add(new \u008D\u008F\u0004.\u008E\u008F\u0004(text6, u, n));
								}
							}
							writer.WriteEndElement();
						}
					}
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			if (sheet.Locked)
			{
				writer.WriteStartElement("sheetProtection");
				writer.WriteAttributeString("sheet", "1");
				writer.WriteAttributeString("objects", "1");
				writer.WriteAttributeString("scenarios", "1");
				writer.WriteEndElement();
			}
			if (sheet.MergedCells.Count > 0)
			{
				writer.WriteStartElement("mergeCells");
				writer.WriteAttributeString("count", sheet.MergedCells.Count.ToString());
				foreach (object obj in ((IEnumerable)sheet.MergedCells))
				{
					XLCellRange xlcellRange2 = (XLCellRange)obj;
					writer.WriteStartElement("mergeCell");
					writer.WriteAttributeString("ref", \u008D\u008F\u0004.\u009E\u009B\u0004(xlcellRange2.RowFrom, xlcellRange2.ColumnFrom) + ":" + \u008D\u008F\u0004.\u009E\u009B\u0004(xlcellRange2.RowTo, xlcellRange2.ColumnTo));
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (list6.Count > 0)
			{
				writer.WriteStartElement("hyperlinks");
				for (int num19 = 0; num19 < list6.Count; num19++)
				{
					\u008D\u008F\u0004.\u008E\u008F\u0004 u008E_u008F_u2 = list6[num19];
					writer.WriteStartElement("hyperlink");
					if (u008E_u008F_u2.Rows > 1 || u008E_u008F_u2.Columns > 1)
					{
						writer.WriteAttributeString("ref", string.Format("{0}:{1}", \u008D\u008F\u0004.\u009E\u009B\u0004(u008E_u008F_u2.\u0002, u008E_u008F_u2.\u0003), \u008D\u008F\u0004.\u009E\u009B\u0004(u008E_u008F_u2.\u0002 + u008E_u008F_u2.Rows - 1, u008E_u008F_u2.\u0003 + u008E_u008F_u2.Columns - 1)));
					}
					else
					{
						writer.WriteAttributeString("ref", \u008D\u008F\u0004.\u009E\u009B\u0004(u008E_u008F_u2.\u0002, u008E_u008F_u2.\u0003));
					}
					if (\u008D\u008F\u0004.\u009F\u009B\u0004(u008E_u008F_u2.\u0001, sheet.Book))
					{
						writer.WriteAttributeString("location", u008E_u008F_u2.\u0001);
						list6.RemoveAt(num19);
						num19--;
					}
					else
					{
						writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", "rId" + (1 + num14).ToString());
						num14++;
					}
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (printSettings.CenterHorizontal || printSettings.CenterVertical || printSettings.PrintGridlines || printSettings.PrintHeaders)
			{
				writer.WriteStartElement("printOptions");
				if (printSettings.CenterHorizontal)
				{
					writer.WriteAttributeString("horizontalCentered", "1");
				}
				if (printSettings.CenterVertical)
				{
					writer.WriteAttributeString("verticalCentered", "1");
				}
				if (printSettings.PrintHeaders)
				{
					writer.WriteAttributeString("headings", "1");
				}
				if (printSettings.PrintGridlines)
				{
					writer.WriteAttributeString("gridLines", "1");
				}
				writer.WriteEndElement();
			}
			writer.WriteStartElement("pageMargins");
			double num20 = (printSettings.MarginLeft < 0.0) ? 0.75 : printSettings.MarginLeft;
			double num21 = (printSettings.MarginRight < 0.0) ? 0.75 : printSettings.MarginRight;
			double num22 = (printSettings.MarginTop < 0.0) ? 1.0 : printSettings.MarginTop;
			double num23 = (printSettings.MarginBottom < 0.0) ? 1.0 : printSettings.MarginBottom;
			double num24 = (printSettings.MarginHeader < 0.0) ? 0.5 : printSettings.MarginHeader;
			double num25 = (printSettings.MarginFooter < 0.0) ? 0.5 : printSettings.MarginFooter;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			writer.WriteAttributeString("left", num20.ToString(invariantCulture));
			writer.WriteAttributeString("right", num21.ToString(invariantCulture));
			writer.WriteAttributeString("top", num22.ToString(invariantCulture));
			writer.WriteAttributeString("bottom", num23.ToString(invariantCulture));
			writer.WriteAttributeString("header", num24.ToString(invariantCulture));
			writer.WriteAttributeString("footer", num25.ToString(invariantCulture));
			writer.WriteEndElement();
			if (printSettings.PrintHeaders || printSettings.ScalingFactor != 100 || printSettings.StartPage != 1 || printSettings.BlackAndWhite || printSettings.FitPagesAcross != 0 || printSettings.FitPagesDown != 0 || printSettings.DraftQuality || printSettings.Landscape || printSettings.PrintPagesInRows || printSettings.Copies > 1)
			{
				writer.WriteStartElement("pageSetup");
				if (printSettings.PaperKind != PaperKind.Letter)
				{
					writer.WriteAttributeString("paperSize", ((int)printSettings.PaperKind).ToString());
				}
				if (printSettings.ScalingFactor != 100)
				{
					writer.WriteAttributeString("scale", printSettings.ScalingFactor.ToString());
				}
				if (printSettings.StartPage != 1)
				{
					writer.WriteAttributeString("firstPageNumber", printSettings.StartPage.ToString());
				}
				if (printSettings.AutoScale && printSettings.FitPagesAcross != 1)
				{
					writer.WriteAttributeString("fitToWidth", printSettings.FitPagesAcross.ToString());
				}
				if (printSettings.AutoScale && printSettings.FitPagesDown != 1)
				{
					writer.WriteAttributeString("fitToHeight", printSettings.FitPagesDown.ToString());
				}
				writer.WriteAttributeString("orientation", printSettings.Landscape ? "landscape" : "portrait");
				if (printSettings.BlackAndWhite)
				{
					writer.WriteAttributeString("blackAndWhite", "1");
				}
				if (printSettings.DraftQuality)
				{
					writer.WriteAttributeString("draft", "1");
				}
				if (printSettings.StartPage != 1)
				{
					writer.WriteAttributeString("useFirstPageNumber", "1");
				}
				if (printSettings.PrintPagesInRows)
				{
					writer.WriteAttributeString("pageOrder", "overThenDown");
				}
				if (printSettings.Copies > 1)
				{
					writer.WriteAttributeString("copies", printSettings.Copies.ToString());
				}
				writer.WriteEndElement();
			}
			if (printSettings.Header.Length > 0 || printSettings.Footer.Length > 0)
			{
				printSettings.\u0013\u009D\u0004();
				writer.WriteStartElement("headerFooter");
				writer.WriteAttributeString("alignWithMargins", "0");
				if (printSettings.Header.Length > 0)
				{
					writer.WriteStartElement("oddHeader");
					writer.WriteString(printSettings.Header);
					writer.WriteEndElement();
				}
				if (printSettings.Footer.Length > 0)
				{
					writer.WriteStartElement("oddFooter");
					writer.WriteString(printSettings.Footer);
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (list2.Count > 0)
			{
				writer.WriteStartElement("rowBreaks");
				writer.WriteAttributeString("count", list2.Count.ToString());
				writer.WriteAttributeString("manualBreakCount", list2.Count.ToString());
				for (int num26 = 0; num26 < list2.Count; num26++)
				{
					writer.WriteStartElement("brk");
					writer.WriteAttributeString("id", (list2[num26] + 1).ToString());
					writer.WriteAttributeString("max", "16383");
					writer.WriteAttributeString("man", "1");
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (list3.Count > 0)
			{
				writer.WriteStartElement("colBreaks");
				writer.WriteAttributeString("count", list3.Count.ToString());
				writer.WriteAttributeString("manualBreakCount", list3.Count.ToString());
				for (int num27 = 0; num27 < list3.Count; num27++)
				{
					writer.WriteStartElement("brk");
					writer.WriteAttributeString("id", (list3[num27] + 1).ToString());
					writer.WriteAttributeString("max", "1048575");
					writer.WriteAttributeString("man", "1");
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			if (sheet.Shapes.Count > 0)
			{
				writer.WriteStartElement("drawing");
				writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", string.Format("rId{0}", 1 + num14));
				writer.WriteEndElement();
				num14++;
			}
			if (sheet.HasDrawingEx)
			{
				writer.WriteStartElement("legacyDrawingHF");
				writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", string.Format("rId{0}", 1 + num14));
				writer.WriteEndElement();
				num14++;
			}
			writer.WriteEndElement();
			writer.WriteEndDocument();
			return list6;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00023704 File Offset: 0x0001FF04
		internal void \u000F\u009C\u0004(XmlWriter writer, List<\u008D\u008F\u0004.\u008E\u008F\u0004> hyperlinks)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
			for (int i = 0; i < hyperlinks.Count; i++)
			{
				\u008D\u008F\u0004.\u008E\u008F\u0004 u008E_u008F_u = hyperlinks[i];
				string u = u008E_u008F_u.\u0001;
				int num = i + 1;
				string text = this.\u009C\u009B\u0004(u);
				writer.WriteStartElement("Relationship");
				writer.WriteAttributeString("Id", "rId" + num.ToString());
				writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/" + text);
				writer.WriteAttributeString("Target", this.\u0087\u009B\u0004(u));
				if (text.Equals("hyperlink"))
				{
					writer.WriteAttributeString("TargetMode", "External");
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000237E8 File Offset: 0x0001FFE8
		internal List<\u008D\u008F\u0004.\u008E\u008F\u0004> \u0010\u009C\u0004(XmlWriter writer, XLSheet sheet)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement("xdr", "wsDr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
			writer.WriteAttributeString("xmlns", "xdr", null, "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
			writer.WriteAttributeString("xmlns", "a", null, "http://schemas.openxmlformats.org/drawingml/2006/main");
			List<\u008D\u008F\u0004.\u008E\u008F\u0004> list = new List<\u008D\u008F\u0004.\u008E\u008F\u0004>();
			for (int i = 0; i < sheet.Shapes.Count; i++)
			{
				XLShape xlshape = sheet.Shapes[i];
				XLPictureShape xlpictureShape = xlshape as XLPictureShape;
				if (xlpictureShape != null)
				{
					int num = -1;
					if (xlpictureShape.Hyperlink != string.Empty)
					{
						num = 1 + list.Count;
						list.Add(new \u008D\u008F\u0004.\u008E\u008F\u0004(xlpictureShape.Hyperlink));
					}
					ImageFormat imgFormat = \u008D\u008F\u0004.\u0017\u009C\u0004(xlpictureShape.Image.RawFormat);
					string hlink = this.\u0083\u001F\u0003(xlpictureShape.Image, imgFormat);
					int num2 = 1 + list.Count;
					list.Add(new \u008D\u008F\u0004.\u008E\u008F\u0004(hlink));
					int val = (sheet.Book != null) ? (sheet.Book.MaxRows - 1) : 1048575;
					int val2 = (sheet.Book != null) ? (sheet.Book.MaxColumns - 1) : 18277;
					int num3 = sheet.\u0016\u0092\u0003(xlshape.Column);
					int num4 = sheet.\u0008\u0092\u0003(xlshape.Row);
					int num5 = xlshape.EndPoint.X + num3;
					int num6 = xlshape.EndPoint.Y + num4;
					int col = Math.Min(sheet.\u009A\u009D\u0004(0, xlshape.StartPoint.X + num3, out num3), val2);
					int row = Math.Min(sheet.\u0099\u009D\u0004(0, xlshape.StartPoint.Y + num4, out num4), val);
					int num7 = num3;
					int num8 = num4;
					num5 -= sheet.\u0016\u0092\u0003(col);
					num6 -= sheet.\u0008\u0092\u0003(row);
					int col2 = Math.Min(sheet.\u009A\u009D\u0004(col, num5, out num3), val2);
					int row2 = Math.Min(sheet.\u0099\u009D\u0004(row, num6, out num4), val);
					int num9 = num3;
					int num10 = num4;
					writer.WriteStartElement("twoCellAnchor", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteAttributeString("editAs", "oneCell");
					writer.WriteStartElement("from", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteStartElement("col", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue(col.ToString());
					writer.WriteEndElement();
					writer.WriteStartElement("colOff", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue((num7 * 635).ToString());
					writer.WriteEndElement();
					writer.WriteStartElement("row", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue(row.ToString());
					writer.WriteEndElement();
					writer.WriteStartElement("rowOff", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue((num8 * 635).ToString());
					writer.WriteEndElement();
					writer.WriteEndElement();
					writer.WriteStartElement("to", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteStartElement("col", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue(col2.ToString());
					writer.WriteEndElement();
					writer.WriteStartElement("colOff", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue((num9 * 635).ToString());
					writer.WriteEndElement();
					writer.WriteStartElement("row", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue(row2.ToString());
					writer.WriteEndElement();
					writer.WriteStartElement("rowOff", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteValue((num10 * 635).ToString());
					writer.WriteEndElement();
					writer.WriteEndElement();
					if (xlshape is XLPictureShape)
					{
						writer.WriteStartElement("pic", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
						writer.WriteStartElement("nvPicPr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
						writer.WriteStartElement("cNvPr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
						writer.WriteAttributeString("id", (1024 + num2).ToString());
						if (xlpictureShape.Name != string.Empty)
						{
							writer.WriteAttributeString("name", xlpictureShape.Name);
						}
						else
						{
							writer.WriteAttributeString("name", string.Format("Picture {0}", num2));
						}
						if (num != -1)
						{
							writer.WriteStartElement("hlinkClick", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("xmlns", "r", null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
							writer.WriteAttributeString("r", "id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", string.Format("rId{0}", num.ToString()));
							writer.WriteEndElement();
						}
						writer.WriteEndElement();
						writer.WriteStartElement("cNvPicPr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
						writer.WriteStartElement("picLocks", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("noChangeAspect", "1");
						writer.WriteEndElement();
						writer.WriteEndElement();
						writer.WriteEndElement();
						writer.WriteStartElement("blipFill", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
						writer.WriteStartElement("blip", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("xmlns", "r", null, "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
						writer.WriteAttributeString("r", "embed", "http://schemas.openxmlformats.org/officeDocument/2006/relationships", string.Format("rId{0}", num2.ToString()));
						if (xlpictureShape.Transparent != Color.Empty)
						{
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append(xlpictureShape.Transparent.B.ToString("X2"));
							stringBuilder.Append(xlpictureShape.Transparent.G.ToString("X2"));
							stringBuilder.Append(xlpictureShape.Transparent.R.ToString("X2"));
							writer.WriteStartElement("clrChange", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteStartElement("clrFrom", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("val", stringBuilder.ToString());
							writer.WriteEndElement();
							writer.WriteEndElement();
							writer.WriteStartElement("clrTo", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("val", stringBuilder.ToString());
							writer.WriteStartElement("alpha", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("val", xlpictureShape.Transparent.A.ToString());
							writer.WriteEndElement();
							writer.WriteEndElement();
							writer.WriteEndElement();
							writer.WriteEndElement();
						}
						if (xlpictureShape.Brightness != 0.5f || xlpictureShape.Contrast != 0.5f)
						{
							writer.WriteStartElement("lum", "http://schemas.openxmlformats.org/drawingml/2006/main");
							if (xlpictureShape.Brightness != 0.5f)
							{
								writer.WriteAttributeString("bright", ((int)Math.Round((double)((xlpictureShape.Brightness - 0.5f) * 200000f))).ToString());
							}
							if (xlpictureShape.Contrast != 0.5f)
							{
								writer.WriteAttributeString("contrast", ((int)Math.Round((double)((xlpictureShape.Contrast - 0.5f) * 200000f))).ToString());
							}
							writer.WriteEndElement();
						}
						if (xlpictureShape.ViewType == XLPictureViewType.GrayScale)
						{
							writer.WriteStartElement("grayscl", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteEndElement();
						}
						else if (xlpictureShape.ViewType == XLPictureViewType.BlackAndWhite)
						{
							writer.WriteStartElement("grayscl", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteEndElement();
							writer.WriteStartElement("biLevel", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("thresh", "50000");
							writer.WriteEndElement();
						}
						writer.WriteEndElement();
						writer.WriteStartElement("srcRect", "http://schemas.openxmlformats.org/drawingml/2006/main");
						if (xlpictureShape.\u0007 > 0f)
						{
							writer.WriteAttributeString("l", ((int)Math.Round((double)(xlpictureShape.\u0007 * 100000f))).ToString());
						}
						if (xlpictureShape.\u0008 > 0f)
						{
							writer.WriteAttributeString("t", ((int)Math.Round((double)(xlpictureShape.\u0008 * 100000f))).ToString());
						}
						if (xlpictureShape.\u000E > 0f)
						{
							writer.WriteAttributeString("r", ((int)Math.Round((double)(xlpictureShape.\u000E * 100000f))).ToString());
						}
						if (xlpictureShape.\u000F > 0f)
						{
							writer.WriteAttributeString("b", ((int)Math.Round((double)(xlpictureShape.\u000F * 100000f))).ToString());
						}
						writer.WriteEndElement();
						writer.WriteStartElement("stretch", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteStartElement("fillRect", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteEndElement();
						writer.WriteEndElement();
						writer.WriteEndElement();
						num5 = sheet.\u0016\u0092\u0003(col) + num7;
						num6 = sheet.\u0008\u0092\u0003(row) + num8;
						num3 = sheet.\u0016\u0092\u0003(col2) + num9 - num5;
						num4 = sheet.\u0008\u0092\u0003(row2) + num10 - num6;
						writer.WriteStartElement("spPr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
						writer.WriteAttributeString("bwMode", "auto");
						writer.WriteStartElement("xfrm", "http://schemas.openxmlformats.org/drawingml/2006/main");
						if (xlshape.Rotation != 0f)
						{
							writer.WriteAttributeString("rot", ((int)Math.Round((double)(xlshape.Rotation * 60000f))).ToString());
						}
						writer.WriteStartElement("off", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("x", (num5 * 635).ToString());
						writer.WriteAttributeString("y", (num6 * 635).ToString());
						writer.WriteEndElement();
						writer.WriteStartElement("ext", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("cx", (num3 * 635).ToString());
						writer.WriteAttributeString("cy", (num4 * 635).ToString());
						writer.WriteEndElement();
						writer.WriteEndElement();
						writer.WriteStartElement("prstGeom", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteAttributeString("prst", "rect");
						writer.WriteStartElement("avLst", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteEndElement();
						writer.WriteEndElement();
						writer.WriteStartElement("noFill", "http://schemas.openxmlformats.org/drawingml/2006/main");
						writer.WriteEndElement();
						if (xlshape.LineWidth > 0f)
						{
							writer.WriteStartElement("ln", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("w", ((int)Math.Round((double)(635f * xlshape.LineWidth))).ToString());
							if (xlshape.LineStyle != XLShapeLineStyleEnum.Simple)
							{
								writer.WriteAttributeString("cmpd", \u008D\u008F\u0004.\u009A\u009B\u0004(xlshape.LineStyle));
							}
							if (xlshape.LineColor != Color.Transparent)
							{
								writer.WriteStartElement("solidFill", "http://schemas.openxmlformats.org/drawingml/2006/main");
								writer.WriteStartElement("srgbClr", "http://schemas.openxmlformats.org/drawingml/2006/main");
								writer.WriteAttributeString("val", XLStyle.\u0090\u0011\u0018(xlshape.LineColor).Substring(2));
								writer.WriteEndElement();
								writer.WriteEndElement();
							}
							writer.WriteStartElement("prstDash", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("val", \u008D\u008F\u0004.\u009B\u009B\u0004(xlshape.DashedLineStyle));
							writer.WriteEndElement();
							writer.WriteStartElement("miter", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteAttributeString("lim", "800000");
							writer.WriteEndElement();
							writer.WriteStartElement("headEnd", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteEndElement();
							writer.WriteStartElement("tailEnd", "http://schemas.openxmlformats.org/drawingml/2006/main");
							writer.WriteEndElement();
							writer.WriteEndElement();
						}
						writer.WriteEndElement();
						writer.WriteEndElement();
					}
					writer.WriteStartElement("clientData", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
					writer.WriteEndElement();
					writer.WriteEndElement();
				}
			}
			writer.WriteEndElement();
			return list;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x000243B0 File Offset: 0x00020BB0
		internal void \u0011\u009C\u0004(XmlWriter writer, List<\u008D\u008F\u0004.\u008E\u008F\u0004> hyperlinks)
		{
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement("Relationships", "http://schemas.openxmlformats.org/package/2006/relationships");
			for (int i = 0; i < hyperlinks.Count; i++)
			{
				string u = hyperlinks[i].\u0001;
				int num = i + 1;
				string text = this.\u009C\u009B\u0004(u);
				writer.WriteStartElement("Relationship");
				writer.WriteAttributeString("Id", "rId" + num.ToString());
				writer.WriteAttributeString("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/" + text);
				writer.WriteAttributeString("Target", this.\u0087\u009B\u0004(u));
				if (text.Equals("hyperlink"))
				{
					writer.WriteAttributeString("TargetMode", "External");
				}
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00024490 File Offset: 0x00020C90
		internal List<\u008D\u008F\u0004.\u008E\u008F\u0004> \u0012\u009C\u0004(XmlWriter writer, XLSheet sheet, bool notes)
		{
			writer.WriteStartElement("xml");
			writer.WriteAttributeString("xmlns", "v", null, "urn:schemas-microsoft-com:vml");
			writer.WriteAttributeString("xmlns", "o", null, "urn:schemas-microsoft-com:office:office");
			writer.WriteAttributeString("xmlns", "x", null, "urn:schemas-microsoft-com:office:excel");
			writer.WriteRaw(Environment.NewLine);
			List<object> list = new List<object>();
			List<\u008D\u008F\u0004.\u008E\u008F\u0004> list2 = new List<\u008D\u008F\u0004.\u008E\u008F\u0004>();
			\u0018\u008F\u0004 u0018_u008F_u = notes ? \u0018\u008F\u0004.\u0081\u0004 : \u0018\u008F\u0004.\u0017\u0002;
			int num = 1;
			XLPrintSettings printSettings = sheet.PrintSettings;
			if (!notes && printSettings != null)
			{
				if (printSettings.HeaderPictureLeft is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureLeft).Image != null)
				{
					list.Add(printSettings.HeaderPictureLeft);
				}
				if (printSettings.HeaderPictureCenter is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureCenter).Image != null)
				{
					list.Add(printSettings.HeaderPictureCenter);
				}
				if (printSettings.HeaderPictureRight is XLPictureShape && ((XLPictureShape)printSettings.HeaderPictureRight).Image != null)
				{
					list.Add(printSettings.HeaderPictureRight);
				}
				if (printSettings.FooterPictureLeft is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureLeft).Image != null)
				{
					list.Add(printSettings.FooterPictureLeft);
				}
				if (printSettings.FooterPictureCenter is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureCenter).Image != null)
				{
					list.Add(printSettings.FooterPictureCenter);
				}
				if (printSettings.FooterPictureRight is XLPictureShape && ((XLPictureShape)printSettings.FooterPictureRight).Image != null)
				{
					list.Add(printSettings.FooterPictureRight);
				}
			}
			writer.WriteStartElement("shapelayout", "urn:schemas-microsoft-com:office:office");
			writer.WriteAttributeString("v", "ext", "urn:schemas-microsoft-com:vml", "edit");
			writer.WriteRaw(Environment.NewLine + " ");
			writer.WriteStartElement("idmap", "urn:schemas-microsoft-com:office:office");
			writer.WriteAttributeString("v", "ext", "urn:schemas-microsoft-com:vml", "edit");
			writer.WriteAttributeString("data", "1");
			writer.WriteEndElement();
			writer.WriteRaw(Environment.NewLine);
			writer.WriteEndElement();
			int num2 = 21600;
			int num3 = 21600;
			writer.WriteStartElement("shapetype", "urn:schemas-microsoft-com:vml");
			string localName = "id";
			string str = "_x0000_t";
			int num4 = (int)u0018_u008F_u;
			writer.WriteAttributeString(localName, str + num4.ToString());
			writer.WriteAttributeString("coordsize", string.Format("{0},{1}", num2, num3));
			if (list.Count > 0)
			{
				writer.WriteAttributeString("o", "spt", "urn:schemas-microsoft-com:office:office", 75.ToString());
				writer.WriteAttributeString("o", "preferrelative", "urn:schemas-microsoft-com:office:office", "t");
				writer.WriteAttributeString("path", "m@4@5l@4@11@9@11@9@5xe");
				writer.WriteAttributeString("filled", "f");
				writer.WriteAttributeString("stroked", "f");
			}
			writer.WriteRaw(Environment.NewLine + " ");
			writer.WriteStartElement("stroke", "urn:schemas-microsoft-com:vml");
			writer.WriteAttributeString("joinstyle", "miter");
			writer.WriteEndElement();
			writer.WriteRaw(Environment.NewLine + " ");
			if (list.Count > 0)
			{
				writer.WriteStartElement("formulas", "urn:schemas-microsoft-com:vml");
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", "if lineDrawn pixelLineWidth 0");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", "sum @0 1 0");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", "sum 0 0 @1");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", "prod @2 1 2");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", string.Format("prod @3 {0} pixelWidth", num2));
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", string.Format("prod @3 {0} pixelHeight", num3));
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", "sum @0 0 1");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", "prod @6 1 2");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", string.Format("prod @7 {0} pixelWidth", num2));
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", string.Format("sum @8 {0} 0", num2));
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", string.Format("prod @7 {0} pixelHeight", num3));
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteStartElement("f", "urn:schemas-microsoft-com:vml");
				writer.WriteAttributeString("eqn", string.Format("sum @10 {0} 0", num3));
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + "  ");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine + " ");
			}
			writer.WriteStartElement("path", "urn:schemas-microsoft-com:vml");
			if (list.Count > 0)
			{
				writer.WriteAttributeString("o", "extrusionok", "urn:schemas-microsoft-com:office:office", "f");
			}
			writer.WriteAttributeString("gradientshapeok", "t");
			writer.WriteAttributeString("o", "connecttype", "urn:schemas-microsoft-com:office:office", "rect");
			writer.WriteEndElement();
			writer.WriteRaw(Environment.NewLine + " ");
			if (list.Count > 0)
			{
				writer.WriteStartElement("lock", "urn:schemas-microsoft-com:office:office");
				writer.WriteAttributeString("v", "ext", "urn:schemas-microsoft-com:vml", "edit");
				writer.WriteAttributeString("aspectratio", "t");
				writer.WriteEndElement();
				writer.WriteRaw(Environment.NewLine);
			}
			writer.WriteEndElement();
			if (list.Count > 0)
			{
				int num5 = 0;
				foreach (object obj in list)
				{
					XLPictureShape xlpictureShape = (XLPictureShape)obj;
					Rectangle rectangle = xlpictureShape.Rectangle;
					string arg = ((float)rectangle.Width / 20f).ToString(CultureInfo.InvariantCulture);
					string arg2 = ((float)rectangle.Height / 20f).ToString(CultureInfo.InvariantCulture);
					writer.WriteStartElement("shape", "urn:schemas-microsoft-com:vml");
					writer.WriteAttributeString("id", xlpictureShape.Name);
					writer.WriteAttributeString("o", "spid", "urn:schemas-microsoft-com:office:office", "_x0000_s" + (1024 + num + num5).ToString());
					writer.WriteAttributeString("type", "#_x0000_t" + ((int)xlpictureShape.ShapeType).ToString());
					writer.WriteStartAttribute("style");
					writer.WriteRaw(string.Format("position:absolute;margin-left:0;margin-top:0;width:{0}pt;height:{1}pt;", arg, arg2));
					writer.WriteRaw(Environment.NewLine + " ");
					writer.WriteRaw(string.Format("z-index:{0}", num5 + 1));
					writer.WriteEndAttribute();
					writer.WriteRaw(Environment.NewLine + " ");
					ImageFormat imageFormat = \u008D\u008F\u0004.\u0017\u009C\u0004(xlpictureShape.Image.RawFormat);
					if (imageFormat == ImageFormat.Bmp || imageFormat == ImageFormat.Emf || imageFormat == ImageFormat.Wmf)
					{
						imageFormat = ImageFormat.Png;
					}
					string hlink = this.\u0083\u001F\u0003(xlpictureShape.Image, imageFormat);
					int num6 = 1 + list2.Count;
					list2.Add(new \u008D\u008F\u0004.\u008E\u008F\u0004(hlink));
					writer.WriteStartElement("imagedata", "urn:schemas-microsoft-com:vml");
					writer.WriteAttributeString("o", "relid", "urn:schemas-microsoft-com:office:office", string.Format("rId{0}", num6));
					writer.WriteAttributeString("o", "title", "urn:schemas-microsoft-com:office:office", xlpictureShape.FileName);
					writer.WriteEndElement();
					writer.WriteRaw(Environment.NewLine + " ");
					writer.WriteStartElement("lock", "urn:schemas-microsoft-com:office:office");
					writer.WriteAttributeString("v", "ext", "urn:schemas-microsoft-com:vml", "edit");
					writer.WriteAttributeString("rotation", "t");
					writer.WriteEndElement();
					writer.WriteRaw(Environment.NewLine + " ");
					writer.WriteEndElement();
					num5++;
				}
			}
			writer.WriteEndElement();
			return list2;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00024ED0 File Offset: 0x000216D0
		private void \u0013\u009C\u0004(XmlWriter writer)
		{
			\u009D\u008F\u0004 u = this.\u001B.\u0006;
			writer.WriteStartDocument(true);
			writer.WriteRaw(Environment.NewLine);
			writer.WriteStartElement("sst", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			writer.WriteAttributeString("count", u.\u0001.ToString());
			writer.WriteAttributeString("uniqueCount", u.Count.ToString());
			for (int i = 0; i < u.Count; i++)
			{
				string text = u[i];
				writer.WriteStartElement("si");
				this.\u0011\u0098\u0004(writer, text, "t");
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
			writer.WriteEndDocument();
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00024F80 File Offset: 0x00021780
		private void \u0011\u0098\u0004(XmlWriter writer, string text, string tag)
		{
			writer.WriteStartElement(tag);
			if (text.Length > 0 && (char.IsWhiteSpace(text, 0) || char.IsWhiteSpace(text, text.Length - 1)))
			{
				writer.WriteAttributeString("xml", "space", null, "preserve");
			}
			writer.WriteString(text);
			writer.WriteEndElement();
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00024FDC File Offset: 0x000217DC
		internal void \u001C\u0003\u0005(XmlWriter writer, \u007F\u008F\u0004 xlf, Color clr)
		{
			this.\u001C\u0003\u0005(writer, xlf, clr, false);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00024FE8 File Offset: 0x000217E8
		private void \u001C\u0003\u0005(XmlWriter writer, \u007F\u008F\u0004 xlf, Color clr, bool sst)
		{
			Font font = xlf.Font;
			writer.WriteStartElement(sst ? "rPr" : "font");
			if (xlf.\u0005 > 0)
			{
				writer.WriteStartElement("vertAlign");
				writer.WriteAttributeString("val", (xlf.\u0005 == 1) ? "superscript" : "subscript");
				writer.WriteEndElement();
			}
			if (font.Bold)
			{
				writer.WriteElementString("b", "");
			}
			if (font.Italic)
			{
				writer.WriteElementString("i", "");
			}
			if (font.Underline || xlf.\u0006 != 0)
			{
				writer.WriteElementString("u", "");
			}
			if (font.Strikeout)
			{
				writer.WriteElementString("strike", "");
			}
			writer.WriteStartElement("sz");
			writer.WriteAttributeString("val", font.Size.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			if (clr != Color.Transparent && clr.ToArgb() != -16777216)
			{
				writer.WriteStartElement("color");
				int index = (int)XLStyle.\u009D\u009D\u0004(clr);
				if (clr == XLStyle.\u009C\u009D\u0004(index))
				{
					writer.WriteAttributeString("indexed", index.ToString());
				}
				else
				{
					writer.WriteAttributeString("rgb", clr.ToArgb().ToString("X8"));
				}
				writer.WriteEndElement();
			}
			writer.WriteStartElement(sst ? "rFont" : "name");
			if (font.GdiVerticalFont)
			{
				writer.WriteAttributeString("val", "@" + font.Name);
			}
			else
			{
				writer.WriteAttributeString("val", font.Name);
			}
			writer.WriteEndElement();
			if (xlf.\u0007 != 0)
			{
				writer.WriteStartElement("family");
				writer.WriteAttributeString("val", xlf.\u0007.ToString());
				writer.WriteEndElement();
			}
			if (font.GdiCharSet > 0)
			{
				writer.WriteStartElement("charset");
				writer.WriteAttributeString("val", font.GdiCharSet.ToString());
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00025214 File Offset: 0x00021A14
		private void \u0015\u009C\u0004(XmlWriter writer, object value, \u009D\u008E\u0004 formula)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			if (value is string)
			{
				if (value.ToString().Length > 0)
				{
					if (formula != null)
					{
						text = (string)value;
						text2 = "str";
					}
					else
					{
						text = this.\u001B.\u0006.IndexOf(value as string).ToString();
						text2 = "s";
					}
				}
			}
			else if (value is byte || value is sbyte || value is short || value is ushort || value is int || value is uint || value is long || value is ulong)
			{
				text = value.ToString();
			}
			else if (value is float || value is double || value is decimal)
			{
				text = ((value is float) ? Convert.ToDouble(Convert.ToDecimal(value)) : Convert.ToDouble(value)).ToString(CultureInfo.InvariantCulture);
			}
			else if (value is bool)
			{
				text = (((bool)value) ? "1" : "0");
				text2 = "b";
			}
			else if (value is DateTime)
			{
				text = XLCell.\u0004\u009A\u0004((DateTime)value).ToString(CultureInfo.InvariantCulture);
			}
			else if (value is Exception)
			{
				text = ((Exception)value).Message;
				if (text.IndexOf("N/A") != -1)
				{
					text = string.Empty;
				}
				text2 = "e";
			}
			else if (formula != null)
			{
				if (formula.Value is string)
				{
					text = formula.Value.ToString();
					text2 = "str";
				}
				else if (formula.Value is bool)
				{
					text = (((bool)formula.Value) ? "1" : "0");
					text2 = "b";
				}
				else if (formula.Value is Exception)
				{
					text = ((Exception)formula.Value).Message;
					if (text.IndexOf("N/A") != -1)
					{
						text = string.Empty;
					}
					text2 = "e";
				}
				else if (formula.Value is double && double.IsNaN((double)formula.Value))
				{
					text = string.Empty;
					text2 = "str";
				}
				else
				{
					text = "0";
				}
			}
			if (text != string.Empty || text2 != string.Empty)
			{
				if (text2 != string.Empty)
				{
					writer.WriteAttributeString("t", text2);
				}
				if (formula != null && (!formula.IsTable || formula.IsMainTable))
				{
					writer.WriteStartElement("f");
					if (formula.IsShared)
					{
						writer.WriteAttributeString("t", formula.IsArray ? "array" : "shared");
						if (formula.IsParentShared)
						{
							writer.WriteAttributeString("ref", formula.SharedArea.ToString());
						}
						if (this.\u001B.CalculationMode != CalculationMode.Manual || (formula.Options & \u009E\u008E\u0004.\u0001) != (\u009E\u008E\u0004)0)
						{
							writer.WriteAttributeString("ca", "1");
						}
						int num = formula.SharedIndex;
						if (num >= 0)
						{
							writer.WriteAttributeString("si", num.ToString());
						}
						if (formula.IsParentShared)
						{
							writer.WriteValue(formula.SharedText);
						}
					}
					else if (formula.IsMainTable)
					{
						writer.WriteAttributeString("t", "dataTable");
						writer.WriteAttributeString("ref", formula.SharedArea.ToString());
						if (this.\u001B.CalculationMode != CalculationMode.Manual || (formula.Options & \u009E\u008E\u0004.\u0001) != (\u009E\u008E\u0004)0)
						{
							writer.WriteAttributeString("ca", "1");
						}
						writer.WriteAttributeString("dt2D", ((formula.Options & \u009E\u008E\u0004.\u0007) != (\u009E\u008E\u0004)0) ? "1" : "0");
						writer.WriteAttributeString("dtr", ((formula.Options & \u009E\u008E\u0004.\u0006) != (\u009E\u008E\u0004)0) ? "1" : "0");
						writer.WriteAttributeString("r1", string.Format("{0}{1}", \u0094\u008F\u0004.\u001C\u009D\u0004(formula.InputColumn), formula.InputRow + 1));
					}
					else
					{
						if (this.\u001B.CalculationMode != CalculationMode.Manual || (formula.Options & \u009E\u008E\u0004.\u0001) != (\u009E\u008E\u0004)0)
						{
							writer.WriteAttributeString("ca", "1");
						}
						writer.WriteValue(formula.Text);
					}
					writer.WriteEndElement();
				}
				this.\u0011\u0098\u0004(writer, text, "v");
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0002567C File Offset: 0x00021E7C
		private static string \u0016\u009C\u0004(ImageFormat imgFormat)
		{
			imgFormat = \u008D\u008F\u0004.\u0017\u009C\u0004(imgFormat);
			if (imgFormat == ImageFormat.Emf)
			{
				return "emf";
			}
			if (imgFormat == ImageFormat.Wmf)
			{
				return "wmf";
			}
			if (imgFormat == ImageFormat.Jpeg)
			{
				return "jpeg";
			}
			if (imgFormat == ImageFormat.Png)
			{
				return "png";
			}
			if (imgFormat == ImageFormat.Gif)
			{
				return "gif";
			}
			if (imgFormat == ImageFormat.Bmp)
			{
				return "bmp";
			}
			if (imgFormat == ImageFormat.Tiff)
			{
				return "tif";
			}
			if (imgFormat == ImageFormat.Icon)
			{
				return "ico";
			}
			if (imgFormat == ImageFormat.MemoryBmp)
			{
				return "png";
			}
			throw new ArgumentException();
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00025714 File Offset: 0x00021F14
		private static ImageFormat \u0017\u009C\u0004(ImageFormat format)
		{
			if (format == ImageFormat.Emf || format.Guid.Equals(ImageFormat.Emf.Guid))
			{
				return ImageFormat.Emf;
			}
			if (format == ImageFormat.Wmf || format.Guid.Equals(ImageFormat.Wmf.Guid))
			{
				return ImageFormat.Wmf;
			}
			if (format == ImageFormat.Jpeg || format.Guid.Equals(ImageFormat.Jpeg.Guid))
			{
				return ImageFormat.Jpeg;
			}
			if (format == ImageFormat.Png || format.Guid.Equals(ImageFormat.Png.Guid))
			{
				return ImageFormat.Png;
			}
			if (format == ImageFormat.Gif || format.Guid.Equals(ImageFormat.Gif.Guid))
			{
				return ImageFormat.Gif;
			}
			if (format == ImageFormat.Bmp || format.Guid.Equals(ImageFormat.Bmp.Guid))
			{
				return ImageFormat.Bmp;
			}
			if (format == ImageFormat.Tiff || format.Guid.Equals(ImageFormat.Tiff.Guid))
			{
				return ImageFormat.Tiff;
			}
			if (format == ImageFormat.MemoryBmp || format.Guid.Equals(ImageFormat.MemoryBmp.Guid))
			{
				return ImageFormat.MemoryBmp;
			}
			if (format == ImageFormat.Icon || format.Guid.Equals(ImageFormat.Icon.Guid))
			{
				return ImageFormat.Png;
			}
			return format;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00025890 File Offset: 0x00022090
		internal static byte[] \u0006\u009B\u0004(Image img, ImageFormat imgFormat)
		{
			if (imgFormat == ImageFormat.Emf || imgFormat == ImageFormat.Wmf)
			{
				return \u0088\u008F\u0004.\u0005\u009B\u0004(img as Metafile);
			}
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				if (imgFormat.Guid.Equals(ImageFormat.MemoryBmp.Guid))
				{
					imgFormat = ImageFormat.Png;
				}
				img.Save(memoryStream, imgFormat);
				memoryStream.ToArray();
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00025914 File Offset: 0x00022114
		internal static byte[] \u0005\u009B\u0004(Metafile mf)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (Bitmap bitmap = new Bitmap(1, 1))
				{
					using (Graphics graphics = Graphics.FromImage(bitmap))
					{
						IntPtr hdc = graphics.GetHdc();
						RectangleF frameRect = new RectangleF(0f, 0f, (float)mf.Width, (float)mf.Height);
						Metafile image = new Metafile(memoryStream, hdc, frameRect, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
						using (Graphics graphics2 = Graphics.FromImage(image))
						{
							graphics2.DrawImage(mf, 0f, 0f);
						}
						graphics.ReleaseHdc(hdc);
						memoryStream.Flush();
					}
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x040002E6 RID: 742
		internal const int \u0001 = 635;

		// Token: 0x040002E7 RID: 743
		internal const string \u0002 = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

		// Token: 0x040002E8 RID: 744
		internal const string \u0003 = "http://schemas.openxmlformats.org/package/2006/relationships";

		// Token: 0x040002E9 RID: 745
		internal const string \u0004 = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

		// Token: 0x040002EA RID: 746
		internal const string \u0005 = "http://schemas.openxmlformats.org/package/2006/content-types";

		// Token: 0x040002EB RID: 747
		internal const string \u0006 = "http://schemas.openxmlformats.org/drawingml/2006/main";

		// Token: 0x040002EC RID: 748
		internal const string \u0007 = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing";

		// Token: 0x040002ED RID: 749
		internal const string \u0008 = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties";

		// Token: 0x040002EE RID: 750
		internal const string \u000E = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes";

		// Token: 0x040002EF RID: 751
		internal const string \u000F = "http://schemas.openxmlformats.org/package/2006/metadata/core-properties";

		// Token: 0x040002F0 RID: 752
		internal const string \u0010 = "http://purl.org/dc/elements/1.1/";

		// Token: 0x040002F1 RID: 753
		internal const string \u0011 = "http://purl.org/dc/terms/";

		// Token: 0x040002F2 RID: 754
		internal const string \u0012 = "http://purl.org/dc/dcmitype/";

		// Token: 0x040002F3 RID: 755
		internal const string \u0013 = "http://www.w3.org/2001/XMLSchema-instance";

		// Token: 0x040002F4 RID: 756
		internal const string \u0014 = "urn:schemas-microsoft-com:vml";

		// Token: 0x040002F5 RID: 757
		internal const string \u0015 = "urn:schemas-microsoft-com:office:office";

		// Token: 0x040002F6 RID: 758
		internal const string \u0016 = "urn:schemas-microsoft-com:office:excel";

		// Token: 0x040002F7 RID: 759
		private Dictionary<string, string> \u0017;

		// Token: 0x040002F8 RID: 760
		private Dictionary<string, List<string>> \u0018;

		// Token: 0x040002F9 RID: 761
		private Dictionary<int, string> \u0019;

		// Token: 0x040002FA RID: 762
		private \u0083\u0083\u0002 \u001A;

		// Token: 0x040002FB RID: 763
		private C1XLBook \u001B;

		// Token: 0x040002FC RID: 764
		private string \u001C;

		// Token: 0x02000042 RID: 66
		internal class \u008E\u008F\u0004
		{
			// Token: 0x0600032B RID: 811 RVA: 0x00025A04 File Offset: 0x00022204
			internal \u008E\u008F\u0004(string hlink) : this(hlink, 0, 0)
			{
			}

			// Token: 0x0600032C RID: 812 RVA: 0x00025A10 File Offset: 0x00022210
			internal \u008E\u008F\u0004(string hlink, int row, int col)
			{
				this.\u0001 = hlink;
				this.\u0002 = row;
				this.\u0003 = col;
				this.Rows = 1;
				this.Columns = 1;
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x0600032D RID: 813 RVA: 0x00025A3C File Offset: 0x0002223C
			// (set) Token: 0x0600032E RID: 814 RVA: 0x00025A44 File Offset: 0x00022244
			internal int Rows { get; set; }

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x0600032F RID: 815 RVA: 0x00025A50 File Offset: 0x00022250
			// (set) Token: 0x06000330 RID: 816 RVA: 0x00025A58 File Offset: 0x00022258
			internal int Columns { get; set; }

			// Token: 0x040002FD RID: 765
			internal readonly string \u0001;

			// Token: 0x040002FE RID: 766
			internal readonly int \u0002;

			// Token: 0x040002FF RID: 767
			internal readonly int \u0003;

			// Token: 0x04000300 RID: 768
			[CompilerGenerated]
			private int \u0004;

			// Token: 0x04000301 RID: 769
			[CompilerGenerated]
			private int \u0005;
		}

		// Token: 0x02000043 RID: 67
		private class \u008F\u008F\u0004
		{
			// Token: 0x06000331 RID: 817 RVA: 0x00025A64 File Offset: 0x00022264
			internal \u008F\u008F\u0004(int pos, int min, int max)
			{
				this.\u0003 = pos;
				this.\u0001 = min;
				this.\u0002 = max;
			}

			// Token: 0x04000302 RID: 770
			internal int \u0001;

			// Token: 0x04000303 RID: 771
			internal int \u0002;

			// Token: 0x04000304 RID: 772
			internal readonly int \u0003;
		}
	}
}
