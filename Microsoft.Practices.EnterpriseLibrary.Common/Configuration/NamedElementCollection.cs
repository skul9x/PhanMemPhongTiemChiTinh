using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000075 RID: 117
	public class NamedElementCollection<T> : ConfigurationElementCollection, IEnumerable<T>, IEnumerable where T : NamedConfigurationElement, new()
	{
		// Token: 0x06000304 RID: 772 RVA: 0x00008C78 File Offset: 0x00007C78
		public void ForEach(Action<T> action)
		{
			for (int i = 0; i < base.Count; i++)
			{
				action(this.Get(i));
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00008CA3 File Offset: 0x00007CA3
		public T Get(int index)
		{
			return (T)((object)base.BaseGet(index));
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00008CB1 File Offset: 0x00007CB1
		public void Add(T element)
		{
			base.BaseAdd(element, true);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00008CC0 File Offset: 0x00007CC0
		public T Get(string name)
		{
			return base.BaseGet(name) as T;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00008CD3 File Offset: 0x00007CD3
		public bool Contains(string name)
		{
			return base.BaseGet(name) != null;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00008CE2 File Offset: 0x00007CE2
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00008CEB File Offset: 0x00007CEB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00008CF3 File Offset: 0x00007CF3
		public new IEnumerator<T> GetEnumerator()
		{
			return new GenericEnumeratorWrapper<T>(base.GetEnumerator());
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00008D00 File Offset: 0x00007D00
		protected override ConfigurationElement CreateNewElement()
		{
			return Activator.CreateInstance<T>();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00008D0C File Offset: 0x00007D0C
		protected override object GetElementKey(ConfigurationElement element)
		{
			T t = (T)((object)element);
			return t.Name;
		}
	}
}
