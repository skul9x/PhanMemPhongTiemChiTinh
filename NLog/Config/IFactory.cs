using System;
using System.Reflection;

namespace NLog.Config
{
	/// <summary>
	/// Provides means to populate factories of named items (such as targets, layouts, layout renderers, etc.).
	/// </summary>
	// Token: 0x0200002B RID: 43
	internal interface IFactory
	{
		// Token: 0x06000116 RID: 278
		void Clear();

		// Token: 0x06000117 RID: 279
		void ScanAssembly(Assembly theAssembly, string prefix);

		// Token: 0x06000118 RID: 280
		void RegisterType(Type type, string itemNamePrefix);
	}
}
