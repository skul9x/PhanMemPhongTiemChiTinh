using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033B RID: 827
	public class HtmlIframe : HtmlContainerControl
	{
		// Token: 0x06002638 RID: 9784 RVA: 0x0007DC39 File Offset: 0x0007BE39
		public HtmlIframe() : base("iframe")
		{
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06002639 RID: 9785 RVA: 0x0007DC48 File Offset: 0x0007BE48
		// (set) Token: 0x0600263A RID: 9786 RVA: 0x0007DC0C File Offset: 0x0007BE0C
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

		// Token: 0x0600263B RID: 9787 RVA: 0x0007DC24 File Offset: 0x0007BE24
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
		}
	}
}
