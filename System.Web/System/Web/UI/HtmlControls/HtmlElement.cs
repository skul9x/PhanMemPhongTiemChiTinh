using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000338 RID: 824
	public class HtmlElement : HtmlContainerControl
	{
		// Token: 0x0600262C RID: 9772 RVA: 0x0007DB00 File Offset: 0x0007BD00
		public HtmlElement() : base("html")
		{
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600262D RID: 9773 RVA: 0x0007DB10 File Offset: 0x0007BD10
		// (set) Token: 0x0600262E RID: 9774 RVA: 0x0007DB38 File Offset: 0x0007BD38
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[UrlProperty]
		public string Manifest
		{
			get
			{
				string text = base.Attributes["manifest"];
				return text ?? string.Empty;
			}
			set
			{
				base.Attributes["manifest"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x0007DB50 File Offset: 0x0007BD50
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "manifest");
			base.RenderAttributes(writer);
		}
	}
}
