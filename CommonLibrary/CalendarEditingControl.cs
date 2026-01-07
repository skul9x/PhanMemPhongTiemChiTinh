using System;
using System.Windows.Forms;

namespace CommonLibrary
{
	// Token: 0x02000010 RID: 16
	public class CalendarEditingControl : DateTimePicker, IDataGridViewEditingControl
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x0000BA68 File Offset: 0x00009C68
		public CalendarEditingControl()
		{
			base.Format = DateTimePickerFormat.Custom;
			base.CustomFormat = "HH:mm";
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x0000BA90 File Offset: 0x00009C90
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000BAB0 File Offset: 0x00009CB0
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

		// Token: 0x060000D8 RID: 216 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		public object GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
		{
			return base.Value.ToString();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000BB0A File Offset: 0x00009D0A
		public void ApplyCellStyleToEditingControl(DataGridViewCellStyle dataGridViewCellStyle)
		{
			this.Font = dataGridViewCellStyle.Font;
			base.CalendarForeColor = dataGridViewCellStyle.ForeColor;
			base.CalendarMonthBackground = dataGridViewCellStyle.BackColor;
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000DA RID: 218 RVA: 0x0000BB34 File Offset: 0x00009D34
		// (set) Token: 0x060000DB RID: 219 RVA: 0x0000BB4C File Offset: 0x00009D4C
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

		// Token: 0x060000DC RID: 220 RVA: 0x0000BB58 File Offset: 0x00009D58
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

		// Token: 0x060000DD RID: 221 RVA: 0x0000BBA5 File Offset: 0x00009DA5
		public void PrepareEditingControlForEdit(bool selectAll)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000DE RID: 222 RVA: 0x0000BBA8 File Offset: 0x00009DA8
		public bool RepositionEditingControlOnValueChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000BBBC File Offset: 0x00009DBC
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000BBD4 File Offset: 0x00009DD4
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000BBF8 File Offset: 0x00009DF8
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000BC04 File Offset: 0x00009E04
		public Cursor EditingControlCursor
		{
			get
			{
				return base.Cursor;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000BC1C File Offset: 0x00009E1C
		Cursor IDataGridViewEditingControl.EditingPanelCursor
		{
			get
			{
				return this.EditingControlCursor;
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000BC34 File Offset: 0x00009E34
		protected override void OnValueChanged(EventArgs eventargs)
		{
			this.valueIsChanged = true;
			this.EditingControlDataGridView.NotifyCurrentCellDirty(true);
			base.OnValueChanged(eventargs);
		}

		// Token: 0x0400008F RID: 143
		private DataGridView dataGridViewControl;

		// Token: 0x04000090 RID: 144
		private bool valueIsChanged = false;

		// Token: 0x04000091 RID: 145
		private int rowIndexNum;
	}
}
