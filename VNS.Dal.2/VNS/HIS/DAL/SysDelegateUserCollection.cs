using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DB RID: 475
	[Serializable]
	public class SysDelegateUserCollection : ActiveList<SysDelegateUser, SysDelegateUserCollection>
	{
		// Token: 0x06003EEF RID: 16111 RVA: 0x0010812C File Offset: 0x0010632C
		public SysDelegateUserCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysDelegateUser sysDelegateUser = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysDelegateUser.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysDelegateUser, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(sysDelegateUser);
						break;
					}
				}
			}
			return this;
		}
	}
}
