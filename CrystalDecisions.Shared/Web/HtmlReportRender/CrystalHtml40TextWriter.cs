using System;
using System.IO;
using System.Web.UI;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x0200020E RID: 526
	internal class CrystalHtml40TextWriter : HtmlTextWriter
	{
		// Token: 0x06000BD5 RID: 3029 RVA: 0x0002BB24 File Offset: 0x0002AB24
		public CrystalHtml40TextWriter(TextWriter writer) : this(writer, "    ")
		{
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0002BB35 File Offset: 0x0002AB35
		public CrystalHtml40TextWriter(TextWriter writer, string tabString) : base(writer, tabString)
		{
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0002BB44 File Offset: 0x0002AB44
		public override string ToString()
		{
			return base.InnerWriter.ToString();
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0002BB64 File Offset: 0x0002AB64
		public override void AddStyleAttribute(string name, string value)
		{
			if (name.CompareTo(CrystalHtmlTextWriter.STYLES[20]) == 0)
			{
				name = base.GetStyleName(HtmlTextWriterStyle.Width);
			}
			else if (name.CompareTo(CrystalHtmlTextWriter.STYLES[21]) == 0)
			{
				name = base.GetStyleName(HtmlTextWriterStyle.Height);
			}
			base.AddStyleAttribute(name, value);
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0002BBC8 File Offset: 0x0002ABC8
		public override void AddAttribute(string name, string value)
		{
			if (name.CompareTo(CrystalHtmlTextWriter.ATTRS[18]) == 0)
			{
				name = base.GetAttributeName(HtmlTextWriterAttribute.Border);
			}
			else if (name.CompareTo(CrystalHtmlTextWriter.ATTRS[19]) == 0)
			{
				name = base.GetAttributeName(HtmlTextWriterAttribute.Width);
			}
			base.AddAttribute(name, value);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0002BC28 File Offset: 0x0002AC28
		public override void RenderBeginTag(string tagKey)
		{
			string tagName = tagKey;
			if (tagKey.CompareTo(CrystalHtmlTextWriter.TAGS[0]) == 0 || tagKey.CompareTo(CrystalHtmlTextWriter.TAGS[1]) == 0)
			{
				tagName = this.GetTagName(HtmlTextWriterTag.Div);
			}
			base.RenderBeginTag(tagName);
			if (tagKey.CompareTo(CrystalHtmlTextWriter.TAGS[1]) == 0)
			{
				base.RenderEndTag();
			}
		}
	}
}
