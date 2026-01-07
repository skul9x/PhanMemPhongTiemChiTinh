using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000153 RID: 339
	[Serializable]
	public class SysDelegateUserCollection : ActiveList<SysDelegateUser, SysDelegateUserCollection>
	{
		// Token: 0x06002AD7 RID: 10967 RVA: 0x000B0584 File Offset: 0x000AE784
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
