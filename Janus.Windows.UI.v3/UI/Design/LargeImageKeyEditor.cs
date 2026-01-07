using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;

namespace Janus.Windows.UI.Design
{
	// Token: 0x0200010D RID: 269
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class LargeImageKeyEditor : UITypeEditor
	{
		// Token: 0x06001B48 RID: 6984 RVA: 0x000AF1A4 File Offset: 0x000AD3A4
		private void a(ImageList A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1;
			A_3.Items.Add(new ON(global::a.a(""), global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1 != null)
			{
				for (int i = 0; i < A_1.Images.Count; i++)
				{
					string text = A_1.Images.Keys[i];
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

		// Token: 0x06001B49 RID: 6985 RVA: 0x000AF27C File Offset: 0x000AD47C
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
					ImageList a_;
					if (obj is UICommand)
					{
						a_ = ((UICommand)obj).au().GetImageList(false, null);
					}
					else
					{
						if (!(obj is UIPanelBase))
						{
							throw new InvalidOperationException();
						}
						a_ = ((UIPanelBase)obj).PanelManager.LargeImageList;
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

		// Token: 0x06001B4A RID: 6986 RVA: 0x000AF37A File Offset: 0x000AD57A
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000AF390 File Offset: 0x000AD590
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000AF3A8 File Offset: 0x000AD5A8
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			if (context != null)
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
				if (obj is UICommand || obj is UIPanelBase)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000AF3FC File Offset: 0x000AD5FC
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				ImageList imageList = null;
				object obj;
				if (e.Context.Instance is ICustomTypeDescriptor)
				{
					obj = ((ICustomTypeDescriptor)e.Context.Instance).GetPropertyOwner(e.Context.PropertyDescriptor);
				}
				else
				{
					obj = e.Context.Instance;
				}
				if (obj is UICommand)
				{
					imageList = ((UICommand)obj).au().GetImageList(false, null);
				}
				else if (obj is UIPanelBase)
				{
					imageList = ((UIPanelBase)obj).PanelManager.LargeImageList;
				}
				if (imageList != null)
				{
					string text = (string)e.Value;
					if (text.Length > 0 && imageList.Images.ContainsKey(text))
					{
						try
						{
							Image image = imageList.Images[text];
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

		// Token: 0x06001B4E RID: 6990 RVA: 0x000AF520 File Offset: 0x000AD720
		private void a(Graphics A_1, Rectangle A_2, string A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSBD.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3.Length == 0)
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

		// Token: 0x06001B4F RID: 6991 RVA: 0x000AF65C File Offset: 0x000AD85C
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

		// Token: 0x04000B5B RID: 2907
		private IWindowsFormsEditorService a;

		// Token: 0x04000B5C RID: 2908
		private ImageList a;
	}
}
