using System;
using System.ComponentModel;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.UI;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000082 RID: 130
	public class ComboBoxCommand : ContainerControlCommand
	{
		// Token: 0x06000BDB RID: 3035 RVA: 0x0004FEC0 File Offset: 0x0004E0C0
		public ComboBoxCommand()
		{
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0004FEC8 File Offset: 0x0004E0C8
		public ComboBoxCommand(string key) : base(key)
		{
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0004FED1 File Offset: 0x0004E0D1
		public ComboBoxCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0004FEDC File Offset: 0x0004E0DC
		public ComboBoxCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x0004FEFC File Offset: 0x0004E0FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the UIComboBox control associated with the command.")]
		public UIComboBox ComboBox
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIComboBox();
					((IRibbonEditControl)this.a).ActAsRibbonEditControl = true;
					this.a.VisualStyle = Janus.Windows.UI.VisualStyle.Office2007;
					this.a.Enabled = this.Enabled;
				}
				return this.a;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x0004FF4B File Offset: 0x0004E14B
		// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x0004FF53 File Offset: 0x0004E153
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Control Control
		{
			get
			{
				return this.ComboBox;
			}
			set
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᒉᓒᓜᒉᓗᓘᓝᒉᓙᓘᓜᓜᓒᓋᓕᓎᒉᓝᓘᒉᓜᓎᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓏᓘᓛᒉᓝᓑᓒᓜᒉᓌᓘᓖᓖᓊᓗᓍᒗᒉᒾᓜᓎᒉᓊᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒬᓘᓖᓖᓊᓗᓍᒉᓒᓗᓜᓝᓎᓊᓍ"));
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0004FF64 File Offset: 0x0004E164
		protected override void OnBeforePaint()
		{
			base.OnBeforePaint();
			if (this.ComboBox != null && base.Ribbon != null)
			{
				this.ComboBox.Office2007ColorScheme = JNSDL.a(base.Ribbon.Office2007ColorScheme);
				this.ComboBox.Office2007CustomColor = base.Ribbon.Office2007CustomColor;
			}
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0004FFB8 File Offset: 0x0004E1B8
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && this.a != null)
			{
				((IRibbonEditControl)this.a).ActAsRibbonEditControl = false;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x04000643 RID: 1603
		private new UIComboBox a;
	}
}
