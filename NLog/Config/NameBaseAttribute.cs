using System;

namespace NLog.Config
{
	/// <summary>
	/// Attaches a simple name to an item (such as <see cref="T:NLog.Targets.Target" />, 
	/// <see cref="T:NLog.LayoutRenderers.LayoutRenderer" />, <see cref="T:NLog.Layouts.Layout" />, etc.).
	/// </summary>
	// Token: 0x02000015 RID: 21
	public abstract class NameBaseAttribute : Attribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Config.NameBaseAttribute" /> class.
		/// </summary>
		/// <param name="name">The name of the item.</param>
		// Token: 0x060000A0 RID: 160 RVA: 0x00003171 File Offset: 0x00001371
		protected NameBaseAttribute(string name)
		{
			this.Name = name;
		}

		/// <summary>
		/// Gets the name of the item.
		/// </summary>
		/// <value>The name of the item.</value>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00003180 File Offset: 0x00001380
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00003188 File Offset: 0x00001388
		public string Name { get; private set; }
	}
}
