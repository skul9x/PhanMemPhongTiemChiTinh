using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x020001CE RID: 462
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageIndexEditor : UITypeEditor
	{
		// Token: 0x06001CCD RID: 7373 RVA: 0x000AC7A4 File Offset: 0x000AA9A4
		private void a(GridEX A_1, int A_2, Image A_3, ListBox A_4)
		{
			A_4.DrawItem += this.a;
			A_4.DrawMode = DrawMode.OwnerDrawFixed;
			A_4.ItemHeight = (int)A_4.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_3;
			this.a = A_1.ag();
			A_4.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			if (A_3 != null)
			{
				A_4.Items.Add(new GridEXValueListItem(-2, global::a.a("ᒑᒭᓎᓏᓊᓞᓕᓝᒒ")));
			}
			A_4.Items.Add(new GridEXValueListItem(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Count; i++)
				{
					A_4.Items.Add(new GridEXValueListItem(i, global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ")));
					if (i == A_2)
					{
						num = A_4.Items.Count - 1;
					}
				}
			}
			if (num == -1)
			{
				A_4.SelectedIndex = 0;
			}
			else
			{
				A_4.SelectedIndex = num;
			}
			A_4.BorderStyle = BorderStyle.None;
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000AC8DC File Offset: 0x000AAADC
		private void a(GridEX A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.ag();
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			A_3.Items.Clear();
			A_3.Items.Add(new GridEXValueListItem(global::a.a(""), global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Keys.Count; i++)
				{
					string text = this.a.Images.Keys[i];
					A_3.Items.Add(new GridEXValueListItem(text, text));
					if (string.Compare(text, A_2, true) == 0)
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

		// Token: 0x06001CCF RID: 7375 RVA: 0x000AC9EC File Offset: 0x000AABEC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					object obj = context.Instance;
					if (context.Instance is ICustomTypeDescriptor)
					{
						obj = ((ICustomTypeDescriptor)context.Instance).GetPropertyOwner(context.PropertyDescriptor);
					}
					GridEX a_;
					if (obj is GridEXColumn)
					{
						a_ = ((GridEXColumn)obj).GridEX;
					}
					else if (obj is GridEXTable)
					{
						a_ = ((GridEXTable)obj).GridEX;
					}
					else if (obj is GridEXColumnSet)
					{
						a_ = ((GridEXColumnSet)obj).a();
					}
					else
					{
						if (!(obj is GridEX))
						{
							throw new InvalidOperationException();
						}
						a_ = (GridEX)obj;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					Image a_2 = null;
					if (context.PropertyDescriptor.Name == global::a.a("ᒮᓛᓛᓘᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
					{
						Bitmap bitmap = JNSCD.i();
						bitmap.MakeTransparent(Color.Magenta);
						a_2 = bitmap;
					}
					if (value is int)
					{
						this.a(a_, (int)value, a_2, listBox);
					}
					else
					{
						this.a(a_, (string)value, listBox);
						this.a = true;
					}
					this.a.DropDownControl(listBox);
					value = ((GridEXValueListItem)listBox.SelectedItem).Value;
				}
			}
			return value;
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x000ACB55 File Offset: 0x000AAD55
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001CD1 RID: 7377 RVA: 0x000ACB6B File Offset: 0x000AAD6B
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06001CD2 RID: 7378 RVA: 0x000ACB80 File Offset: 0x000AAD80
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				if (context.Instance is GridEXColumn)
				{
					if (((GridEXColumn)context.Instance).GridEX != null)
					{
						return true;
					}
				}
				else if (context.Instance is GridEXTable)
				{
					if (((GridEXTable)context.Instance).GridEX != null)
					{
						return true;
					}
				}
				else if (context.Instance is GridEXColumnSet)
				{
					if (((GridEXColumnSet)context.Instance).a() != null)
					{
						return true;
					}
				}
				else if (context.Instance is GridEX)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001CD3 RID: 7379 RVA: 0x000ACC04 File Offset: 0x000AAE04
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				GridEX gridEX = null;
				if (e.Context.Instance is GridEXColumn)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)e.Context.Instance;
					gridEX = gridEXColumn.GridEX;
				}
				else if (e.Context.Instance is GridEXTable)
				{
					gridEX = ((GridEXTable)e.Context.Instance).GridEX;
				}
				else if (e.Context.Instance is GridEXColumnSet)
				{
					gridEX = ((GridEXColumnSet)e.Context.Instance).a();
				}
				else if (e.Context.Instance is GridEX)
				{
					gridEX = (GridEX)e.Context.Instance;
				}
				if (gridEX == null)
				{
					return;
				}
				e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
				ImageList imageList = gridEX.ag();
				int num = -1;
				if (e.Value is int)
				{
					num = (int)e.Value;
				}
				else if (e.Value is string && imageList != null && imageList.Images.ContainsKey((string)e.Value))
				{
					num = imageList.Images.IndexOfKey((string)e.Value);
				}
				if (imageList != null)
				{
					if (e.Value is string)
					{
						num = imageList.Images.IndexOfKey((string)e.Value);
					}
					else
					{
						num = (int)e.Value;
					}
					if (num >= 0 && num < imageList.Images.Count)
					{
						e.Graphics.DrawImage(imageList.Images[num], e.Bounds, 0, 0, imageList.ImageSize.Width, imageList.ImageSize.Height, GraphicsUnit.Pixel);
					}
				}
				if (num == -2)
				{
					Bitmap bitmap = JNSCD.i();
					bitmap.MakeTransparent(Color.Magenta);
					Image image = bitmap;
					if (image != null)
					{
						e.Graphics.DrawImage(image, e.Bounds, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
					}
				}
			}
		}

		// Token: 0x06001CD4 RID: 7380 RVA: 0x000ACE1C File Offset: 0x000AB01C
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSDI.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3 == -2)
			{
				A_1.DrawImage(this.a, rectangle, 0, 0, 16, 16, GraphicsUnit.Pixel);
				text = global::a.a("ᒑᓍᓎᓏᓊᓞᓕᓝᒒ");
			}
			else if (A_3 == -1)
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				A_1.DrawImage(A_5.Images[A_3], rectangle, 0, 0, A_5.ImageSize.Width, A_5.ImageSize.Height, GraphicsUnit.Pixel);
				if (this.a)
				{
					text = A_5.Images.Keys[A_3];
				}
				else
				{
					text = global::a.a("ᒲᓖᓊᓐᓎᓄ") + A_3 + global::a.a("ᓆ");
				}
			}
			if (text.Length > 0)
			{
				Font font = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f);
				rectangle = new Rectangle(rectangle.Right + 1, A_2.Top, A_2.Width - rectangle.Width - 2, A_2.Height);
				JNSCC jnscc = new JNSCC(true);
				jnscc.a(A_1, text, rectangle, font, A_4);
				jnscc.c();
				font.Dispose();
			}
		}

		// Token: 0x06001CD5 RID: 7381 RVA: 0x000ACF8C File Offset: 0x000AB18C
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index != -1)
			{
				GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)((ListBox)A_1).Items[A_2.Index];
				int a_ = -1;
				if (this.a)
				{
					if (this.a != null)
					{
						a_ = this.a.Images.IndexOfKey((string)gridEXValueListItem.Value);
					}
				}
				else
				{
					a_ = (int)gridEXValueListItem.Value;
				}
				this.a(A_2.Graphics, A_2.Bounds, a_, A_2.ForeColor, this.a);
			}
		}

		// Token: 0x04000C9C RID: 3228
		private IWindowsFormsEditorService a;

		// Token: 0x04000C9D RID: 3229
		private ImageList a;

		// Token: 0x04000C9E RID: 3230
		private Image a;

		// Token: 0x04000C9F RID: 3231
		private bool a;
	}
}
