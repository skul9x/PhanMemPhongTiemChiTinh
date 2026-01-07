using System;
using System.ComponentModel;
using System.Drawing;
using System.Web.UI.WebControls;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000177 RID: 375
	[ToolboxItem(false)]
	[CLSCompliant(true)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class ToolbarStyle : SimpleStyle
	{
		// Token: 0x06000658 RID: 1624 RVA: 0x00018D52 File Offset: 0x00017D52
		public ToolbarStyle()
		{
			this.CssClass = "crtoolbar";
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00018D6C File Offset: 0x00017D6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[NotifyParentProperty(false)]
		public new virtual FontInfo Font
		{
			get
			{
				return base.Font;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00018D84 File Offset: 0x00017D84
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x00018D9C File Offset: 0x00017D9C
		[NotifyParentProperty(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new virtual Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x00018DA8 File Offset: 0x00017DA8
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x00018DC0 File Offset: 0x00017DC0
		[DefaultValue("crtoolbar")]
		public new virtual string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				if (value.Length == 0)
				{
					base.CssClass = "crtoolbar";
				}
				else
				{
					base.CssClass = value;
				}
			}
		}

		// Token: 0x04000F09 RID: 3849
		public const string TOOLBAR_IMAGE_URL = "/CrystalReportWebFormViewer4/images/toolbar/";

		// Token: 0x04000F0A RID: 3850
		public const string CR_TOOLBAR = "crtoolbar";

		// Token: 0x04000F0B RID: 3851
		public const string CR_TOOLBAR_LIST = "crtoolbarlist";

		// Token: 0x04000F0C RID: 3852
		public const string CR_TOOLBAR_TEXTBOX = "crtoolbartextbox";
	}
}
