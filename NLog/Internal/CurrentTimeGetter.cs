using System;

namespace NLog.Internal
{
	/// <summary>
	/// Optimized methods to get current time.
	/// </summary>
	// Token: 0x02000053 RID: 83
	internal class CurrentTimeGetter
	{
		/// <summary>
		/// Gets the current time in an optimized fashion.
		/// </summary>
		/// <value>Current time.</value>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00007AF0 File Offset: 0x00005CF0
		public static DateTime Now
		{
			get
			{
				int tickCount = Environment.TickCount;
				if (tickCount == CurrentTimeGetter.lastTicks)
				{
					return CurrentTimeGetter.lastDateTime;
				}
				DateTime now = DateTime.Now;
				CurrentTimeGetter.lastTicks = tickCount;
				CurrentTimeGetter.lastDateTime = now;
				return now;
			}
		}

		// Token: 0x0400009F RID: 159
		private static int lastTicks = -1;

		// Token: 0x040000A0 RID: 160
		private static DateTime lastDateTime = DateTime.MinValue;
	}
}
