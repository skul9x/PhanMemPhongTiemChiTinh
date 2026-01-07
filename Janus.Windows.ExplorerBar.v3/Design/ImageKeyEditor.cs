using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x0200004A RID: 74
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageKeyEditor : UITypeEditor
	{
		// Token: 0x060004FF RID: 1279 RVA: 0x0001CCE8 File Offset: 0x0001AEE8
		private void a(ExplorerBar A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.ImageList;
			A_3.Items.Add(new ON(global::a.a(""), global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Count; i++)
				{
					string text = this.a.Images.Keys[i];
					A_3.Items.Add(new ON(text, text));
					if (text == A_2)
					{
						num = A_3.Items.Count - 1;
					}
				}
			}
			if (num == -1)
			{
				A_3.SelectedIndex = 0;
			}
			else
			{
				A_3.SelectedIndex = num;
			}
			A_3.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ExplorerBar a_;
					if (context.Instance is ExplorerBarGroup)
					{
						a_ = ((ExplorerBarGroup)context.Instance).ExplorerBar;
					}
					else if (context.Instance is ExplorerBarItem)
					{
						a_ = ((ExplorerBarItem)context.Instance).ExplorerBar;
					}
					else
					{
						if (!(context.Instance is ExplorerBar))
						{
							throw new InvalidOperationException();
						}
						a_ = (ExplorerBar)context.Instance;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, (string)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001CEC6 File Offset: 0x0001B0C6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001CEDC File Offset: 0x0001B0DC
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001CEF4 File Offset: 0x0001B0F4
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				if (context.Instance is ExplorerBarItem)
				{
					if (((ExplorerBarItem)context.Instance).ExplorerBar != null)
					{
						return true;
					}
				}
				else if (context.Instance is ExplorerBarGroup)
				{
					if (((ExplorerBarGroup)context.Instance).ExplorerBar != null)
					{
						return true;
					}
				}
				else if (context.Instance is ExplorerBar)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001CF58 File Offset: 0x0001B158
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				ExplorerBar explorerBar;
				if (e.Context.Instance is ExplorerBarItem)
				{
					explorerBar = ((ExplorerBarItem)e.Context.Instance).ExplorerBar;
				}
				else if (e.Context.Instance is ExplorerBarGroup)
				{
					explorerBar = ((ExplorerBarGroup)e.Context.Instance).ExplorerBar;
				}
				else
				{
					if (!(e.Context.Instance is ExplorerBar))
					{
						return;
					}
					explorerBar = (ExplorerBar)e.Context.Instance;
				}
				if (explorerBar != null)
				{
					string text = (string)e.Value;
					if (text != null && text.Length > 0 && explorerBar.ImageList != null)
					{
						try
						{
							Image image = explorerBar.ImageList.Images[text];
							e.Graphics.DrawImage(image, e.Bounds, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
							return;
						}
						catch
						{
						}
					}
					e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
				}
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001D080 File Offset: 0x0001B280
		private void a(Graphics A_1, Rectangle A_2, string A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSE.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3 == null || A_3 == global::a.a(""))
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				if (A_5 != null)
				{
					A_1.DrawImage(A_5.Images[A_3], rectangle, 0, 0, A_5.ImageSize.Width, A_5.ImageSize.Height, GraphicsUnit.Pixel);
				}
				text = A_3;
			}
			if (text.Length > 0)
			{
				Font font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f);
				rectangle = new Rectangle(rectangle.Right + 1, A_2.Top, A_2.Width - rectangle.Width - 2, A_2.Height);
				StringFormat stringFormat = new StringFormat(StringFormatFlags.NoWrap);
				stringFormat.HotkeyPrefix = HotkeyPrefix.Show;
				stringFormat.Alignment = StringAlignment.Near;
				stringFormat.LineAlignment = StringAlignment.Center;
				Brush brush = new SolidBrush(A_4);
				A_1.DrawString(text, font, brush, rectangle, stringFormat);
				brush.Dispose();
				font.Dispose();
			}
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001D1D0 File Offset: 0x0001B3D0
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index != -1)
			{
				ON on = (ON)((ListBox)A_1).Items[A_2.Index];
				string a_ = (string)on.Object;
				this.a(A_2.Graphics, A_2.Bounds, a_, A_2.ForeColor, this.a);
			}
		}

		// Token: 0x0400027A RID: 634
		private IWindowsFormsEditorService a;

		// Token: 0x0400027B RID: 635
		private ImageList a;
	}
}
