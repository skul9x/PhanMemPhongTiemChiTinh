using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033E RID: 830
	public class HtmlVideo : HtmlContainerControl
	{
		// Token: 0x06002644 RID: 9796 RVA: 0x0007DD00 File Offset: 0x0007BF00
		public HtmlVideo() : base("video")
		{
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x0007DD10 File Offset: 0x0007BF10
		// (set) Token: 0x06002646 RID: 9798 RVA: 0x0007DD38 File Offset: 0x0007BF38
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Poster
		{
			get
			{
				string text = base.Attributes["poster"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["poster"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x0007DD50 File Offset: 0x0007BF50
		// (set) Token: 0x06002648 RID: 9800 RVA: 0x0007DC0C File Offset: 0x0007BE0C
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Src
		{
			get
			{
				string text = base.Attributes["src"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["src"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x0007DD78 File Offset: 0x0007BF78
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.PreProcessRelativeReferenceAttribute(writer, "poster");
			base.RenderAttributes(writer);
		}
	}
}
