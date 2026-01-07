using System;
using NLog.Config;

namespace NLog.Layouts
{
	/// <summary>
	/// Marks class as a layout renderer and assigns a format string to it.
	/// </summary>
	// Token: 0x020000D9 RID: 217
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class LayoutAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Layouts.LayoutAttribute" /> class.
		/// </summary>
		/// <param name="name">Layout name.</param>
		// Token: 0x06000503 RID: 1283 RVA: 0x0000DBD8 File Offset: 0x0000BDD8
		public LayoutAttribute(string name) : base(name)
		{
		}
	}
}
