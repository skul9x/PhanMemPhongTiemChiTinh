using System;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000045 RID: 69
	public class CalendarEditingControl : DateTimePicker, IDataGridViewEditingControl
	{
		// Token: 0x0600022D RID: 557 RVA: 0x00013E6C File Offset: 0x0001206C
		public CalendarEditingControl()
		{
			base.Format = DateTimePickerFormat.Custom;
			base.CustomFormat = "dd/MM/yyyy";
			base.ShowUpDown = true;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00013E9C File Offset: 0x0001209C
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00013EBC File Offset: 0x000120BC
		public object EditingControlFormattedValue
		{
			get
			{
				return base.Value.ToShortDateString();
			}
			set
			{
				if (value is string)
				{
					base.Value = DateTime.Parse((string)value);
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00013EF0 File Offset: 0x000120F0
		public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
		{
			return base.Value.ToString();
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00013F16 File Offset: 0x00012116
		public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
		{
			this.Font = dataGridViewCellStyle.Font;
			base.CalendarForeColor = dataGridViewCellStyle.ForeColor;
			base.CalendarMonthBackground = dataGridViewCellStyle.BackColor;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00013F40 File Offset: 0x00012140
		// (set) Token: 0x06000233 RID: 563 RVA: 0x00013F58 File Offset: 0x00012158
		public int EditingControlRowIndex
		{
			get
			{
				return this.rowIndexNum;
			}
			set
			{
				this.rowIndexNum = value;
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00013F64 File Offset: 0x00012164
		public bool EditingControlWantsInputKey(Keys key, bool dataGridViewWantsInputKey)
		{
			bool result;
			switch (key & Keys.KeyCode)
			{
			case Keys.Prior:
			case Keys.Next:
			case Keys.End:
			case Keys.Home:
			case Keys.Left:
			case Keys.Up:
			case Keys.Right:
			case Keys.Down:
				result = true;
				break;
			default:
				result = !dataGridViewWantsInputKey;
				break;
			}
			return result;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00013FB1 File Offset: 0x000121B1
		public void PrepareEditingControlForEdit(bool selectAll)
		{
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00013FB4 File Offset: 0x000121B4
		public bool RepositionEditingControlOnValueChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000237 RID: 567 RVA: 0x00013FC8 File Offset: 0x000121C8
		// (set) Token: 0x06000238 RID: 568 RVA: 0x00013FE0 File Offset: 0x000121E0
		public DataGridView EditingControlDataGridView
		{
			get
			{
				return this.dataGridViewControl;
			}
			set
			{
				this.dataGridViewControl = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000239 RID: 569 RVA: 0x00013FEC File Offset: 0x000121EC
		// (set) Token: 0x0600023A RID: 570 RVA: 0x00014004 File Offset: 0x00012204
		public bool EditingControlValueChanged
		{
			get
			{
				return this.valueIsChanged;
			}
			set
			{
				this.valueIsChanged = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00014010 File Offset: 0x00012210
		public Cursor EditingControlCursor
		{
			get
			{
				return base.Cursor;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00014028 File Offset: 0x00012228
		Cursor IDataGridViewEditingControl.EditingPanelCursor
		{
			get
			{
				return this.EditingControlCursor;
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00014040 File Offset: 0x00012240
		protected override void OnValueChanged(EventArgs eventargs)
		{
			this.valueIsChanged = true;
			this.EditingControlDataGridView.NotifyCurrentCellDirty(true);
			base.OnValueChanged(eventargs);
		}

		// Token: 0x040000CB RID: 203
		private DataGridView dataGridViewControl;

		// Token: 0x040000CC RID: 204
		private bool valueIsChanged = false;

		// Token: 0x040000CD RID: 205
		private int rowIndexNum;
	}
}
