using System;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Marks class as a layout renderer and assigns a format string to it.
	/// </summary>
	// Token: 0x020000A5 RID: 165
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class LayoutRendererAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.LayoutRendererAttribute" /> class.
		/// </summary>
		/// <param name="name">Name of the layout renderer.</param>
		// Token: 0x060003D2 RID: 978 RVA: 0x0000B6FC File Offset: 0x000098FC
		public LayoutRendererAttribute(string name) : base(name)
		{
		}
	}
}
