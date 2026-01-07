using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Janus.Windows.Schedule.Design
{
	// Token: 0x020000DA RID: 218
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[Browsable(false)]
	public class ImageKeyEditor : UITypeEditor
	{
		// Token: 0x06000EBD RID: 3773 RVA: 0x0006C05C File Offset: 0x0006A25C
		private void a(Schedule A_1, string A_2, ListBox A_3)
		{
			A_3.DrawItem += this.a;
			A_3.DrawMode = DrawMode.OwnerDrawFixed;
			A_3.ItemHeight = (int)A_3.Font.GetHeight() + 4;
			int num = -1;
			this.a = A_1.ar();
			A_3.DisplayMember = global::a.a("ᒽᓎᓡᓝ");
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

		// Token: 0x06000EBE RID: 3774 RVA: 0x0006C158 File Offset: 0x0006A358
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
					this.a(a_, (string)value, listBox);
					this.a.DropDownControl(listBox);
					value = ((ON)listBox.SelectedItem).Object;
				}
			}
			return value;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x0006C246 File Offset: 0x0006A446
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x0006C25C File Offset: 0x0006A45C
		private void a(object A_1, MouseEventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.CloseDropDown();
			}
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0006C271 File Offset: 0x0006A471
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

		// Token: 0x06000EC2 RID: 3778 RVA: 0x0006C2A4 File Offset: 0x0006A4A4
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
				if (schedule != null)
				{
					string text = (string)e.Value;
					ImageList imageList = schedule.ar();
					if (imageList != null && text.Length > 0 && imageList.Images.ContainsKey(text))
					{
						e.Graphics.DrawImage(imageList.Images[text], e.Bounds, 0, 0, imageList.ImageSize.Width, imageList.ImageSize.Height, GraphicsUnit.Pixel);
					}
				}
			}
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x0006C3C8 File Offset: 0x0006A5C8
		private void a(Graphics A_1, Rectangle A_2, string A_3, Color A_4, ImageList A_5)
		{
			Rectangle rectangle = new Rectangle(A_2.Left + 1, A_2.Top + 1, 18, A_2.Height - 2);
			rectangle = JNSW.a(A_1, SystemPens.WindowFrame, rectangle);
			A_1.FillRectangle(SystemBrushes.Window, rectangle);
			string text = global::a.a("");
			if (A_3.Length == 0)
			{
				text = global::a.a("ᒑᓗᓘᓗᓎᒒ");
			}
			else
			{
				if (A_5 != null && A_5.Images.ContainsKey(A_3))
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

		// Token: 0x06000EC4 RID: 3780 RVA: 0x0006C514 File Offset: 0x0006A714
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

		// Token: 0x04000726 RID: 1830
		private IWindowsFormsEditorService a;

		// Token: 0x04000727 RID: 1831
		private ImageList a;
	}
}
