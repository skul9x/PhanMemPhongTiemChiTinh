using System;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000044 RID: 68
	public class CalendarCell : DataGridViewTextBoxCell
	{
		// Token: 0x06000228 RID: 552 RVA: 0x00013DBA File Offset: 0x00011FBA
		public CalendarCell()
		{
			base.Style.Format = "dd/MM/yyyy";
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00013DD8 File Offset: 0x00011FD8
		public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle)
		{
			base.InitializeEditingControl(rowIndex, initialFormattedValue, dataGridViewCellStyle);
			object value = base.Value;
			CalendarEditingControl calendarEditingControl = (CalendarEditingControl)base.DataGridView.EditingControl;
			calendarEditingControl.Value = (DateTime)value;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600022A RID: 554 RVA: 0x00013E18 File Offset: 0x00012018
		public override Type EditType
		{
			get
			{
				return typeof(CalendarEditingControl);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600022B RID: 555 RVA: 0x00013E34 File Offset: 0x00012034
		public override Type ValueType
		{
			get
			{
				return typeof(DateTime);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00013E50 File Offset: 0x00012050
		public override object DefaultNewRowValue
		{
			get
			{
				return DateTime.Now;
			}
		}
	}
}
