using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Janus.Windows.GridEX.EditControls;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Design
{
	// Token: 0x02000182 RID: 386
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class EditBoxImageIndexEditor : UITypeEditor
	{
		// Token: 0x06001B2F RID: 6959 RVA: 0x000A1940 File Offset: 0x0009FB40
		private void a(EditBase A_1, int A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.ImageList;
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			A_3.Items.Add(new GridEXValueListItem(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Count; i++)
				{
					A_3.Items.Add(new GridEXValueListItem(i, global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ")));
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

		// Token: 0x06001B30 RID: 6960 RVA: 0x000A1A40 File Offset: 0x0009FC40
		private void a(EditBase A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.ImageList;
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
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

		// Token: 0x06001B31 RID: 6961 RVA: 0x000A1B44 File Offset: 0x0009FD44
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					if (!(context.Instance is EditBase))
					{
						throw new InvalidOperationException();
					}
					EditBase a_ = (EditBase)context.Instance;
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					if (value is int)
					{
						this.a(a_, (int)value, listBox);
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

		// Token: 0x06001B32 RID: 6962 RVA: 0x000A1C15 File Offset: 0x0009FE15
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x000A1C2B File Offset: 0x0009FE2B
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x000A1C40 File Offset: 0x0009FE40
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return context != null && context.Instance is EditBase;
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x000A1C58 File Offset: 0x0009FE58
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				if (!(e.Context.Instance is EditBase))
				{
					return;
				}
				EditBase editBase = (EditBase)e.Context.Instance;
				e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
				ImageList imageList = editBase.ImageList;
				if (imageList != null)
				{
					int num;
					if (e.Value is int)
					{
						num = (int)e.Value;
					}
					else
					{
						num = imageList.Images.IndexOfKey((string)e.Value);
					}
					if (num >= 0 && num < imageList.Images.Count)
					{
						e.Graphics.DrawImage(imageList.Images[num], e.Bounds, 0, 0, imageList.ImageSize.Width, imageList.ImageSize.Height, GraphicsUnit.Pixel);
					}
				}
			}
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x000A1D50 File Offset: 0x0009FF50
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSDI.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3 == -1)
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
				Font a_ = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f);
				rectangle = new Rectangle(rectangle.Right + 1, A_2.Top, A_2.Width - rectangle.Width - 2, A_2.Height);
				JNSCC jnscc = new JNSCC(true);
				jnscc.a(A_1, text, rectangle, a_, A_4);
				jnscc.c();
			}
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x000A1E90 File Offset: 0x000A0090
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

		// Token: 0x04000B46 RID: 2886
		private IWindowsFormsEditorService a;

		// Token: 0x04000B47 RID: 2887
		private ImageList a;

		// Token: 0x04000B48 RID: 2888
		private bool a;
	}
}
