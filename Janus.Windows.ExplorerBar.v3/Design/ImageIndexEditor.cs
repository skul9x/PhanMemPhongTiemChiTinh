using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ExplorerBar.Design
{
	// Token: 0x02000049 RID: 73
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageIndexEditor : UITypeEditor
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x0001C78C File Offset: 0x0001A98C
		private void a(ExplorerBar A_1, int A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.ImageList;
			A_3.Items.Add(new ON(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Count; i++)
				{
					A_3.Items.Add(new ON(i, global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ")));
					if (i == A_2)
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

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001C87C File Offset: 0x0001AA7C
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
					this.a(a_, (int)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001C96E File Offset: 0x0001AB6E
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001C984 File Offset: 0x0001AB84
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001C99C File Offset: 0x0001AB9C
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

		// Token: 0x060004FB RID: 1275 RVA: 0x0001CA00 File Offset: 0x0001AC00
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
					int num = (int)e.Value;
					if (num != -1 && explorerBar.ImageList != null)
					{
						try
						{
							Image image = explorerBar.ImageList.Images[num];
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

		// Token: 0x060004FC RID: 1276 RVA: 0x0001CB20 File Offset: 0x0001AD20
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSE.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3 == -1)
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				if (A_5 != null)
				{
					A_1.DrawImage(A_5.Images[A_3], rectangle, 0, 0, A_5.ImageSize.Width, A_5.ImageSize.Height, GraphicsUnit.Pixel);
				}
				text = global::a.a("ᒲᓖᓊᓐᓎᓄ") + A_3 + global::a.a("ᓆ");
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

		// Token: 0x060004FD RID: 1277 RVA: 0x0001CC7C File Offset: 0x0001AE7C
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index != -1)
			{
				ON on = (ON)((ListBox)A_1).Items[A_2.Index];
				int a_ = (int)on.Object;
				this.a(A_2.Graphics, A_2.Bounds, a_, A_2.ForeColor, this.a);
			}
		}

		// Token: 0x04000278 RID: 632
		private IWindowsFormsEditorService a;

		// Token: 0x04000279 RID: 633
		private ImageList a;
	}
}
