using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000069 RID: 105
	public class CheckBoxCommand : ContainerControlCommand
	{
		// Token: 0x06000A5F RID: 2655 RVA: 0x00044BBE File Offset: 0x00042DBE
		public CheckBoxCommand()
		{
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00044BC6 File Offset: 0x00042DC6
		public CheckBoxCommand(string key) : base(key)
		{
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00044BCF File Offset: 0x00042DCF
		public CheckBoxCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00044BDA File Offset: 0x00042DDA
		public CheckBoxCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00044BF8 File Offset: 0x00042DF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the CheckBox control associated with the command.")]
		public UICheckBox CheckBox
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UICheckBox();
					this.a.Text = base.Text;
					this.a.ShowFocusRectangle = false;
					this.a.Enabled = this.Enabled;
					this.a.BackColor = Color.Transparent;
					this.a.VisualStyle = VisualStyle.Office2007;
					this.a.Height = 22;
					this.a.AutoSize = false;
					this.a.CheckedChanged += this.a;
				}
				return this.a;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00044C9B File Offset: 0x00042E9B
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x00044CA3 File Offset: 0x00042EA3
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public override Control Control
		{
			get
			{
				return this.CheckBox;
			}
			set
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᒉᓒᓜᒉᓗᓘᓝᒉᓙᓘᓜᓜᓒᓋᓕᓎᒉᓝᓘᒉᓜᓎᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓏᓘᓛᒉᓝᓑᓒᓜᒉᓌᓘᓖᓖᓊᓗᓍᒗᒉᒾᓜᓎᒉᓊᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒬᓘᓖᓖᓊᓗᓍᒉᓒᓗᓜᓝᓎᓊᓍ"));
			}
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x00044CB4 File Offset: 0x00042EB4
		protected override void OnBeforePaint()
		{
			base.OnBeforePaint();
			if (this.CheckBox != null && base.Ribbon != null)
			{
				this.CheckBox.ForeColor = base.Ribbon.a.dn;
				this.CheckBox.Office2007ColorScheme = JNSDL.a(base.Ribbon.Office2007ColorScheme);
				this.CheckBox.Office2007CustomColor = base.Ribbon.Office2007CustomColor;
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00044D23 File Offset: 0x00042F23
		private new void a(object A_1, EventArgs A_2)
		{
			base.Checked = this.a.Checked;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x00044D36 File Offset: 0x00042F36
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && this.CheckBox != null)
			{
				this.CheckBox.CheckedChanged -= this.a;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x00044D73 File Offset: 0x00042F73
		protected override void OnCheckedChanged(CommandEventArgs e)
		{
			if (this.CheckBox != null)
			{
				this.CheckBox.Checked = base.Checked;
			}
			base.OnCheckedChanged(e);
		}

		// Token: 0x040005BA RID: 1466
		private new UICheckBox a;
	}
}
