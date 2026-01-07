using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000E2 RID: 226
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageIndexEditor : UITypeEditor
	{
		// Token: 0x06000F55 RID: 3925 RVA: 0x00067948 File Offset: 0x00065B48
		private void a(ImageList A_1, int A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1;
			A_3.Items.Add(new DictionaryEntry(global::a.a("ᒑᓗᓘᓗᓎᒒ"), -1));
			if (A_1 != null)
			{
				for (int i = 0; i < A_1.Images.Count; i++)
				{
					A_3.Items.Add(new DictionaryEntry(global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ"), i));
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

		// Token: 0x06000F56 RID: 3926 RVA: 0x00067A34 File Offset: 0x00065C34
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					ImageList a_ = null;
					object obj;
					if (context.Instance is ICustomTypeDescriptor)
					{
						obj = ((ICustomTypeDescriptor)context.Instance).GetPropertyOwner(context.PropertyDescriptor);
					}
					else
					{
						obj = context.Instance;
					}
					if (obj is GalleryItem)
					{
						Gallery gallery = ((GalleryItem)obj).j() as Gallery;
						if (gallery != null)
						{
							a_ = gallery.ImageList;
						}
					}
					else
					{
						Ribbon ribbon;
						if (obj is CommandBase)
						{
							ribbon = ((CommandBase)obj).Ribbon;
						}
						else if (obj is RibbonTab)
						{
							ribbon = ((RibbonTab)obj).Ribbon;
						}
						else
						{
							if (!(obj is RibbonContextualTab))
							{
								throw new InvalidOperationException();
							}
							ribbon = ((RibbonContextualTab)obj).Ribbon;
						}
						if (ribbon != null)
						{
							a_ = ribbon.ImageList;
						}
						else if (obj is CommandBase)
						{
							CommandBase commandBase = (CommandBase)obj;
							if (commandBase.c() != null)
							{
								a_ = commandBase.c().ImageList;
							}
							else if (commandBase.d() != null)
							{
								a_ = commandBase.d().ImageList;
							}
						}
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, (int)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((DictionaryEntry)listBox.SelectedItem).Value;
				}
			}
			return value;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00067BBA File Offset: 0x00065DBA
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00067BD0 File Offset: 0x00065DD0
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00067BE8 File Offset: 0x00065DE8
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
				if (obj is CommandBase)
				{
					return true;
				}
				if (obj is RibbonTab)
				{
					return true;
				}
				if (obj is RibbonContextualTab)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00067C48 File Offset: 0x00065E48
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
				if (obj is GalleryItem)
				{
					Gallery gallery = ((GalleryItem)obj).j() as Gallery;
					if (gallery != null)
					{
						imageList = gallery.ImageList;
					}
				}
				else
				{
					Ribbon ribbon = null;
					if (obj is CommandBase)
					{
						ribbon = ((CommandBase)obj).Ribbon;
					}
					else if (obj is RibbonTab)
					{
						ribbon = ((RibbonTab)obj).Ribbon;
					}
					else if (obj is RibbonContextualTab)
					{
						ribbon = ((RibbonContextualTab)obj).Ribbon;
					}
					if (ribbon != null)
					{
						imageList = ribbon.ImageList;
					}
					else if (obj is CommandBase)
					{
						CommandBase commandBase = (CommandBase)obj;
						if (commandBase.c() != null)
						{
							imageList = commandBase.c().ImageList;
						}
						else if (commandBase.d() != null)
						{
							imageList = commandBase.d().ImageList;
						}
					}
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

		// Token: 0x06000F5B RID: 3931 RVA: 0x00067DF0 File Offset: 0x00065FF0
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSDL.a(A_1, SystemPens.WindowFrame, rectangle);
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

		// Token: 0x06000F5C RID: 3932 RVA: 0x00067F44 File Offset: 0x00066144
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index != -1)
			{
				int a_ = (int)((DictionaryEntry)((ListBox)A_1).Items[A_2.Index]).Value;
				this.a(A_2.Graphics, A_2.Bounds, a_, A_2.ForeColor, this.a);
			}
		}

		// Token: 0x04000819 RID: 2073
		private IWindowsFormsEditorService a;

		// Token: 0x0400081A RID: 2074
		private ImageList a;
	}
}
