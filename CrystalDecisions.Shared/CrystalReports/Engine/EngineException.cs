using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000161 RID: 353
	[CLSCompliant(true)]
	public class EngineException : ApplicationException
	{
		// Token: 0x0600060F RID: 1551 RVA: 0x000181EC File Offset: 0x000171EC
		protected EngineException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000181FA File Offset: 0x000171FA
		protected EngineException(string message, EngineExceptionErrorID id, Exception innerException) : base(message, innerException)
		{
			base.HResult = -2147221504 + (int)((short)id);
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00018218 File Offset: 0x00017218
		public EngineExceptionErrorID ErrorID
		{
			get
			{
				return (EngineExceptionErrorID)((long)base.HResult - (long)((ulong)-2147221504));
			}
		}
	}
}
