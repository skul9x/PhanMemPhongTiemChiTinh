using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.EditControls;
using Janus.Windows.UI.CommandBars;
using Janus.Windows.UI.Dock;
using Janus.Windows.UI.StatusBar;
using Janus.Windows.UI.Tab;

namespace Janus.Windows.UI.Design
{
	// Token: 0x02000107 RID: 263
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageIndexEditor : UITypeEditor
	{
		// Token: 0x06001A6E RID: 6766 RVA: 0x000AB2D0 File Offset: 0x000A94D0
		private void a(ImageList A_1, int A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1;
			A_3.Items.Add(new ON(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (A_1 != null)
			{
				for (int i = 0; i < A_1.Images.Count; i++)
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

		// Token: 0x06001A6F RID: 6767 RVA: 0x000AB3B0 File Offset: 0x000A95B0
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
					ImageList imageList;
					if (obj is UICommand)
					{
						imageList = ((UICommand)obj).au().GetImageList(true, null);
					}
					else if (obj is UIStatusBarPanel)
					{
						imageList = ((UIStatusBarPanel)obj).a.a.ImageList;
					}
					else if (obj is UITabPage)
					{
						imageList = ((UITabPage)obj).TabControl.ImageList;
					}
					else if (obj is UIPanelBase)
					{
						imageList = ((UIPanelBase)obj).PanelManager.ImageList;
					}
					else if (obj is UIButton)
					{
						imageList = ((UIButton)obj).ImageList;
					}
					else if (obj is UIGroupBox)
					{
						imageList = ((UIGroupBox)obj).ImageList;
					}
					else if (obj is UICheckBase)
					{
						imageList = ((UICheckBase)obj).ImageList;
					}
					else
					{
						if (!(obj is UIComboBoxItem))
						{
							throw new InvalidOperationException();
						}
						imageList = ((UIComboBoxItem)obj).a().ImageList;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(imageList, (int)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x000AB54C File Offset: 0x000A974C
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x000AB562 File Offset: 0x000A9762
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x000AB578 File Offset: 0x000A9778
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
				if (obj is UICommand)
				{
					return true;
				}
				if (obj is UIStatusBarPanel)
				{
					return true;
				}
				if (obj is UITabPage)
				{
					return true;
				}
				if (obj is UIPanelBase)
				{
					return true;
				}
				if (obj is UIButton)
				{
					return true;
				}
				if (obj is UIGroupBox)
				{
					return true;
				}
				if (obj is UICheckBase)
				{
					return true;
				}
				if (obj is UIComboBoxItem)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x000AB608 File Offset: 0x000A9808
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
					imageList = ((UICommand)obj).au().GetImageList(true, null);
				}
				else if (obj is UIStatusBarPanel)
				{
					imageList = ((UIStatusBarPanel)obj).a.a.ImageList;
				}
				else if (obj is UITabPage)
				{
					imageList = ((UITabPage)obj).TabControl.ImageList;
				}
				else if (obj is UIPanelBase)
				{
					imageList = ((UIPanelBase)obj).PanelManager.ImageList;
				}
				else if (obj is UIButton)
				{
					imageList = ((UIButton)obj).ImageList;
				}
				else if (obj is UIGroupBox)
				{
					imageList = ((UIGroupBox)obj).ImageList;
				}
				else if (obj is UICheckBase)
				{
					imageList = ((UICheckBase)obj).ImageList;
				}
				else if (obj is UIComboBoxItem)
				{
					imageList = ((UIComboBoxItem)obj).a().ImageList;
				}
				if (imageList != null)
				{
					int num = (int)e.Value;
					if (num >= 0 && num < imageList.Images.Count)
					{
						try
						{
							Image image = imageList.Images[num];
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

		// Token: 0x06001A74 RID: 6772 RVA: 0x000AB7C4 File Offset: 0x000A99C4
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSBD.a(A_1, SystemPens.WindowFrame, rectangle);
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

		// Token: 0x06001A75 RID: 6773 RVA: 0x000AB918 File Offset: 0x000A9B18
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

		// Token: 0x04000B15 RID: 2837
		private IWindowsFormsEditorService a;

		// Token: 0x04000B16 RID: 2838
		private ImageList a;
	}
}
