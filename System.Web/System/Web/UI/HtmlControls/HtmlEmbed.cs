using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033A RID: 826
	public class HtmlEmbed : HtmlContainerControl
	{
		// Token: 0x06002634 RID: 9780 RVA: 0x0007DBD4 File Offset: 0x0007BDD4
		public HtmlEmbed() : base("embed")
		{
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x0007DBE4 File Offset: 0x0007BDE4
		// (set) Token: 0x06002636 RID: 9782 RVA: 0x0007DC0C File Offset: 0x0007BE0C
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

		// Token: 0x06002637 RID: 9783 RVA: 0x0007DC24 File Offset: 0x0007BE24
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
		}
	}
}
