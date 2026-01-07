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
	// Token: 0x0200010B RID: 267
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageKeyEditor : UITypeEditor
	{
		// Token: 0x06001B36 RID: 6966 RVA: 0x000AE5CC File Offset: 0x000AC7CC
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

		// Token: 0x06001B37 RID: 6967 RVA: 0x000AE6A4 File Offset: 0x000AC8A4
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
					this.a(imageList, (string)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000AE840 File Offset: 0x000ACA40
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x000AE856 File Offset: 0x000ACA56
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x000AE86C File Offset: 0x000ACA6C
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

		// Token: 0x06001B3B RID: 6971 RVA: 0x000AE8FC File Offset: 0x000ACAFC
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

		// Token: 0x06001B3C RID: 6972 RVA: 0x000AEABC File Offset: 0x000ACCBC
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

		// Token: 0x06001B3D RID: 6973 RVA: 0x000AEBF8 File Offset: 0x000ACDF8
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

		// Token: 0x04000B57 RID: 2903
		private IWindowsFormsEditorService a;

		// Token: 0x04000B58 RID: 2904
		private ImageList a;
	}
}
