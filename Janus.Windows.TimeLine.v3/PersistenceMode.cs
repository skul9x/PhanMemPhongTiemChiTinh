using System;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000040 RID: 64
	[Flags]
	internal enum PersistenceMode
	{
		// Token: 0x0400032C RID: 812
		Fields = 1,
		// Token: 0x0400032D RID: 813
		StoredFilters = 2,
		// Token: 0x0400032E RID: 814
		FilterCondition = 4,
		// Token: 0x0400032F RID: 815
		GroupHeaderTotals = 8,
		// Token: 0x04000330 RID: 816
		Items = 16,
		// Token: 0x04000331 RID: 817
		InternalImageList = 32,
		// Token: 0x04000332 RID: 818
		AppearanceProperties = 64,
		// Token: 0x04000333 RID: 819
		DropDownCalendar = 128,
		// Token: 0x04000334 RID: 820
		OtherProperties = 256,
		// Token: 0x04000335 RID: 821
		FormatConditions = 512,
		// Token: 0x04000336 RID: 822
		Groups = 1024,
		// Token: 0x04000337 RID: 823
		WorkingHourSchema = 2048,
		// Token: 0x04000338 RID: 824
		All = 4095
	}
}
