using System;

namespace CrystalDecisions.Web
{
	// Token: 0x02000017 RID: 23
	public class ErrorEventArgs : ViewerEventArgs
	{
		// Token: 0x060000A4 RID: 164 RVA: 0x0000447A File Offset: 0x0000347A
		public ErrorEventArgs()
		{
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000449C File Offset: 0x0000349C
		internal ErrorEventArgs(Exception m_exception, EnumAspNetLifeCycleStage m_AspNetLifeCycleStage)
		{
			this.m_AspNetLifeCycleStage = m_AspNetLifeCycleStage;
			this.m_exception = m_exception;
			if (m_exception != null)
			{
				this.m_errorMessage = m_exception.Message;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000044EC File Offset: 0x000034EC
		public EnumAspNetLifeCycleStage AspNetLifeCycleStage
		{
			get
			{
				return this.m_AspNetLifeCycleStage;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00004504 File Offset: 0x00003504
		public Exception AspNetLifeCycleException
		{
			get
			{
				return this.m_exception;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x0000451C File Offset: 0x0000351C
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00004534 File Offset: 0x00003534
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x040000AD RID: 173
		private EnumAspNetLifeCycleStage m_AspNetLifeCycleStage = EnumAspNetLifeCycleStage.UnknownStage;

		// Token: 0x040000AE RID: 174
		private Exception m_exception = null;

		// Token: 0x040000AF RID: 175
		private string m_errorMessage = null;
	}
}
