using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x0200033F RID: 831
	public class HtmlAudio : HtmlContainerControl
	{
		// Token: 0x0600264A RID: 9802 RVA: 0x0007DD99 File Offset: 0x0007BF99
		public HtmlAudio() : base("audio")
		{
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x0600264B RID: 9803 RVA: 0x0007DDA8 File Offset: 0x0007BFA8
		// (set) Token: 0x0600264C RID: 9804 RVA: 0x0007DC0C File Offset: 0x0007BE0C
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

		// Token: 0x0600264D RID: 9805 RVA: 0x0007DC24 File Offset: 0x0007BE24
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			base.PreProcessRelativeReferenceAttribute(writer, "src");
			base.RenderAttributes(writer);
		}
	}
}
