using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x02000685 RID: 1669
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class SessionAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x1700173D RID: 5949
		// (get) Token: 0x060050EC RID: 20716 RVA: 0x00116DAB File Offset: 0x00114FAB
		// (set) Token: 0x060050ED RID: 20717 RVA: 0x00116DB3 File Offset: 0x00114FB3
		public string Name { get; private set; }

		// Token: 0x060050EE RID: 20718 RVA: 0x00116DBC File Offset: 0x00114FBC
		public SessionAttribute() : this(null)
		{
		}

		// Token: 0x060050EF RID: 20719 RVA: 0x00116DC5 File Offset: 0x00114FC5
		public SessionAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x060050F0 RID: 20720 RVA: 0x00116DD4 File Offset: 0x00114FD4
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			HttpSessionStateBase session = modelBindingExecutionContext.HttpContext.Session;
			if (session == null)
			{
				return null;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			foreach (object obj in session)
			{
				string text = (string)obj;
				if (text != null)
				{
					dictionary[text] = session[text];
				}
			}
			return new DictionaryValueProvider<object>(dictionary, CultureInfo.InvariantCulture);
		}

		// Token: 0x060050F1 RID: 20721 RVA: 0x00116E6C File Offset: 0x0011506C
		public override string GetModelName()
		{
			return this.Name;
		}
	}
}
