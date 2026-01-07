using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000BA RID: 186
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageIndexEditor : UITypeEditor
	{
		// Token: 0x06000BE4 RID: 3044 RVA: 0x0004742C File Offset: 0x0004562C
		private void a(TimeLine A_1, int A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.al();
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			A_3.Items.Add(new TimeLineValueListItem(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Count; i++)
				{
					A_3.Items.Add(new TimeLineValueListItem(i, global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ")));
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

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0004752C File Offset: 0x0004572C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					TimeLine a_;
					if (context.Instance is TimeLine)
					{
						a_ = (TimeLine)context.Instance;
					}
					else if (context.Instance is TimeLineField)
					{
						a_ = ((TimeLineField)context.Instance).TimeLine;
					}
					else
					{
						if (!(context.Instance is TimeLineFormatCondition))
						{
							return value;
						}
						a_ = ((TimeLineFormatCondition)context.Instance).TimeLine;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					this.a(a_, (int)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((TimeLineValueListItem)listBox.SelectedItem).Value;
				}
			}
			return value;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0004761A File Offset: 0x0004581A
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00047630 File Offset: 0x00045830
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x00047645 File Offset: 0x00045845
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				if (context.Instance is TimeLine)
				{
					return true;
				}
				if (context.Instance is TimeLineFormatCondition)
				{
					return true;
				}
				if (context.Instance is TimeLineField)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00047678 File Offset: 0x00045878
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				TimeLine timeLine = null;
				if (e.Context.Instance is TimeLine)
				{
					timeLine = (TimeLine)e.Context.Instance;
				}
				else if (e.Context.Instance is TimeLineField)
				{
					timeLine = ((TimeLineField)e.Context.Instance).TimeLine;
				}
				else if (e.Context.Instance is TimeLineFormatCondition)
				{
					timeLine = ((TimeLineFormatCondition)e.Context.Instance).TimeLine;
				}
				e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
				int num = (int)e.Value;
				if (timeLine != null)
				{
					ImageList imageList = timeLine.al();
					if (imageList != null && num >= 0 && num < imageList.Images.Count)
					{
						e.Graphics.DrawImage(imageList.Images[num], e.Bounds, 0, 0, imageList.ImageSize.Width, imageList.ImageSize.Height, GraphicsUnit.Pixel);
					}
				}
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00047798 File Offset: 0x00045998
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSAP.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3 == -1)
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				A_1.DrawImage(A_5.Images[A_3], rectangle, 0, 0, A_5.ImageSize.Width, A_5.ImageSize.Height, GraphicsUnit.Pixel);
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

		// Token: 0x06000BEB RID: 3051 RVA: 0x000478E8 File Offset: 0x00045AE8
		private void a(object A_1, DrawItemEventArgs A_2)
		{
			A_2.DrawBackground();
			if (A_2.Index != -1)
			{
				TimeLineValueListItem timeLineValueListItem = (TimeLineValueListItem)((ListBox)A_1).Items[A_2.Index];
				int a_ = (int)timeLineValueListItem.Value;
				this.a(A_2.Graphics, A_2.Bounds, a_, A_2.ForeColor, this.a);
			}
		}

		// Token: 0x0400058C RID: 1420
		private IWindowsFormsEditorService a;

		// Token: 0x0400058D RID: 1421
		private ImageList a;
	}
}
