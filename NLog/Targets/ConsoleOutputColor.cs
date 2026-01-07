using System;

namespace NLog.Targets
{
	/// <summary>
	/// Colored console output color.
	/// </summary>
	/// <remarks>
	/// Note that this enumeration is defined to be binary compatible with 
	/// .NET 2.0 System.ConsoleColor + some additions
	/// </remarks>
	// Token: 0x02000101 RID: 257
	public enum ConsoleOutputColor
	{
		/// <summary>
		/// Black Color (#000000).
		/// </summary>
		// Token: 0x04000247 RID: 583
		Black,
		/// <summary>
		/// Dark blue Color (#000080).
		/// </summary>
		// Token: 0x04000248 RID: 584
		DarkBlue,
		/// <summary>
		/// Dark green Color (#008000).
		/// </summary>
		// Token: 0x04000249 RID: 585
		DarkGreen,
		/// <summary>
		/// Dark Cyan Color (#008080).
		/// </summary>
		// Token: 0x0400024A RID: 586
		DarkCyan,
		/// <summary>
		/// Dark Red Color (#800000).
		/// </summary>
		// Token: 0x0400024B RID: 587
		DarkRed,
		/// <summary>
		/// Dark Magenta Color (#800080).
		/// </summary>
		// Token: 0x0400024C RID: 588
		DarkMagenta,
		/// <summary>
		/// Dark Yellow Color (#808000).
		/// </summary>
		// Token: 0x0400024D RID: 589
		DarkYellow,
		/// <summary>
		/// Gray Color (#C0C0C0).
		/// </summary>
		// Token: 0x0400024E RID: 590
		Gray,
		/// <summary>
		/// Dark Gray Color (#808080).
		/// </summary>
		// Token: 0x0400024F RID: 591
		DarkGray,
		/// <summary>
		/// Blue Color (#0000FF).
		/// </summary>
		// Token: 0x04000250 RID: 592
		Blue,
		/// <summary>
		/// Green Color (#00FF00).
		/// </summary>
		// Token: 0x04000251 RID: 593
		Green,
		/// <summary>
		/// Cyan Color (#00FFFF).
		/// </summary>
		// Token: 0x04000252 RID: 594
		Cyan,
		/// <summary>
		/// Red Color (#FF0000).
		/// </summary>
		// Token: 0x04000253 RID: 595
		Red,
		/// <summary>
		/// Magenta Color (#FF00FF).
		/// </summary>
		// Token: 0x04000254 RID: 596
		Magenta,
		/// <summary>
		/// Yellow Color (#FFFF00).
		/// </summary>
		// Token: 0x04000255 RID: 597
		Yellow,
		/// <summary>
		/// White Color (#FFFFFF).
		/// </summary>
		// Token: 0x04000256 RID: 598
		White,
		/// <summary>
		/// Don't change the color.
		/// </summary>
		// Token: 0x04000257 RID: 599
		NoChange
	}
}
