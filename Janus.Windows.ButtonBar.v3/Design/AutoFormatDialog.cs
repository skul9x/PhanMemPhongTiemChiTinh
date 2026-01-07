using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000036 RID: 54
	public partial class AutoFormatDialog : Form
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x0001FACA File Offset: 0x0001DCCA
		public AutoFormatDialog()
		{
			this.a();
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001FAF8 File Offset: 0x0001DCF8
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			try
			{
				this.a.Images.Add(JNSF.a());
				this.a.Images.Add(JNSF.b());
				this.a.Images.Add(JNSF.c());
				this.b.Images.Add(JNSF.a());
				this.b.Images.Add(JNSF.b());
				this.b.Images.Add(JNSF.c());
				this.a.Items.Add(ButtonBarStyle.CommonDialog);
				this.a.Items.Add(ButtonBarStyle.Office2000);
				this.a.Items.Add(ButtonBarStyle.Office2003);
				this.a.Items.Add(ButtonBarStyle.OfficeXP);
				this.a.Items.Add(ButtonBarStyle.OutlookExpress);
				this.a.Items.Add(ButtonBarStyle.VisualStudio);
				this.a.Items.Add(ButtonBarStyle.VS2005);
				ButtonBarGroup buttonBarGroup = this.a.Groups[0];
				for (int i = 0; i < buttonBarGroup.Items.Count; i++)
				{
					buttonBarGroup.Items[i].SmallImageIndex = i;
					buttonBarGroup.Items[i].LargeImageIndex = i;
				}
				this.a.SetButtonBarStyle(ButtonBarStyle.VisualStudio);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001FCB0 File Offset: 0x0001DEB0
		private void a()
		{
			this.a = new Container();
			ButtonBarGroup buttonBarGroup = new ButtonBarGroup();
			ButtonBarItem buttonBarItem = new ButtonBarItem();
			ButtonBarItem buttonBarItem2 = new ButtonBarItem();
			ButtonBarItem buttonBarItem3 = new ButtonBarItem();
			ButtonBarGroup buttonBarGroup2 = new ButtonBarGroup();
			this.a = new ButtonBar();
			this.b = new ImageList(this.a);
			this.a = new ImageList(this.a);
			this.a = new ListBox();
			this.a = new Label();
			this.b = new Label();
			this.a = new Button();
			this.b = new Button();
			((ISupportInitialize)this.a).BeginInit();
			base.SuspendLayout();
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			buttonBarItem.Text = global::a.a("ᒲᓝᓎᓖᒉᒚ");
			buttonBarItem.ToolTipText = null;
			buttonBarItem2.Text = global::a.a("ᒲᓝᓎᓖᒉᒛ");
			buttonBarItem2.ToolTipText = null;
			buttonBarItem3.Text = global::a.a("ᒲᓝᓎᓖᒉᒜ");
			buttonBarItem3.ToolTipText = null;
			buttonBarGroup.Items.AddRange(new ButtonBarItem[]
			{
				buttonBarItem,
				buttonBarItem2,
				buttonBarItem3
			});
			buttonBarGroup.Text = global::a.a("ᒰᓛᓘᓞᓙᒉᒚ");
			buttonBarGroup2.Text = global::a.a("ᒰᓛᓘᓞᓙᒉᒛ");
			this.a.Groups.AddRange(new ButtonBarGroup[]
			{
				buttonBarGroup,
				buttonBarGroup2
			});
			this.a.LargeImageList = this.b;
			this.a.LargeImageSize = new Size(32, 32);
			this.a.Location = new Point(152, 24);
			this.a.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒫᓊᓛᒚ");
			this.a.Size = new Size(152, 264);
			this.a.SmallImageList = this.a;
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᓋᓞᓝᓝᓘᓗᒫᓊᓛᒚ");
			this.a.ThemedAreas = ThemedArea.None;
			this.b.ColorDepth = ColorDepth.Depth32Bit;
			this.b.ImageSize = new Size(32, 32);
			this.b.TransparentColor = Color.Transparent;
			this.a.ColorDepth = ColorDepth.Depth32Bit;
			this.a.ImageSize = new Size(16, 16);
			this.a.TransparentColor = Color.Transparent;
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left);
			this.a.Location = new Point(8, 24);
			this.a.Name = global::a.a("ᓕᓒᓜᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(128, 264);
			this.a.TabIndex = 1;
			this.a.SelectedIndexChanged += this.a;
			this.a.AutoSize = true;
			this.a.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.a.Location = new Point(8, 8);
			this.a.Name = global::a.a("ᓕᓊᓋᓎᓕᒚ");
			this.a.Size = new Size(57, 13);
			this.a.TabIndex = 2;
			this.a.Text = global::a.a("ᒯᓘᓛᓖᓊᓝᓜᒣ");
			this.b.AutoSize = true;
			this.b.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			this.b.Location = new Point(152, 8);
			this.b.Name = global::a.a("ᓕᓊᓋᓎᓕᒛ");
			this.b.Size = new Size(55, 13);
			this.b.TabIndex = 3;
			this.b.Text = global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒣ");
			this.a.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.a.Location = new Point(136, 299);
			this.a.Name = global::a.a("ᓘᓔᒫᓞᓝᓝᓘᓗ");
			this.a.Size = new Size(80, 24);
			this.a.TabIndex = 4;
			this.a.Text = global::a.a("ᒸᒴ");
			this.a.Click += this.b;
			this.b.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.b.DialogResult = DialogResult.Cancel;
			this.b.Location = new Point(224, 299);
			this.b.Name = global::a.a("ᓌᓊᓗᓌᓎᓕᒫᓞᓝᓝᓘᓗ");
			this.b.Size = new Size(80, 24);
			this.b.TabIndex = 5;
			this.b.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.b.Click += this.c;
			base.AcceptButton = this.a;
			base.CancelButton = this.b;
			base.ClientSize = new Size(312, 335);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			this.Font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Name = global::a.a("ᒪᓞᓝᓘᒯᓘᓛᓖᓊᓝᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᓊᓞᓝᓘᒯᓘᓛᓖᓊᓝᒭᓒᓊᓕᓘᓐ");
			((ISupportInitialize)this.a).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000202D9 File Offset: 0x0001E4D9
		private void a(object A_1, EventArgs A_2)
		{
			this.a.SetButtonBarStyle((ButtonBarStyle)this.a.SelectedItem);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x000202F6 File Offset: 0x0001E4F6
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x000202FE File Offset: 0x0001E4FE
		public ButtonBar ButtonBar
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00020307 File Offset: 0x0001E507
		private void b(object A_1, EventArgs A_2)
		{
			if (this.b != null && this.a.SelectedItem != null)
			{
				base.DialogResult = DialogResult.OK;
				this.b.SetButtonBarStyle((ButtonBarStyle)this.a.SelectedItem);
			}
			base.Close();
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00020346 File Offset: 0x0001E546
		private void c(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x0400023A RID: 570
		private ButtonBar a;

		// Token: 0x0400023B RID: 571
		private ListBox a;

		// Token: 0x0400023C RID: 572
		private Label a;

		// Token: 0x0400023D RID: 573
		private Label b;

		// Token: 0x0400023E RID: 574
		private Button a;

		// Token: 0x0400023F RID: 575
		private Button b;

		// Token: 0x04000240 RID: 576
		private ImageList a;

		// Token: 0x04000241 RID: 577
		private ImageList b;

		// Token: 0x04000243 RID: 579
		private ButtonBar b;
	}
}
