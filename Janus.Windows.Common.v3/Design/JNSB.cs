using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000005 RID: 5
	internal partial class JNSB : Form
	{
		// Token: 0x0600005E RID: 94 RVA: 0x0000319E File Offset: 0x0000219E
		internal JNSB()
		{
			this.a();
			base.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000031B3 File Offset: 0x000021B3
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000031B8 File Offset: 0x000021B8
		internal string a(Form A_1, ImageList A_2, string A_3)
		{
			this.a = A_2;
			this.a.Items.Clear();
			this.a.Items.Add(global::a.a(""));
			if (A_2 != null)
			{
				foreach (string text in A_2.Images.Keys)
				{
					if (text.Length > 0)
					{
						this.a.Items.Add(text);
					}
				}
			}
			this.a = true;
			this.a.ItemHeight = 18;
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.DrawItem += this.a;
			this.a.SelectedItem = A_3;
			if (base.ShowDialog(A_1) == DialogResult.OK)
			{
				return this.a.SelectedItem as string;
			}
			return null;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000032BC File Offset: 0x000022BC
		internal object a(Form A_1, ImageList A_2, int A_3)
		{
			this.a = A_2;
			this.a.Items.Clear();
			this.a.Items.Add(-1);
			if (A_2 != null)
			{
				for (int i = 0; i < A_2.Images.Count; i++)
				{
					this.a.Items.Add(i);
				}
			}
			this.a = false;
			this.a.ItemHeight = 18;
			this.a.DrawMode = DrawMode.OwnerDrawFixed;
			this.a.DrawItem += this.a;
			this.a.SelectedItem = A_3;
			if (base.ShowDialog(A_1) == DialogResult.OK)
			{
				return this.a.SelectedItem;
			}
			return null;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003388 File Offset: 0x00002388
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			Image image = null;
			Rectangle rectangle = new Rectangle(A_2.Bounds.X + 2, A_2.Bounds.Y + 2, A_2.Bounds.Height - 4, A_2.Bounds.Height - 4);
			A_2.DrawBackground();
			string text;
			if (this.a)
			{
				text = (string)this.a.Items[A_2.Index];
				if (text != null && text.Length > 0)
				{
					if (this.a != null)
					{
						image = this.a.Images[text];
					}
				}
				else
				{
					text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
				}
			}
			else
			{
				int num = (int)this.a.Items[A_2.Index];
				if (num == -1)
				{
					text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
				}
				else
				{
					text = global::a.a("ᒲᓖᓊᓐᓎᓄ") + num + global::a.a("ᓆ");
					if (this.a != null)
					{
						image = this.a.Images[num];
					}
				}
			}
			if (image != null)
			{
				A_2.Graphics.DrawImage(image, rectangle);
			}
			A_2.Graphics.DrawRectangle(Pens.Black, rectangle);
			rectangle = new Rectangle(rectangle.Right + 2, A_2.Bounds.Y, A_2.Bounds.Width - rectangle.Width - 4, A_2.Bounds.Height);
			Brush brush = new SolidBrush(A_2.ForeColor);
			StringFormat stringFormat = new StringFormat();
			stringFormat.LineAlignment = StringAlignment.Near;
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			A_2.Graphics.DrawString(text, A_2.Font, brush, rectangle, stringFormat);
			brush.Dispose();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000355E File Offset: 0x0000255E
		private void b(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003567 File Offset: 0x00002567
		private void c(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003570 File Offset: 0x00002570
		private void d(object A_1, EventArgs A_2)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003598 File Offset: 0x00002598
		private void a()
		{
			this.a = new ListBox();
			this.a = new Button();
			this.b = new Button();
			base.SuspendLayout();
			this.a.FormattingEnabled = true;
			this.a.Location = new Point(4, 4);
			this.a.Name = global::a.a("ᓕᓒᓜᓝᒫᓘᓡᒚ");
			this.a.Size = new Size(210, 186);
			this.a.TabIndex = 0;
			this.a.DoubleClick += this.d;
			this.a.DialogResult = DialogResult.Cancel;
			this.a.Location = new Point(115, 193);
			this.a.Name = global::a.a("ᓋᓝᓗᒬᓊᓗᓌᓎᓕ");
			this.a.Size = new Size(63, 30);
			this.a.TabIndex = 1;
			this.a.Text = global::a.a("ᒬᓊᓗᓌᓎᓕ");
			this.a.UseVisualStyleBackColor = true;
			this.a.Click += this.b;
			this.b.Location = new Point(41, 193);
			this.b.Name = global::a.a("ᓋᓝᓗᒸᒴ");
			this.b.Size = new Size(68, 30);
			this.b.TabIndex = 2;
			this.b.Text = global::a.a("ᒸᒴ");
			this.b.UseVisualStyleBackColor = true;
			this.b.Click += this.c;
			base.AcceptButton = this.b;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.a;
			base.ClientSize = new Size(219, 229);
			base.Controls.Add(this.b);
			base.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒭᓒᓊᓕᓘᓐ");
			this.Text = global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒭᓒᓊᓕᓘᓐ");
			base.Load += this.a;
			base.ResumeLayout(false);
		}

		// Token: 0x04000025 RID: 37
		private ImageList a;

		// Token: 0x04000026 RID: 38
		private bool a;

		// Token: 0x04000028 RID: 40
		private ListBox a;

		// Token: 0x04000029 RID: 41
		private Button a;

		// Token: 0x0400002A RID: 42
		private Button b;
	}
}
