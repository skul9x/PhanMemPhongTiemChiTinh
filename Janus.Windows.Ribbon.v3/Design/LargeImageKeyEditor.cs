using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x020000E5 RID: 229
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class LargeImageKeyEditor : UITypeEditor
	{
		// Token: 0x06000F70 RID: 3952 RVA: 0x00068B6C File Offset: 0x00066D6C
		private void a(ImageList A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1;
			A_3.Items.Add(new DictionaryEntry(global::a.a("ᒑᓗᓘᓗᓎᒒ"), null));
			if (A_1 != null)
			{
				for (int i = 0; i < A_1.Images.Count; i++)
				{
					string text = A_1.Images.Keys[i];
					A_3.Items.Add(new DictionaryEntry(text, text));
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

		// Token: 0x06000F71 RID: 3953 RVA: 0x00068C48 File Offset: 0x00066E48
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
					if (!(obj is CommandBase))
					{
						throw new InvalidOperationException();
					}
					Ribbon ribbon = ((CommandBase)obj).Ribbon;
					if (ribbon != null)
					{
						a_ = ribbon.LargeImageList;
					}
					else if (obj is CommandBase)
					{
						CommandBase commandBase = obj as CommandBase;
						if (commandBase.d() != null)
						{
							a_ = commandBase.d().LargeImageList;
						}
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, (string)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((DictionaryEntry)listBox.SelectedItem).Value;
				}
			}
			return value;
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00068D5E File Offset: 0x00066F5E
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00068D74 File Offset: 0x00066F74
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x00068D8C File Offset: 0x00066F8C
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
			}
			return false;
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x00068DD8 File Offset: 0x00066FD8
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
				if (!(obj is CommandBase))
				{
					throw new InvalidOperationException();
				}
				Ribbon ribbon = ((CommandBase)obj).Ribbon;
				if (ribbon != null)
				{
					imageList = ribbon.LargeImageList;
				}
				else if (obj is CommandBase)
				{
					CommandBase commandBase = obj as CommandBase;
					if (commandBase.d() != null)
					{
						imageList = commandBase.d().LargeImageList;
					}
				}
				if (imageList != null)
				{
					string text = (string)e.Value;
					if (text != null && text.Length > 0 && imageList.Images.ContainsKey(text))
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

		// Token: 0x06000F76 RID: 3958 RVA: 0x00068F20 File Offset: 0x00067120
		private void a(Graphics A_1, Rectangle A_2, string A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSDL.a(A_1, SystemPens.WindowFrame, rectangle);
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

		// Token: 0x06000F77 RID: 3959 RVA: 0x00069060 File Offset: 0x00067260
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index != -1)
			{
				string a_ = (string)((DictionaryEntry)((ListBox)A_1).Items[A_2.Index]).Value;
				this.a(A_2.Graphics, A_2.Bounds, a_, A_2.ForeColor, this.a);
			}
		}

		// Token: 0x0400081F RID: 2079
		private IWindowsFormsEditorService a;

		// Token: 0x04000820 RID: 2080
		private ImageList a;
	}
}
