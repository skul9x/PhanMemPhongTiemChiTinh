using System;
using System.Collections;

namespace CrystalDecisions.Web
{
	// Token: 0x02000054 RID: 84
	public class Parameter : ICloneable
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0001EDFC File Offset: 0x0001DDFC
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x0001EE14 File Offset: 0x0001DE14
		public virtual bool ConvertEmptyStringToNull
		{
			get
			{
				return this.m_ConvertEmptyStringToNull;
			}
			set
			{
				this.m_ConvertEmptyStringToNull = value;
				this.OnParameterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0001EE2C File Offset: 0x0001DE2C
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0001EE44 File Offset: 0x0001DE44
		public virtual string DefaultValue
		{
			get
			{
				return this.m_DefaultValue;
			}
			set
			{
				this.m_DefaultValue = ((value == null) ? string.Empty : value);
				this.OnParameterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001EE64 File Offset: 0x0001DE64
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001EE97 File Offset: 0x0001DE97
		internal ArrayList CurrentValues
		{
			get
			{
				if (this.m_CurrentValues == null)
				{
					this.m_CurrentValues = new ArrayList();
				}
				return this.m_CurrentValues;
			}
			set
			{
				this.m_CurrentValues = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001EEA4 File Offset: 0x0001DEA4
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0001EEBC File Offset: 0x0001DEBC
		public virtual string Name
		{
			get
			{
				return this.m_Name;
			}
			set
			{
				this.m_Name = ((value == null) ? string.Empty : value);
				this.OnParameterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001EEDC File Offset: 0x0001DEDC
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x0001EEF4 File Offset: 0x0001DEF4
		public virtual string ReportName
		{
			get
			{
				return this.m_ReportName;
			}
			set
			{
				this.m_ReportName = ((value == null) ? string.Empty : value);
				this.OnParameterChanged(EventArgs.Empty);
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001EF14 File Offset: 0x0001DF14
		public virtual object Clone()
		{
			Parameter parameter = (Parameter)base.MemberwiseClone();
			parameter.ParameterChanged = null;
			return parameter;
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x0600056B RID: 1387 RVA: 0x0001EF3A File Offset: 0x0001DF3A
		// (remove) Token: 0x0600056C RID: 1388 RVA: 0x0001EF53 File Offset: 0x0001DF53
		public virtual event EventHandler ParameterChanged;

		// Token: 0x0600056D RID: 1389 RVA: 0x0001EF6C File Offset: 0x0001DF6C
		protected virtual void OnParameterChanged(EventArgs e)
		{
			if (this.ParameterChanged != null)
			{
				this.ParameterChanged(this, e);
			}
		}

		// Token: 0x040002C1 RID: 705
		private bool m_ConvertEmptyStringToNull = false;

		// Token: 0x040002C2 RID: 706
		private string m_DefaultValue = string.Empty;

		// Token: 0x040002C3 RID: 707
		private ArrayList m_CurrentValues;

		// Token: 0x040002C4 RID: 708
		private string m_Name = string.Empty;

		// Token: 0x040002C5 RID: 709
		private string m_ReportName = string.Empty;
	}
}
