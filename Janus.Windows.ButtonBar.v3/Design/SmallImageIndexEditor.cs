using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000053 RID: 83
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class SmallImageIndexEditor : UITypeEditor
	{
		// Token: 0x06000491 RID: 1169 RVA: 0x00021334 File Offset: 0x0001F534
		private void a(ButtonBar A_1, int A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.SmallImageList;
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

		// Token: 0x06000492 RID: 1170 RVA: 0x00021424 File Offset: 0x0001F624
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ButtonBar a_;
					if (context.Instance is ButtonBarGroup)
					{
						a_ = ((ButtonBarGroup)context.Instance).ButtonBar;
					}
					else if (context.Instance is ButtonBarItem)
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
					this.a(a_, (int)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00021516 File Offset: 0x0001F716
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0002152C File Offset: 0x0001F72C
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00021544 File Offset: 0x0001F744
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				if (context.Instance is ButtonBarGroup)
				{
					if (((ButtonBarGroup)context.Instance).ButtonBar != null)
					{
						return true;
					}
				}
				else if (context.Instance is ButtonBarItem && ((ButtonBarItem)context.Instance).ButtonBar != null)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00021598 File Offset: 0x0001F798
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				ButtonBar buttonBar;
				if (e.Context.Instance is ButtonBarGroup)
				{
					buttonBar = ((ButtonBarGroup)e.Context.Instance).ButtonBar;
				}
				else
				{
					if (!(e.Context.Instance is ButtonBarItem))
					{
						return;
					}
					buttonBar = ((ButtonBarItem)e.Context.Instance).ButtonBar;
				}
				if (buttonBar != null)
				{
					int num = (int)e.Value;
					if (num != -1 && buttonBar.SmallImageList != null)
					{
						try
						{
							Image image = buttonBar.SmallImageList.Images[num];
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

		// Token: 0x06000497 RID: 1175 RVA: 0x00021690 File Offset: 0x0001F890
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSJ.a(A_1, SystemPens.WindowFrame, rectangle);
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
				stringFormat.Alignment = StringAlignment.Near;
				stringFormat.LineAlignment = StringAlignment.Center;
				Brush brush = new SolidBrush(A_4);
				A_1.DrawString(text, font, brush, rectangle, stringFormat);
				brush.Dispose();
				font.Dispose();
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000217E4 File Offset: 0x0001F9E4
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

		// Token: 0x040002B9 RID: 697
		private IWindowsFormsEditorService a;

		// Token: 0x040002BA RID: 698
		private ImageList a;
	}
}
