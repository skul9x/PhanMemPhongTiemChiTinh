using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Excel.Core.OpenXmlFormat
{
	// Token: 0x02000034 RID: 52
	internal class XlsxWorkbook
	{
		// Token: 0x06000103 RID: 259 RVA: 0x000043BD File Offset: 0x000025BD
		private XlsxWorkbook()
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000043C5 File Offset: 0x000025C5
		public XlsxWorkbook(Stream workbookStream, Stream relsStream, Stream sharedStringsStream, Stream stylesStream)
		{
			if (workbookStream == null)
			{
				throw new ArgumentNullException();
			}
			this.ReadWorkbook(workbookStream);
			this.ReadWorkbookRels(relsStream);
			this.ReadSharedStrings(sharedStringsStream);
			this.ReadStyles(stylesStream);
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000105 RID: 261 RVA: 0x000043F3 File Offset: 0x000025F3
		// (set) Token: 0x06000106 RID: 262 RVA: 0x000043FB File Offset: 0x000025FB
		public List<XlsxWorksheet> Sheets
		{
			get
			{
				return this.sheets;
			}
			set
			{
				this.sheets = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00004404 File Offset: 0x00002604
		public XlsxSST SST
		{
			get
			{
				return this._SST;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000440C File Offset: 0x0000260C
		public XlsxStyles Styles
		{
			get
			{
				return this._Styles;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00004414 File Offset: 0x00002614
		private void ReadStyles(Stream xmlFileStream)
		{
			if (xmlFileStream == null)
			{
				return;
			}
			this._Styles = new XlsxStyles();
			bool flag = false;
			using (XmlReader xmlReader = XmlReader.Create(xmlFileStream))
			{
				while (xmlReader.Read())
				{
					if (!flag && xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "numFmts")
					{
						while (xmlReader.Read() && (xmlReader.NodeType != XmlNodeType.Element || xmlReader.Depth != 1))
						{
							if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "numFmt")
							{
								this._Styles.NumFmts.Add(new XlsxNumFmt(int.Parse(xmlReader.GetAttribute("numFmtId")), xmlReader.GetAttribute("formatCode")));
							}
						}
						flag = true;
					}
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "cellXfs")
					{
						while (xmlReader.Read())
						{
							if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.Depth == 1)
							{
								break;
							}
							if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "xf")
							{
								string attribute = xmlReader.GetAttribute("xfId");
								string attribute2 = xmlReader.GetAttribute("numFmtId");
								this._Styles.CellXfs.Add(new XlsxXf((attribute == null) ? -1 : int.Parse(attribute), (attribute2 == null) ? -1 : int.Parse(attribute2), xmlReader.GetAttribute("applyNumberFormat")));
							}
						}
						break;
					}
				}
				xmlFileStream.Close();
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000045B4 File Offset: 0x000027B4
		private void ReadSharedStrings(Stream xmlFileStream)
		{
			if (xmlFileStream == null)
			{
				return;
			}
			this._SST = new XlsxSST();
			using (XmlReader xmlReader = XmlReader.Create(xmlFileStream))
			{
				bool flag = false;
				string text = "";
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "si")
					{
						if (flag)
						{
							this._SST.Add(text);
						}
						else
						{
							flag = true;
						}
						text = "";
					}
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "t")
					{
						text += xmlReader.ReadElementContentAsString();
					}
				}
				if (flag)
				{
					this._SST.Add(text);
				}
				xmlFileStream.Close();
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00004678 File Offset: 0x00002878
		private void ReadWorkbook(Stream xmlFileStream)
		{
			this.sheets = new List<XlsxWorksheet>();
			using (XmlReader xmlReader = XmlReader.Create(xmlFileStream))
			{
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "sheet")
					{
						this.sheets.Add(new XlsxWorksheet(xmlReader.GetAttribute("name"), int.Parse(xmlReader.GetAttribute("sheetId")), xmlReader.GetAttribute("r:id")));
					}
				}
				xmlFileStream.Close();
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00004714 File Offset: 0x00002914
		private void ReadWorkbookRels(Stream xmlFileStream)
		{
			using (XmlReader xmlReader = XmlReader.Create(xmlFileStream))
			{
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "Relationship")
					{
						string attribute = xmlReader.GetAttribute("Id");
						for (int i = 0; i < this.sheets.Count; i++)
						{
							XlsxWorksheet xlsxWorksheet = this.sheets[i];
							if (xlsxWorksheet.RID == attribute)
							{
								xlsxWorksheet.Path = xmlReader.GetAttribute("Target");
								this.sheets[i] = xlsxWorksheet;
								break;
							}
						}
					}
				}
				xmlFileStream.Close();
			}
		}

		// Token: 0x040000FE RID: 254
		private const string N_sheet = "sheet";

		// Token: 0x040000FF RID: 255
		private const string N_t = "t";

		// Token: 0x04000100 RID: 256
		private const string N_si = "si";

		// Token: 0x04000101 RID: 257
		private const string N_cellXfs = "cellXfs";

		// Token: 0x04000102 RID: 258
		private const string N_numFmts = "numFmts";

		// Token: 0x04000103 RID: 259
		private const string A_sheetId = "sheetId";

		// Token: 0x04000104 RID: 260
		private const string A_name = "name";

		// Token: 0x04000105 RID: 261
		private const string A_rid = "r:id";

		// Token: 0x04000106 RID: 262
		private const string N_rel = "Relationship";

		// Token: 0x04000107 RID: 263
		private const string A_id = "Id";

		// Token: 0x04000108 RID: 264
		private const string A_target = "Target";

		// Token: 0x04000109 RID: 265
		private List<XlsxWorksheet> sheets;

		// Token: 0x0400010A RID: 266
		private XlsxSST _SST;

		// Token: 0x0400010B RID: 267
		private XlsxStyles _Styles;
	}
}
