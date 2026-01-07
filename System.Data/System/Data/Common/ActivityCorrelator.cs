using System;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x02000333 RID: 819
	internal static class ActivityCorrelator
	{
		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x0600336F RID: 13167 RVA: 0x0013D4E8 File Offset: 0x0013C8E8
		internal static ActivityCorrelator.ActivityId Current
		{
			get
			{
				if (ActivityCorrelator.tlsActivity == null)
				{
					ActivityCorrelator.tlsActivity = new ActivityCorrelator.ActivityId();
				}
				return new ActivityCorrelator.ActivityId(ActivityCorrelator.tlsActivity);
			}
		}

		// Token: 0x06003370 RID: 13168 RVA: 0x0013D510 File Offset: 0x0013C910
		internal static ActivityCorrelator.ActivityId Next()
		{
			if (ActivityCorrelator.tlsActivity == null)
			{
				ActivityCorrelator.tlsActivity = new ActivityCorrelator.ActivityId();
			}
			ActivityCorrelator.tlsActivity.Increment();
			return new ActivityCorrelator.ActivityId(ActivityCorrelator.tlsActivity);
		}

		// Token: 0x04001E09 RID: 7689
		internal const Bid.ApiGroup CorrelationTracePoints = Bid.ApiGroup.Correlation;

		// Token: 0x04001E0A RID: 7690
		[ThreadStatic]
		private static ActivityCorrelator.ActivityId tlsActivity;

		// Token: 0x0200045F RID: 1119
		internal class ActivityId
		{
			// Token: 0x1700087C RID: 2172
			// (get) Token: 0x060036E4 RID: 14052 RVA: 0x001498E8 File Offset: 0x00148CE8
			// (set) Token: 0x060036E5 RID: 14053 RVA: 0x001498FC File Offset: 0x00148CFC
			internal Guid Id { get; private set; }

			// Token: 0x1700087D RID: 2173
			// (get) Token: 0x060036E6 RID: 14054 RVA: 0x00149910 File Offset: 0x00148D10
			// (set) Token: 0x060036E7 RID: 14055 RVA: 0x00149924 File Offset: 0x00148D24
			internal uint Sequence { get; private set; }

			// Token: 0x060036E8 RID: 14056 RVA: 0x00149938 File Offset: 0x00148D38
			internal ActivityId()
			{
				this.Id = Guid.NewGuid();
				this.Sequence = 0U;
			}

			// Token: 0x060036E9 RID: 14057 RVA: 0x00149960 File Offset: 0x00148D60
			internal ActivityId(ActivityCorrelator.ActivityId activity)
			{
				this.Id = activity.Id;
				this.Sequence = activity.Sequence;
			}

			// Token: 0x060036EA RID: 14058 RVA: 0x0014998C File Offset: 0x00148D8C
			internal void Increment()
			{
				uint sequence = this.Sequence + 1U;
				this.Sequence = sequence;
			}

			// Token: 0x060036EB RID: 14059 RVA: 0x001499AC File Offset: 0x00148DAC
			public override string ToString()
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
				{
					this.Id,
					this.Sequence
				});
			}
		}
	}
}
