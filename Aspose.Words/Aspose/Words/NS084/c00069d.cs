using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Aspose.Words.NS084
{
	// Token: 0x02000626 RID: 1574
	internal partial class c00069d : Form
	{
		// Token: 0x06003BAC RID: 15276 RVA: 0x0013E784 File Offset: 0x0013C984
		private c00069d()
		{
			this.m00123d();
			this.f001de4 = new RadioButton[]
			{
				this.f001dd4,
				this.f001dd5,
				this.f001dd6
			};
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x0013E800 File Offset: 0x0013CA00
		public static bool m001238(Bitmap p0, string p1, bool p2)
		{
			if (Control.ModifierKeys == (Keys.Control | Keys.Alt))
			{
				return c00069d.m00123b("Test skipped since Alt+Control is hold.");
			}
			c00069d.m0000c3();
			c00069d.p000554 = p0;
			c00069d.f000adf = p1;
			c00069d.p000555 = c00069d.m001244(c00069d.f000adf);
			if (c00069d.p000555 != null)
			{
				c00069d.p000556 = c00069d.m00123c(c00069d.p000554, c00069d.p000555);
				if (c00069d.p000556 == null && Control.ModifierKeys != Keys.Alt)
				{
					return true;
				}
				if (p2)
				{
					return c00069d.p000556 == null || c00069d.m00123b("Images do not match.");
				}
			}
			Application.ThreadException += c00069d.m00123a;
			c00069d c00069d = new c00069d();
			bool result = DialogResult.OK == c00069d.ShowDialog();
			Application.ThreadException -= c00069d.m00123a;
			return result;
		}

		// Token: 0x06003BAF RID: 15279 RVA: 0x0013E8C0 File Offset: 0x0013CAC0
		public static void m001239(Bitmap p0)
		{
			c00069d c00069d = new c00069d();
			c00069d.m0000c3();
			c00069d.p000554 = p0;
			c00069d.f000adf = string.Empty;
			c00069d.p000555 = null;
			c00069d.ShowDialog();
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x0013E8F8 File Offset: 0x0013CAF8
		private static void m00123a(object p0, ThreadExceptionEventArgs p1)
		{
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x0013E8FC File Offset: 0x0013CAFC
		public static bool m00123b(string p0)
		{
			c00069d.f001abd = p0;
			if (c00069d.f001dd1)
			{
				throw new InvalidOperationException(p0);
			}
			return false;
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06003BB2 RID: 15282 RVA: 0x0013E914 File Offset: 0x0013CB14
		// (set) Token: 0x06003BB3 RID: 15283 RVA: 0x0013E920 File Offset: 0x0013CB20
		public static Bitmap p000554
		{
			get
			{
				return c00069d.f001de5[0];
			}
			set
			{
				c00069d.f001de5[0] = value;
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06003BB4 RID: 15284 RVA: 0x0013E92C File Offset: 0x0013CB2C
		// (set) Token: 0x06003BB5 RID: 15285 RVA: 0x0013E938 File Offset: 0x0013CB38
		public static Bitmap p000555
		{
			get
			{
				return c00069d.f001de5[1];
			}
			set
			{
				c00069d.f001de5[1] = value;
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003BB6 RID: 15286 RVA: 0x0013E944 File Offset: 0x0013CB44
		// (set) Token: 0x06003BB7 RID: 15287 RVA: 0x0013E950 File Offset: 0x0013CB50
		public static Bitmap p000556
		{
			get
			{
				return c00069d.f001de5[2];
			}
			set
			{
				c00069d.f001de5[2] = value;
			}
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x0013E95C File Offset: 0x0013CB5C
		public static void m0000c3()
		{
			c00069d.p000554 = null;
			c00069d.p000555 = null;
			c00069d.p000556 = null;
			c00069d.f000adf = string.Empty;
			c00069d.f001abd = string.Empty;
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x0013E984 File Offset: 0x0013CB84
		public static Bitmap m00123c(Bitmap p0, Bitmap p1)
		{
			if (p0 == null || p1 == null)
			{
				return null;
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					p0.Save(memoryStream, c00069d.f001de3);
					p1.Save(memoryStream2, c00069d.f001de3);
					if (c00069d.m0007f2(memoryStream.ToArray(), memoryStream2.ToArray(), (int)memoryStream.Length))
					{
						return null;
					}
				}
			}
			Bitmap bitmap = new Bitmap((p1.Width > p0.Width) ? p1.Width : p0.Width, (p1.Height > p0.Height) ? p1.Height : p0.Height);
			for (int i = 0; i < p1.Height; i++)
			{
				for (int j = 0; j < p1.Width; j++)
				{
					Color color = Color.Red;
					if (p0.Width > j && p0.Height > i && p1.Width > j && p1.Height > i && p0.GetPixel(j, i) == p1.GetPixel(j, i))
					{
						color = Color.Black;
					}
					bitmap.SetPixel(j, i, color);
				}
			}
			return bitmap;
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x0013EB00 File Offset: 0x0013CD00
		private void m00123d()
		{
			this.f001dd9 = new StatusBar();
			this.f001dda = new StatusBarPanel();
			this.f001ddb = new StatusBarPanel();
			this.f001ddc = new SaveFileDialog();
			this.f001dde = new Button();
			this.f001ddf = new Button();
			this.f001de0 = new Button();
			this.f001ddd = new Panel();
			this.f001dd8 = new Panel();
			this.f001dd4 = new RadioButton();
			this.f001dd5 = new RadioButton();
			this.f001dd6 = new RadioButton();
			this.f001dd7 = new PictureBox();
			((ISupportInitialize)this.f001dda).BeginInit();
			((ISupportInitialize)this.f001ddb).BeginInit();
			this.f001ddd.SuspendLayout();
			this.f001dd8.SuspendLayout();
			base.SuspendLayout();
			this.f001dd9.Font = new Font("Tahoma", 8f);
			this.f001dd9.Location = new Point(0, 732);
			this.f001dd9.Name = "mStatusBar";
			this.f001dd9.Panels.AddRange(new StatusBarPanel[]
			{
				this.f001dda,
				this.f001ddb
			});
			this.f001dd9.ShowPanels = true;
			this.f001dd9.Size = new Size(800, 24);
			this.f001dd9.TabIndex = 80;
			this.f001ddb.AutoSize = StatusBarPanelAutoSize.Spring;
			this.f001ddb.Width = 684;
			this.f001dde.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.f001dde.BackColor = Color.FromArgb(192, 192, 255);
			this.f001dde.Font = new Font("Tahoma", 8f, FontStyle.Bold);
			this.f001dde.ForeColor = Color.Blue;
			this.f001dde.Location = new Point(8, 14);
			this.f001dde.Name = "mSaveButton";
			this.f001dde.Size = new Size(48, 28);
			this.f001dde.TabIndex = 20;
			this.f001dde.Text = "SAVE";
			this.f001dde.Click += this.m00123e;
			this.f001ddf.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.f001ddf.BackColor = Color.FromArgb(192, 255, 192);
			this.f001ddf.Font = new Font("Tahoma", 12f, FontStyle.Bold);
			this.f001ddf.ForeColor = Color.Green;
			this.f001ddf.Location = new Point(64, 8);
			this.f001ddf.Name = "mPassButton";
			this.f001ddf.Size = new Size(112, 40);
			this.f001ddf.TabIndex = 30;
			this.f001ddf.Text = "PASS";
			this.f001ddf.Click += this.m00123f;
			this.f001de0.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.f001de0.BackColor = Color.FromArgb(255, 192, 192);
			this.f001de0.DialogResult = DialogResult.Cancel;
			this.f001de0.Font = new Font("Tahoma", 12f, FontStyle.Bold);
			this.f001de0.ForeColor = Color.Red;
			this.f001de0.Location = new Point(664, 8);
			this.f001de0.Name = "mFailButton";
			this.f001de0.Size = new Size(128, 40);
			this.f001de0.TabIndex = 70;
			this.f001de0.Text = "FAIL";
			this.f001de0.Click += this.m001240;
			this.f001ddd.Controls.Add(this.f001dde);
			this.f001ddd.Controls.Add(this.f001ddf);
			this.f001ddd.Controls.Add(this.f001de0);
			this.f001ddd.Controls.Add(this.f001dd8);
			this.f001ddd.Dock = DockStyle.Bottom;
			this.f001ddd.Location = new Point(0, 676);
			this.f001ddd.Name = "mButtonsPanel";
			this.f001ddd.Size = new Size(800, 56);
			this.f001ddd.TabIndex = 5;
			this.f001dd8.Anchor = AnchorStyles.Bottom;
			this.f001dd8.Controls.Add(this.f001dd4);
			this.f001dd8.Controls.Add(this.f001dd5);
			this.f001dd8.Controls.Add(this.f001dd6);
			this.f001dd8.Location = new Point(328, 8);
			this.f001dd8.Name = "mButtonPanel";
			this.f001dd8.Size = new Size(184, 40);
			this.f001dd8.TabIndex = 71;
			this.f001dd4.Anchor = AnchorStyles.None;
			this.f001dd4.Appearance = Appearance.Button;
			this.f001dd4.BackColor = Color.Transparent;
			this.f001dd4.CheckAlign = ContentAlignment.MiddleCenter;
			this.f001dd4.FlatStyle = FlatStyle.Popup;
			this.f001dd4.Font = new Font("Tahoma", 8.25f);
			this.f001dd4.Location = new Point(4, 6);
			this.f001dd4.Name = "mSourceRadioButton";
			this.f001dd4.Size = new Size(52, 28);
			this.f001dd4.TabIndex = 50;
			this.f001dd4.Text = "Source";
			this.f001dd4.TextAlign = ContentAlignment.MiddleCenter;
			this.f001dd4.CheckedChanged += this.m001248;
			this.f001dd5.Anchor = AnchorStyles.None;
			this.f001dd5.Appearance = Appearance.Button;
			this.f001dd5.BackColor = Color.Transparent;
			this.f001dd5.CheckAlign = ContentAlignment.MiddleCenter;
			this.f001dd5.FlatStyle = FlatStyle.Popup;
			this.f001dd5.Font = new Font("Tahoma", 8.25f);
			this.f001dd5.Location = new Point(128, 6);
			this.f001dd5.Name = "mModelRadioButton";
			this.f001dd5.Size = new Size(52, 28);
			this.f001dd5.TabIndex = 60;
			this.f001dd5.Text = "Model";
			this.f001dd5.TextAlign = ContentAlignment.MiddleCenter;
			this.f001dd5.CheckedChanged += this.m001248;
			this.f001dd6.Anchor = AnchorStyles.None;
			this.f001dd6.Appearance = Appearance.Button;
			this.f001dd6.CheckAlign = ContentAlignment.MiddleCenter;
			this.f001dd6.Font = new Font("Tahoma", 8.25f);
			this.f001dd6.Location = new Point(0, 0);
			this.f001dd6.Name = "mDeltaRadioButton";
			this.f001dd6.Size = new Size(184, 40);
			this.f001dd6.TabIndex = 40;
			this.f001dd6.Text = "<= Delta =>   ";
			this.f001dd6.TextAlign = ContentAlignment.MiddleCenter;
			this.f001dd6.CheckedChanged += this.m001248;
			this.f001dd7.BackColor = this.BackColor;
			this.f001dd7.Location = new Point(8, 8);
			this.f001dd7.Size = new Size(784, 740);
			this.f001dd7.SizeMode = PictureBoxSizeMode.AutoSize;
			this.f001dd7.TabIndex = 6;
			this.f001dd7.TabStop = false;
			base.AcceptButton = this.f001ddf;
			this.AutoScaleBaseSize = new Size(5, 13);
			base.CancelButton = this.f001de0;
			base.ClientSize = new Size(800, 756);
			base.ControlBox = false;
			base.Controls.Add(this.f001ddd);
			base.Controls.Add(this.f001dd9);
			base.Controls.Add(this.f001dd7);
			base.FormBorderStyle = FormBorderStyle.SizableToolWindow;
			this.MinimumSize = new Size(520, 500);
			((ISupportInitialize)this.f001dda).EndInit();
			((ISupportInitialize)this.f001ddb).EndInit();
			this.f001ddd.ResumeLayout(false);
			this.f001dd8.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x0013F3A8 File Offset: 0x0013D5A8
		private void m00123e(object p0, EventArgs p1)
		{
			this.f001ddc.FileName = c00069d.f000adf;
			this.f001ddc.InitialDirectory = Path.GetDirectoryName(c00069d.f000adf);
			this.f001ddc.RestoreDirectory = true;
			c00069d.p000555 = this.p000557;
			DialogResult dialogResult = this.f001ddc.ShowDialog(this);
			if (DialogResult.OK == dialogResult)
			{
				this.p000557.Save(this.f001ddc.FileName, c00069d.f001de3);
			}
			base.BringToFront();
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x0013F424 File Offset: 0x0013D624
		private void m00123f(object p0, EventArgs p1)
		{
			c00069d.f001abd = "Manual verification of image '" + c00069d.f000adf + "' passed.";
			bool flag = Control.ModifierKeys == Keys.Control;
			if (flag)
			{
				c00069d.p000554.Save(c00069d.f000adf, c00069d.f001de3);
				c00069d.f001abd = c00069d.f001abd + "\r\nModel saved to '" + c00069d.f000adf + "'.";
			}
			Trace.WriteLine(c00069d.f001abd);
			base.DialogResult = DialogResult.OK;
			base.Close();
		}

		// Token: 0x06003BBE RID: 15294 RVA: 0x0013F4A4 File Offset: 0x0013D6A4
		private void m001240(object p0, EventArgs p1)
		{
			c00069d.f001abd = "Manual verification of image '" + c00069d.f000adf + "' failed.";
			Trace.WriteLine(c00069d.f001abd);
			base.DialogResult = DialogResult.Abort;
			c00069d.m00123b(c00069d.f001abd);
			base.Close();
		}

		// Token: 0x06003BBF RID: 15295 RVA: 0x0013F4E4 File Offset: 0x0013D6E4
		protected override void OnActivated(EventArgs e)
		{
			base.OnActivated(e);
			if (this.f001de7)
			{
				return;
			}
			this.f001de7 = true;
			this.p0001fe = 0;
			this.Text = c00069d.f000adf;
			Rectangle clientRectangle = this.f001dd7.ClientRectangle;
			clientRectangle.Inflate(8, 8);
			clientRectangle.Height = Math.Min(clientRectangle.Height, Screen.PrimaryScreen.Bounds.Height - 128);
			base.ClientSize = clientRectangle.Size;
		}

		// Token: 0x06003BC0 RID: 15296 RVA: 0x0013F568 File Offset: 0x0013D768
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.f001de7 = false;
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003BC1 RID: 15297 RVA: 0x0013F578 File Offset: 0x0013D778
		public Bitmap p000557
		{
			get
			{
				return c00069d.f001de5[this.p0001fe];
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x0013F588 File Offset: 0x0013D788
		// (set) Token: 0x06003BC3 RID: 15299 RVA: 0x0013F590 File Offset: 0x0013D790
		public int p0001fe
		{
			get
			{
				return this.f000f49;
			}
			set
			{
				this.f000f49 = value;
				this.m001241();
			}
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x0013F5A0 File Offset: 0x0013D7A0
		public void m001241()
		{
			this.f001dd7.Image = c00069d.f001de5[this.p0001fe];
			this.m001242();
			this.m001243();
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x0013F5C8 File Offset: 0x0013D7C8
		public void m001242()
		{
			string text = string.Empty;
			switch (this.p0001fe)
			{
			case 0:
				text = "Source image is displayed.";
				break;
			case 1:
				text = string.Concat(new string[]
				{
					"Model image '",
					c00069d.f000adf,
					"' ",
					(c00069d.p000555 == null) ? "wasn't " : string.Empty,
					"loaded."
				});
				break;
			case 2:
				if (c00069d.p000556 == null)
				{
					text = "There is no delta image, either images match or model wasn't found.";
				}
				else
				{
					text = "Images do not match, delta is displayed.";
				}
				break;
			}
			if (this.p000557 != null)
			{
				this.f001dda.Text = string.Format("{0}x{1}", this.p000557.Size.Width, this.p000557.Size.Height);
			}
			else
			{
				this.f001dda.Text = string.Empty;
			}
			this.f001ddb.Text = text;
		}

		// Token: 0x06003BC6 RID: 15302 RVA: 0x0013F6C8 File Offset: 0x0013D8C8
		public void m001243()
		{
			this.f001dde.Enabled = (this.p0001fe == 0);
			if (!this.f001de4[this.p0001fe].Checked)
			{
				this.f001de4[this.p0001fe].Checked = true;
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x0013F708 File Offset: 0x0013D908
		// (set) Token: 0x06003BC8 RID: 15304 RVA: 0x0013F710 File Offset: 0x0013D910
		public static string p000558
		{
			get
			{
				return c00069d.f001de6;
			}
			set
			{
				c00069d.f001de6 = Path.GetDirectoryName(value + "\\") + "\\";
			}
		}

		// Token: 0x06003BC9 RID: 15305 RVA: 0x0013F734 File Offset: 0x0013D934
		public static Bitmap m001244(string p0)
		{
			if (!File.Exists(p0))
			{
				return null;
			}
			Bitmap result;
			using (Stream stream = new FileStream(p0, FileMode.Open))
			{
				result = new Bitmap(stream);
			}
			return result;
		}

		// Token: 0x06003BCA RID: 15306 RVA: 0x0013F778 File Offset: 0x0013D978
		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			this.f001de1 = new c00069c(this);
			this.f001dd7.MouseMove += this.m001246;
			this.f001dd7.MouseDown += this.m001245;
			this.f001dd7.DoubleClick += this.m001247;
			base.Width = Math.Min(c00069d.p000554.Width + 8, Screen.PrimaryScreen.Bounds.Width);
			if (c00069d.f001dd2)
			{
				base.CenterToScreen();
			}
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x0013F814 File Offset: 0x0013DA14
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			this.m001245(this, e);
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x0013F828 File Offset: 0x0013DA28
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			this.m001246(this, e);
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x0013F83C File Offset: 0x0013DA3C
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			this.m001247(this, e);
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x0013F850 File Offset: 0x0013DA50
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.Insert)
			{
				Clipboard.SetDataObject(c00069d.f000adf);
			}
			else if (keyData == Keys.Left)
			{
				base.Location = new Point(base.Location.X - 1, base.Location.Y);
			}
			else if (keyData == Keys.Right)
			{
				base.Location = new Point(base.Location.X + 1, base.Location.Y);
			}
			else if (keyData == Keys.Up)
			{
				base.Location = new Point(base.Location.X, base.Location.Y - 1);
			}
			else if (keyData == Keys.Down)
			{
				base.Location = new Point(base.Location.X, base.Location.Y + 1);
			}
			else if (keyData == Keys.D1)
			{
				this.p0001fe = 0;
			}
			else if (keyData == Keys.D3)
			{
				this.p0001fe = 1;
			}
			else
			{
				if (keyData != Keys.D2)
				{
					return base.ProcessCmdKey(ref msg, keyData);
				}
				this.p0001fe = 2;
			}
			return true;
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x0013F970 File Offset: 0x0013DB70
		private void m001245(object p0, MouseEventArgs p1)
		{
			this.f001de2 = this.f001dd7.Location;
		}

		// Token: 0x06003BD0 RID: 15312 RVA: 0x0013F984 File Offset: 0x0013DB84
		private void m001246(object p0, MouseEventArgs p1)
		{
			if (MouseButtons.Left == Control.MouseButtons && 0 < this.f001de1.f001dcb.X)
			{
				this.f001dd7.Location = new Point(this.f001de2.X - this.f001de1.f001dcc, this.f001de2.Y - this.f001de1.f001dcd);
				base.Location = new Point(this.f001de1.f001dca.X + this.f001de1.f001dcc, this.f001de1.f001dca.Y + this.f001de1.f001dcd);
			}
		}

		// Token: 0x06003BD1 RID: 15313 RVA: 0x0013FA38 File Offset: 0x0013DC38
		private void m001247(object p0, EventArgs p1)
		{
			this.f001dd7.Location = new Point(8, 8);
		}

		// Token: 0x06003BD2 RID: 15314 RVA: 0x0013FA4C File Offset: 0x0013DC4C
		private void m001248(object p0, EventArgs p1)
		{
			int num = Array.IndexOf(this.f001de4, p0);
			if (num != this.p0001fe && this.f001de4[num].Checked)
			{
				this.p0001fe = num;
			}
		}

		// Token: 0x06003BD3 RID: 15315 RVA: 0x0013FA88 File Offset: 0x0013DC88
		public static bool m0007f2(byte[] p0, byte[] p1, int p2)
		{
			for (int i = 0; i < p2; i++)
			{
				if (p0[i] != p1[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04002B6F RID: 11119
		public const int f001dce = 0;

		// Token: 0x04002B70 RID: 11120
		public const int f001dcf = 1;

		// Token: 0x04002B71 RID: 11121
		public const int f001dd0 = 2;

		// Token: 0x04002B72 RID: 11122
		public static bool f001dd1 = false;

		// Token: 0x04002B73 RID: 11123
		public static bool f001dd2 = true;

		// Token: 0x04002B74 RID: 11124
		public static string f001abd;

		// Token: 0x04002B75 RID: 11125
		public static string f000adf = string.Empty;

		// Token: 0x04002B77 RID: 11127
		private RadioButton f001dd4;

		// Token: 0x04002B78 RID: 11128
		private RadioButton f001dd5;

		// Token: 0x04002B79 RID: 11129
		private RadioButton f001dd6;

		// Token: 0x04002B7A RID: 11130
		private PictureBox f001dd7;

		// Token: 0x04002B7B RID: 11131
		private Panel f001dd8;

		// Token: 0x04002B7C RID: 11132
		private StatusBar f001dd9;

		// Token: 0x04002B7D RID: 11133
		private StatusBarPanel f001dda;

		// Token: 0x04002B7E RID: 11134
		private StatusBarPanel f001ddb;

		// Token: 0x04002B7F RID: 11135
		private SaveFileDialog f001ddc;

		// Token: 0x04002B80 RID: 11136
		private Panel f001ddd;

		// Token: 0x04002B81 RID: 11137
		private Button f001dde;

		// Token: 0x04002B82 RID: 11138
		private Button f001ddf;

		// Token: 0x04002B83 RID: 11139
		private Button f001de0;

		// Token: 0x04002B84 RID: 11140
		private c00069c f001de1;

		// Token: 0x04002B85 RID: 11141
		private Point f001de2;

		// Token: 0x04002B86 RID: 11142
		private static readonly ImageFormat f001de3 = ImageFormat.Png;

		// Token: 0x04002B87 RID: 11143
		private RadioButton[] f001de4;

		// Token: 0x04002B88 RID: 11144
		private static Bitmap[] f001de5 = new Bitmap[3];

		// Token: 0x04002B89 RID: 11145
		private static string f001de6 = string.Empty;

		// Token: 0x04002B8A RID: 11146
		private int f000f49;

		// Token: 0x04002B8B RID: 11147
		private bool f001de7;
	}
}
