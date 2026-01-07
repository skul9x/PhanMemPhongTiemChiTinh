using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace System.Web.Http.Dispatcher
{
	/// <summary> Provides an implementation of <see cref="T:System.Web.Http.Dispatcher.IAssembliesResolver" /> with no external dependencies. </summary>
	// Token: 0x02000021 RID: 33
	public class DefaultAssembliesResolver : IAssembliesResolver
	{
		/// <summary> Returns a list of assemblies available for the application. </summary>
		/// <returns>A &lt;see cref="T:System.Collections.ObjectModel.Collection`1" /&gt; of assemblies.</returns>
		// Token: 0x060000AD RID: 173 RVA: 0x00004A69 File Offset: 0x00002C69
		public virtual ICollection<Assembly> GetAssemblies()
		{
			return AppDomain.CurrentDomain.GetAssemblies().ToList<Assembly>();
		}
	}
}
