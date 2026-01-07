using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.ButtonBar.Design
{
	// Token: 0x02000055 RID: 85
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class SmallImageKeyEditor : UITypeEditor
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x00021CF4 File Offset: 0x0001FEF4
		private void a(ButtonBar A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.SmallImageList;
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

		// Token: 0x060004A4 RID: 1188 RVA: 0x00021DE0 File Offset: 0x0001FFE0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					object obj;
					if (context.Instance is ICustomTypeDescriptor)
					{
						obj = ((ICustomTypeDescriptor)context.Instance).GetPropertyOwner(context.PropertyDescriptor);
					}
					else
					{
						obj = context.Instance;
					}
					ButtonBar a_;
					if (obj is ButtonBarGroup)
					{
						a_ = ((ButtonBarGroup)obj).ButtonBar;
					}
					else if (obj is ButtonBarItem)
					{
						a_ = ((ButtonBarItem)obj).ButtonBar;
					}
					else
					{
						if (!(obj is ButtonBar))
						{
							throw new InvalidOperationException();
						}
						a_ = (ButtonBar)obj;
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

		// Token: 0x060004A5 RID: 1189 RVA: 0x00021EE3 File Offset: 0x000200E3
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00021EF9 File Offset: 0x000200F9
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00021F10 File Offset: 0x00020110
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

		// Token: 0x060004A8 RID: 1192 RVA: 0x00021F64 File Offset: 0x00020164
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
					string text = (string)e.Value;
					if (text != null && text.Length > 0 && buttonBar.SmallImageList != null)
					{
						try
						{
							Image image = buttonBar.SmallImageList.Images[text];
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

		// Token: 0x060004A9 RID: 1193 RVA: 0x00022064 File Offset: 0x00020264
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

		// Token: 0x060004AA RID: 1194 RVA: 0x000221A4 File Offset: 0x000203A4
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

		// Token: 0x040002BD RID: 701
		private IWindowsFormsEditorService a;

		// Token: 0x040002BE RID: 702
		private ImageList a;
	}
}
