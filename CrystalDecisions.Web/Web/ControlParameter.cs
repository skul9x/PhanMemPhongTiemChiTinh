using System;

namespace CrystalDecisions.Web
{
	// Token: 0x02000055 RID: 85
	public class ControlParameter : Parameter
	{
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0001EFB8 File Offset: 0x0001DFB8
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0001EFD0 File Offset: 0x0001DFD0
		public virtual string ControlID
		{
			get
			{
				return this.m_ControlID;
			}
			set
			{
				this.m_ControlID = ((value == null) ? string.Empty : value);
				this.OnParameterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001EFF0 File Offset: 0x0001DFF0
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0001F008 File Offset: 0x0001E008
		public virtual string PropertyName
		{
			get
			{
				return this.m_PropertyName;
			}
			set
			{
				this.m_PropertyName = ((value == null) ? string.Empty : value);
				this.OnParameterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x040002C7 RID: 711
		private string m_ControlID = string.Empty;

		// Token: 0x040002C8 RID: 712
		private string m_PropertyName = string.Empty;
	}
}
