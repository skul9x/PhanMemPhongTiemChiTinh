using System;
using System.Windows.Forms;

namespace CommonLibrary
{
	// Token: 0x0200000E RID: 14
	public class CalendarColumn : DataGridViewColumn
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000B94C File Offset: 0x00009B4C
		public CalendarColumn() : base(new CalendarCell())
		{
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000CE RID: 206 RVA: 0x0000B95C File Offset: 0x00009B5C
		// (set) Token: 0x060000CF RID: 207 RVA: 0x0000B974 File Offset: 0x00009B74
		public override DataGridViewCell CellTemplate
		{
			get
			{
				return base.CellTemplate;
			}
			set
			{
				if (value != null && !value.GetType().IsAssignableFrom(typeof(CalendarCell)))
				{
					throw new InvalidCastException("Must be a CalendarCell");
				}
				base.CellTemplate = value;
			}
		}
	}
}
