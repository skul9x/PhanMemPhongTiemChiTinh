using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001EF RID: 495
	[Serializable]
	public class SysHoadonMauCollection : ActiveList<SysHoadonMau, SysHoadonMauCollection>
	{
		// Token: 0x06004076 RID: 16502 RVA: 0x0010BF4C File Offset: 0x0010A14C
		public SysHoadonMauCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysHoadonMau sysHoadonMau = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysHoadonMau.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysHoadonMau, null);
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
						base.Remove(sysHoadonMau);
						break;
					}
				}
			}
			return this;
		}
	}
}
