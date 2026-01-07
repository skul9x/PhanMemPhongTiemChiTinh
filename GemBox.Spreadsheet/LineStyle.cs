using System;
using System.ComponentModel;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200013A RID: 314
	public enum LineStyle
	{
		// Token: 0x040006E4 RID: 1764
		None,
		// Token: 0x040006E5 RID: 1765
		Thin,
		// Token: 0x040006E6 RID: 1766
		Medium,
		// Token: 0x040006E7 RID: 1767
		Dashed,
		// Token: 0x040006E8 RID: 1768
		Dotted,
		// Token: 0x040006E9 RID: 1769
		Thick,
		// Token: 0x040006EA RID: 1770
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use Double instead.")]
		DoubleLine,
		// Token: 0x040006EB RID: 1771
		Double = 6,
		// Token: 0x040006EC RID: 1772
		Hair,
		// Token: 0x040006ED RID: 1773
		MediumDashed,
		// Token: 0x040006EE RID: 1774
		DashDot,
		// Token: 0x040006EF RID: 1775
		MediumDashDot,
		// Token: 0x040006F0 RID: 1776
		DashDotDot,
		// Token: 0x040006F1 RID: 1777
		MediumDashDotDot,
		// Token: 0x040006F2 RID: 1778
		[Obsolete("Use SlantDashDot instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		SlantedDashDot,
		// Token: 0x040006F3 RID: 1779
		SlantDashDot = 13
	}
}
