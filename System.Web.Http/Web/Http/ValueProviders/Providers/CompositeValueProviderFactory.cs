using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.Http.ValueProviders.Providers
{
	/// <summary>Represents a factory for creating a list of value-provider objects.</summary>
	// Token: 0x02000112 RID: 274
	public class CompositeValueProviderFactory : ValueProviderFactory
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.CompositeValueProviderFactory" /> class.</summary>
		/// <param name="factories">The collection of value-provider factories.</param>
		// Token: 0x060006B9 RID: 1721 RVA: 0x00018B10 File Offset: 0x00016D10
		public CompositeValueProviderFactory(IEnumerable<ValueProviderFactory> factories)
		{
			this._factories = factories.ToArray<ValueProviderFactory>();
		}

		/// <summary>Retrieves a list of value-provider objects for the specified controller context.</summary>
		/// <returns>The list of value-provider objects for the specified controller context.</returns>
		/// <param name="actionContext">An object that encapsulates information about the current HTTP request.</param>
		// Token: 0x060006BA RID: 1722 RVA: 0x00018B24 File Offset: 0x00016D24
		public override IValueProvider GetValueProvider(HttpActionContext actionContext)
		{
			return CompositeValueProviderFactory.GetValueProvider(actionContext, this._factories);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00018B34 File Offset: 0x00016D34
		internal static IValueProvider GetValueProvider(HttpActionContext actionContext, ValueProviderFactory[] factories)
		{
			if (factories.Length == 1)
			{
				IValueProvider valueProvider = factories[0].GetValueProvider(actionContext);
				if (valueProvider != null)
				{
					return valueProvider;
				}
			}
			List<IValueProvider> list = new List<IValueProvider>();
			foreach (ValueProviderFactory valueProviderFactory in factories)
			{
				IValueProvider valueProvider2 = valueProviderFactory.GetValueProvider(actionContext);
				if (valueProvider2 != null)
				{
					list.Add(valueProvider2);
				}
			}
			if (list.Count == 1)
			{
				return list[0];
			}
			return new CompositeValueProvider(list);
		}

		// Token: 0x04000203 RID: 515
		private ValueProviderFactory[] _factories;
	}
}
