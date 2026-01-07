using System;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000163 RID: 355
	[CLSCompliant(true)]
	public class OutOfLicenseException : EngineException
	{
		// Token: 0x06000614 RID: 1556 RVA: 0x00018255 File Offset: 0x00017255
		public OutOfLicenseException(string message, EngineExceptionErrorID id) : this(message, id, null)
		{
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00018263 File Offset: 0x00017263
		public OutOfLicenseException(string message, EngineExceptionErrorID id, Exception e) : base(message, id, e)
		{
		}
	}
}
