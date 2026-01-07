using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000D9 RID: 217
	[Browsable(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class ImageIndexEditor : UITypeEditor
	{
		// Token: 0x06000EB4 RID: 3764 RVA: 0x0006B9A0 File Offset: 0x00069BA0
		private void a(Schedule A_1, int A_2, Image A_3, ListBox A_4)
		{
			A_4.DrawItem += this.a;
			A_4.DrawMode = DrawMode.OwnerDrawFixed;
			A_4.ItemHeight = (int)A_4.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_3;
			this.a = A_1.ar();
			A_4.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
			if (A_3 != null)
			{
				A_4.Items.Add(new ON(-2, global::a.a("ᒑᒭᓎᓏᓊᓞᓕᓝᒒ")));
			}
			A_4.Items.Add(new ON(-1, global::a.a("ᒑᓗᓘᓗᓎᒒ")));
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Images.Count; i++)
				{
					A_4.Items.Add(new ON(i, global::a.a("ᒲᓖᓊᓐᓎᓄ") + i + global::a.a("ᓆ")));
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

		// Token: 0x06000EB5 RID: 3765 RVA: 0x0006BAD8 File Offset: 0x00069CD8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				this.a = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (this.a != null)
				{
					Schedule a_;
					if (context.Instance is Schedule)
					{
						a_ = (Schedule)context.Instance;
					}
					else if (context.Instance is ScheduleAppointmentOwner)
					{
						a_ = ((ScheduleAppointmentOwner)context.Instance).Schedule;
					}
					else
					{
						if (!(context.Instance is ScheduleFormatCondition))
						{
							return value;
						}
						a_ = ((ScheduleFormatCondition)context.Instance).Schedule;
					}
					ListBox listBox = new ListBox();
					listBox.MouseUp += this.a;
					Image a_2 = null;
					if (context.PropertyDescriptor.Name == global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
					{
						a_2 = JNSW.a(JNSAQ.d());
					}
					else if (context.PropertyDescriptor.Name == global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
					{
						a_2 = JNSW.a(JNSAQ.f());
					}
					else if (context.PropertyDescriptor.Name == global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
					{
						a_2 = JNSW.a(JNSAQ.e());
					}
					this.a(a_, (int)value, a_2, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x0006BC42 File Offset: 0x00069E42
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x0006BC58 File Offset: 0x00069E58
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0006BC6D File Offset: 0x00069E6D
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			if (context != null)
			{
				if (context.Instance is Schedule)
				{
					return true;
				}
				if (context.Instance is ScheduleFormatCondition)
				{
					return true;
				}
				if (context.Instance is ScheduleAppointmentOwner)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x0006BCA0 File Offset: 0x00069EA0
		public override void PaintValue(PaintValueEventArgs e)
		{
			if (e.Context != null && e.Context.Instance != null)
			{
				Schedule schedule = null;
				if (e.Context.Instance is Schedule)
				{
					schedule = (Schedule)e.Context.Instance;
				}
				else if (e.Context.Instance is ScheduleAppointmentOwner)
				{
					schedule = ((ScheduleAppointmentOwner)e.Context.Instance).Schedule;
				}
				else if (e.Context.Instance is ScheduleFormatCondition)
				{
					schedule = ((ScheduleFormatCondition)e.Context.Instance).Schedule;
				}
				e.Graphics.FillRectangle(SystemBrushes.Window, e.Bounds);
				int num = (int)e.Value;
				if (schedule == null)
				{
					return;
				}
				ImageList imageList = schedule.ar();
				if (imageList != null && num >= 0 && num < imageList.Images.Count)
				{
					e.Graphics.DrawImage(imageList.Images[num], e.Bounds, 0, 0, imageList.ImageSize.Width, imageList.ImageSize.Height, GraphicsUnit.Pixel);
				}
				if (num == -2)
				{
					Image image = null;
					if (e.Context.PropertyDescriptor.Name == global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
					{
						image = JNSW.a(JNSAQ.d());
					}
					else if (e.Context.PropertyDescriptor.Name == global::a.a("ᒻᓎᓖᓒᓗᓍᓎᓛᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
					{
						image = JNSW.a(JNSAQ.f());
					}
					else if (e.Context.PropertyDescriptor.Name == global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒮᓡᓌᓎᓙᓝᓒᓘᓗᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"))
					{
						image = JNSW.a(JNSAQ.e());
					}
					if (image != null)
					{
						e.Graphics.DrawImage(image, e.Bounds, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel);
					}
				}
			}
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x0006BE78 File Offset: 0x0006A078
		private void a(Graphics A_1, Rectangle A_2, int A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSW.a(A_1, SystemPens.WindowFrame, rectangle);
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

		// Token: 0x06000EBB RID: 3771 RVA: 0x0006BFF0 File Offset: 0x0006A1F0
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

		// Token: 0x04000723 RID: 1827
		private IWindowsFormsEditorService a;

		// Token: 0x04000724 RID: 1828
		private ImageList a;

		// Token: 0x04000725 RID: 1829
		private Image a;
	}
}
