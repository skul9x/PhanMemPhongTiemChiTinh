using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Janus.Windows.Common.Design
{
	// Token: 0x02000002 RID: 2
	internal class JNSA : UserControl, ITypeDescriptorContext, IServiceProvider
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020C8 File Offset: 0x000010C8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020E8 File Offset: 0x000010E8
		private void a()
		{
			this.a = new Button();
			base.SuspendLayout();
			this.a.Dock = DockStyle.Right;
			this.a.Location = new Point(211, 0);
			this.a.Name = global::a.a("ᓋᓞᓝᓝᓘᓗᒚ");
			this.a.Size = new Size(24, 22);
			this.a.TabIndex = 0;
			this.a.Text = global::a.a("ᒗᒗᒗ");
			this.a.TextAlign = ContentAlignment.BottomRight;
			this.a.UseVisualStyleBackColor = true;
			this.a.Click += this.b;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = SystemColors.Window;
			base.Controls.Add(this.a);
			base.Name = global::a.a("ᒲᓖᓊᓐᓎᒮᓍᓒᓝᓘᓛ");
			base.Size = new Size(235, 22);
			base.Load += this.a;
			base.ResumeLayout(false);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002218 File Offset: 0x00001218
		internal JNSA()
		{
			this.a();
			this.a = SystemColors.ControlDark;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002234 File Offset: 0x00001234
		internal void a(object A_1, JanusSuperTip A_2, string A_3, string A_4, string A_5, ITypeDescriptorContext A_6, IServiceProvider A_7)
		{
			this.a = A_2;
			this.a = A_1;
			this.a = A_6;
			this.a = A_7;
			this.a = 0;
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(A_1);
			this.a = properties.Find(A_3, true);
			this.b = properties.Find(A_4, true);
			this.c = properties.Find(A_5, true);
			this.b();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000022A0 File Offset: 0x000012A0
		private void b()
		{
			if (this.a.ShouldSerializeValue(this.a))
			{
				this.a = 0;
			}
			else if (this.c.ShouldSerializeValue(this.a))
			{
				this.a = 1;
			}
			else if (this.b.ShouldSerializeValue(this.a))
			{
				this.a = 2;
			}
			base.Invalidate();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002305 File Offset: 0x00001305
		private void a(object A_1, EventArgs A_2)
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002308 File Offset: 0x00001308
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Brush brush = new SolidBrush(this.BackColor);
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			int num = base.Height - 6;
			Pen pen = new Pen(this.a);
			StringFormat stringFormat = new StringFormat();
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			Rectangle clientRectangle = base.ClientRectangle;
			string str;
			switch (this.a)
			{
			case 1:
				str = global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢᒣ");
				break;
			case 2:
				str = global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡᒣ");
				break;
			default:
				str = global::a.a("ᒲᓖᓊᓐᓎᒣ");
				break;
			}
			Rectangle clientRectangle2 = new Rectangle(4, 3, num, num);
			Image image = this.c();
			if (image != null)
			{
				e.Graphics.DrawImage(image, clientRectangle2);
			}
			clientRectangle2.Width--;
			clientRectangle2.Height--;
			e.Graphics.DrawRectangle(pen, Rectangle.Inflate(clientRectangle2, 1, 1));
			clientRectangle2 = new Rectangle(base.ClientRectangle.X + num + 6, base.ClientRectangle.Top + 1, base.ClientRectangle.Width - num - 8, base.ClientRectangle.Height - 2);
			Brush brush2 = new SolidBrush(this.ForeColor);
			string text = global::a.a("");
			if (image == null)
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				switch (this.a)
				{
				case 0:
					text = image.GetType().Name;
					break;
				case 1:
					text = (string)this.c.GetValue(this.a);
					break;
				case 2:
				{
					int num2 = (int)this.b.GetValue(this.a);
					text = global::a.a("ᒲᓖᓊᓐᓎᓄ") + num2 + global::a.a("ᓆ");
					break;
				}
				}
			}
			text = str + global::a.a("ᒉ") + text;
			e.Graphics.DrawString(text, this.Font, brush2, clientRectangle2, stringFormat);
			brush2.Dispose();
			clientRectangle2 = base.ClientRectangle;
			clientRectangle2.Width--;
			clientRectangle2.Height--;
			e.Graphics.DrawRectangle(pen, clientRectangle2);
			pen.Dispose();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002584 File Offset: 0x00001584
		private Image c()
		{
			Image result = null;
			if (this.a != null)
			{
				switch (this.a)
				{
				case 0:
					if (this.a != null)
					{
						result = (Image)this.a.GetValue(this.a);
					}
					break;
				case 1:
					if (this.c != null)
					{
						string text = (string)this.c.GetValue(this.a);
						if (text.Length > 0 && this.a != null && this.a.ImageList != null && this.a.ImageList.Images.ContainsKey(text))
						{
							result = this.a.ImageList.Images[text];
						}
					}
					break;
				case 2:
					if (this.b != null)
					{
						int num = (int)this.b.GetValue(this.a);
						if (num != -1 && this.a != null && this.a.ImageList != null && num >= 0 && num < this.a.ImageList.Images.Count)
						{
							result = this.a.ImageList.Images[num];
						}
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000026CC File Offset: 0x000016CC
		internal void d()
		{
			if (this.a != null)
			{
				this.a.SetValue(this.a, null);
				this.b.SetValue(this.a, -1);
				this.c.SetValue(this.a, global::a.a(""));
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002728 File Offset: 0x00001728
		internal void e()
		{
			if (this.a != null && this.a != null)
			{
				UITypeEditor uitypeEditor = this.a.GetEditor(typeof(UITypeEditor)) as UITypeEditor;
				if (uitypeEditor != null)
				{
					this.a.SetValue(this.a, uitypeEditor.EditValue(this, this.a, this.a.GetValue(this.a)));
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002794 File Offset: 0x00001794
		internal void f()
		{
			if (this.a != null)
			{
				JNSB jnsb = new JNSB();
				string text = jnsb.a(base.FindForm(), this.a.ImageList, (string)this.c.GetValue(this.a));
				if (text != null)
				{
					this.c.SetValue(this.a, text);
				}
				jnsb.Dispose();
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000027F8 File Offset: 0x000017F8
		internal void g()
		{
			if (this.a != null)
			{
				JNSB jnsb = new JNSB();
				object obj = jnsb.a(base.FindForm(), this.a.ImageList, (int)this.b.GetValue(this.a));
				if (obj != null)
				{
					this.b.SetValue(this.a, obj);
				}
				jnsb.Dispose();
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000285C File Offset: 0x0000185C
		private void b(object A_1, EventArgs A_2)
		{
			JNSI jnsi = new JNSI();
			if (jnsi.a(this) == DialogResult.OK)
			{
				this.b();
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000287F File Offset: 0x0000187F
		IContainer ITypeDescriptorContext.Container
		{
			get
			{
				return this.a.Container;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000288C File Offset: 0x0000188C
		object ITypeDescriptorContext.Instance
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002894 File Offset: 0x00001894
		void ITypeDescriptorContext.OnComponentChanged()
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002896 File Offset: 0x00001896
		bool ITypeDescriptorContext.OnComponentChanging()
		{
			return true;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002899 File Offset: 0x00001899
		PropertyDescriptor ITypeDescriptorContext.PropertyDescriptor
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000028A1 File Offset: 0x000018A1
		object IServiceProvider.GetService(Type serviceType)
		{
			return this.a.Site.GetService(serviceType);
		}

		// Token: 0x04000001 RID: 1
		private IContainer a;

		// Token: 0x04000002 RID: 2
		private Button a;

		// Token: 0x04000003 RID: 3
		private Color a;

		// Token: 0x04000004 RID: 4
		internal object a;

		// Token: 0x04000005 RID: 5
		private ITypeDescriptorContext a;

		// Token: 0x04000006 RID: 6
		private IServiceProvider a;

		// Token: 0x04000007 RID: 7
		internal int a;

		// Token: 0x04000008 RID: 8
		private JanusSuperTip a;

		// Token: 0x04000009 RID: 9
		internal PropertyDescriptor a;

		// Token: 0x0400000A RID: 10
		internal PropertyDescriptor b;

		// Token: 0x0400000B RID: 11
		internal PropertyDescriptor c;
	}
}
