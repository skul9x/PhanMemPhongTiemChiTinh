using System;
using System.IO;
using System.Web.UI;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200020D RID: 525
	internal class CrystalHtml32TextWriter : Html32TextWriter
	{
		// Token: 0x06000BCC RID: 3020 RVA: 0x0002B953 File Offset: 0x0002A953
		public CrystalHtml32TextWriter(TextWriter writer) : this(writer, "    ")
		{
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0002B964 File Offset: 0x0002A964
		public CrystalHtml32TextWriter(TextWriter writer, string tabString) : base(writer, tabString)
		{
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0002B974 File Offset: 0x0002A974
		public override string ToString()
		{
			return base.InnerWriter.ToString();
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0002B994 File Offset: 0x0002A994
		public override void RenderBeginTag(string tagKey)
		{
			if (tagKey.CompareTo(CrystalHtmlTextWriter.TAGS[0]) == 0 || tagKey.CompareTo(CrystalHtmlTextWriter.TAGS[1]) == 0)
			{
				tagKey = this.GetTagName(HtmlTextWriterTag.Td);
			}
			base.RenderBeginTag(tagKey);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0002B9E0 File Offset: 0x0002A9E0
		public override void RenderBeginTag(HtmlTextWriterTag tagKey)
		{
			if (tagKey == HtmlTextWriterTag.Tr)
			{
				this.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			}
			base.RenderBeginTag(tagKey);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0002BA14 File Offset: 0x0002AA14
		public override void AddStyleAttribute(string name, string value)
		{
			if (name.CompareTo(CrystalHtmlTextWriter.STYLES[20]) != 0 && name.CompareTo(CrystalHtmlTextWriter.STYLES[21]) != 0 && name.CompareTo(CrystalHtmlTextWriter.STYLES[2]) != 0 && name.CompareTo(CrystalHtmlTextWriter.STYLES[3]) != 0 && name.CompareTo(CrystalHtmlTextWriter.STYLES[16]) != 0)
			{
				base.AddStyleAttribute(name, value);
			}
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0002BA88 File Offset: 0x0002AA88
		public override void AddAttribute(string name, string value)
		{
			if (name.CompareTo(CrystalHtmlTextWriter.ATTRS[18]) != 0)
			{
				if (name.CompareTo(CrystalHtmlTextWriter.ATTRS[19]) == 0)
				{
					name = base.GetAttributeName(HtmlTextWriterAttribute.Width);
				}
				base.AddAttribute(name, value);
			}
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0002BAE0 File Offset: 0x0002AAE0
		protected override bool OnStyleAttributeRender(string name, string value, HtmlTextWriterStyle key)
		{
			bool result;
			if (name.CompareTo(CrystalHtmlTextWriter.STYLES[16]) == 0)
			{
				this.AddAttribute(HtmlTextWriterAttribute.Align, value);
				result = false;
			}
			else
			{
				result = base.OnStyleAttributeRender(name, value, key);
			}
			return result;
		}
	}
}
