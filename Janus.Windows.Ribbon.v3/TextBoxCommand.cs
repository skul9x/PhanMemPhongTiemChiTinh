using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000083 RID: 131
	public class TextBoxCommand : ContainerControlCommand
	{
		// Token: 0x06000BE4 RID: 3044 RVA: 0x0004FFEA File Offset: 0x0004E1EA
		public TextBoxCommand()
		{
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0004FFF2 File Offset: 0x0004E1F2
		public TextBoxCommand(string key) : base(key)
		{
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0004FFFB File Offset: 0x0004E1FB
		public TextBoxCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00050006 File Offset: 0x0004E206
		public TextBoxCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x00050024 File Offset: 0x0004E224
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the System.Windows.Forms.TextBox control associated with the command.")]
		public TextBox TextBox
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TextBox();
					this.a.Enabled = this.Enabled;
				}
				return this.a;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00050050 File Offset: 0x0004E250
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x00050058 File Offset: 0x0004E258
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public override Control Control
		{
			get
			{
				return this.TextBox;
			}
			set
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᒉᓒᓜᒉᓗᓘᓝᒉᓙᓘᓜᓜᓒᓋᓕᓎᒉᓝᓘᒉᓜᓎᓝᒉᓝᓑᓎᒉᓌᓘᓗᓝᓛᓘᓕᒉᓏᓘᓛᒉᓝᓑᓒᓜᒉᓌᓘᓖᓖᓊᓗᓍᒗᒉᒾᓜᓎᒉᓊᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒬᓘᓖᓖᓊᓗᓍᒉᓒᓗᓜᓝᓎᓊᓍ"));
			}
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00050069 File Offset: 0x0004E269
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing && this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x04000644 RID: 1604
		private new TextBox a;
	}
}
