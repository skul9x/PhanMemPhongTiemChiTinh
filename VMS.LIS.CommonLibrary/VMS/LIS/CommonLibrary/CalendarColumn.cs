using System;
using System.Windows.Forms;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000043 RID: 67
	public class CalendarColumn : DataGridViewColumn
	{
		// Token: 0x06000225 RID: 549 RVA: 0x00013D50 File Offset: 0x00011F50
		public CalendarColumn() : base(new CalendarCell())
		{
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00013D60 File Offset: 0x00011F60
		// (set) Token: 0x06000227 RID: 551 RVA: 0x00013D78 File Offset: 0x00011F78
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
