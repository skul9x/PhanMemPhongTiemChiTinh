using System;
using System.Windows.Forms;

namespace CommonLibrary
{
	// Token: 0x0200000F RID: 15
	public class CalendarCell : DataGridViewTextBoxCell
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x0000B9B5 File Offset: 0x00009BB5
		public CalendarCell()
		{
			base.Style.Format = "HH:mm";
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000B9D4 File Offset: 0x00009BD4
		public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
		{
			base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
			object value = base.Value;
			CalendarEditingControl calendarEditingControl = (CalendarEditingControl)base.DataGridView.EditingControl;
			calendarEditingControl.Value = (DateTime)value;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x0000BA14 File Offset: 0x00009C14
		public override Type EditType
		{
			get
			{
				return typeof(CalendarEditingControl);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000BA30 File Offset: 0x00009C30
		public override Type ValueType
		{
			get
			{
				return typeof(DateTime);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x0000BA4C File Offset: 0x00009C4C
		public override object DefaultNewRowValue
		{
			get
			{
				return DateTime.Now;
			}
		}
	}
}
