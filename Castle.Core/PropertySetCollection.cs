using System;
using System.Collections;
using System.Reflection;

namespace Castle.Core
{
	// Token: 0x0200004F RID: 79
	[Serializable]
	public class PropertySetCollection : ReadOnlyCollectionBase
	{
		// Token: 0x060001FB RID: 507 RVA: 0x00004262 File Offset: 0x00003262
		public void Add(PropertySet property)
		{
			base.InnerList.Add(property);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00004271 File Offset: 0x00003271
		public void Clear()
		{
			base.InnerList.Clear();
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00004280 File Offset: 0x00003280
		public PropertySet FindByPropertyInfo(PropertyInfo info)
		{
			foreach (object obj in base.InnerList)
			{
				PropertySet propertySet = (PropertySet)obj;
				if (info == propertySet.Property)
				{
					return propertySet;
				}
			}
			return null;
		}
	}
}
