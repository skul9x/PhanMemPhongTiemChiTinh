using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000339 RID: 825
	[ControlBuilder(typeof(HtmlEmptyTagControlBuilder))]
	public class HtmlArea : HtmlControl
	{
		// Token: 0x06002630 RID: 9776 RVA: 0x0007DB65 File Offset: 0x0007BD65
		public HtmlArea() : base("area")
		{
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x0007DB74 File Offset: 0x0007BD74
		// (set) Token: 0x06002632 RID: 9778 RVA: 0x0007DB9C File Offset: 0x0007BD9C
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Href
		{
			get
			{
				string text = base.Attributes["href"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["href"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x0007DBB4 File Offset: 0x0007BDB4
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "href");
			base.RenderAttributes(writer);
			writer.Write(" /");
		}
	}
}
