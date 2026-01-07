using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000056 RID: 86
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class LargeImageKeyEditor : UITypeEditor
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x00022210 File Offset: 0x00020410
		private void a(ButtonBar A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			A_3.Items.Add(new ON(global::a.a(""), global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1 != null && A_1.LargeImageList != null)
			{
				this.a = A_1.LargeImageList;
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

		// Token: 0x060004AD RID: 1197 RVA: 0x00022300 File Offset: 0x00020500
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ButtonBar a_;
					if (context.Instance is ButtonBarItem)
					{
						a_ = ((ButtonBarItem)context.Instance).ButtonBar;
					}
					else
					{
						if (!(context.Instance is ButtonBar))
						{
							throw new InvalidOperationException();
						}
						a_ = (ButtonBar)context.Instance;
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

		// Token: 0x060004AE RID: 1198 RVA: 0x000223D2 File Offset: 0x000205D2
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000223E8 File Offset: 0x000205E8
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000223FD File Offset: 0x000205FD
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance is ButtonBarItem && ((ButtonBarItem)context.Instance).ButtonBar != null;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00022424 File Offset: 0x00020624
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				if (!(e.Context.Instance is ButtonBarItem))
				{
					return;
				}
				ButtonBar buttonBar = ((ButtonBarItem)e.Context.Instance).ButtonBar;
				if (buttonBar != null)
				{
					string text = (string)e.Value;
					if (text != null && text.Length > 0 && buttonBar.LargeImageList != null)
					{
						try
						{
							Image image = buttonBar.LargeImageList.Images[text];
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

		// Token: 0x060004B2 RID: 1202 RVA: 0x000224FC File Offset: 0x000206FC
		private void a(Graphics A_1, Rectangle A_2, string A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSJ.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3 == null || A_3.Length == 0)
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
				stringFormat.Alignment = StringAlignment.Near;
				stringFormat.LineAlignment = StringAlignment.Center;
				Brush brush = new SolidBrush(A_4);
				A_1.DrawString(text, font, brush, rectangle, stringFormat);
				brush.Dispose();
				font.Dispose();
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0002263C File Offset: 0x0002083C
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

		// Token: 0x040002BF RID: 703
		private IWindowsFormsEditorService a;

		// Token: 0x040002C0 RID: 704
		private ImageList a;
	}
}
