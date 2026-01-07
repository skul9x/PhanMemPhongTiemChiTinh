using System;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// Marks class as a logging target and assigns a name to it.
	/// </summary>
	// Token: 0x02000122 RID: 290
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class TargetAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.TargetAttribute" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000994 RID: 2452 RVA: 0x0001A167 File Offset: 0x00018367
		public TargetAttribute(string name) : base(name)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether to the target is a wrapper target (used to generate the target summary documentation page).
		/// </summary>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0001A170 File Offset: 0x00018370
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x0001A178 File Offset: 0x00018378
		public bool IsWrapper { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to the target is a compound target (used to generate the target summary documentation page).
		/// </summary>
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0001A181 File Offset: 0x00018381
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0001A189 File Offset: 0x00018389
		public bool IsCompound { get; set; }
	}
}
