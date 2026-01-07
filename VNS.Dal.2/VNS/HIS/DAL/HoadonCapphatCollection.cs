using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008E RID: 142
	[Serializable]
	public class HoadonCapphatCollection : ActiveList<HoadonCapphat, HoadonCapphatCollection>
	{
		// Token: 0x06000DEF RID: 3567 RVA: 0x0002E1B0 File Offset: 0x0002C3B0
		public HoadonCapphatCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				HoadonCapphat hoadonCapphat = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = hoadonCapphat.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(hoadonCapphat, null);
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
						base.Remove(hoadonCapphat);
						break;
					}
				}
			}
			return this;
		}
	}
}
