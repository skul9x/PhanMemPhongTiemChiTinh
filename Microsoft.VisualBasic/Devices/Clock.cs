using System;
using System.Security.Permissions;

namespace Microsoft.VisualBasic.Devices
{
	/// <summary>
	///               Provides properties for accessing the current local time and Universal Coordinated Time (equivalent to Greenwich Mean Time) from the system clock.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000023 RID: 35
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class Clock
	{
		/// <summary>
		///               Gets a Date object that contains the current local date and time on this computer.
		///           </summary>
		/// <returns>
		///               A Date object that contains the current local date and time.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00006E40 File Offset: 0x00005E40
		public DateTime LocalTime
		{
			get
			{
				return DateTime.Now;
			}
		}

		/// <summary>
		///               Gets a Date object that contains the current local date and time on the computer, expressed as a UTC (GMT) time.
		///           </summary>
		/// <returns>
		///               A Date object that contains the current date and time expressed as UTC (GMT) time.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00006E54 File Offset: 0x00005E54
		public DateTime GmtTime
		{
			get
			{
				return DateTime.UtcNow;
			}
		}

		/// <summary>
		///               Gets the millisecond count from the computer's system timer.
		///           </summary>
		/// <returns>
		///               An Integer containing the millisecond count from the computer's system timer.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00006E68 File Offset: 0x00005E68
		public int TickCount
		{
			get
			{
				return Environment.TickCount;
			}
		}
	}
}
