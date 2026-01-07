using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007E RID: 126
	[Serializable]
	public class HoadonMauCollection : ActiveList<HoadonMau, HoadonMauCollection>
	{
		// Token: 0x06000C24 RID: 3108 RVA: 0x000287E0 File Offset: 0x000269E0
		public HoadonMauCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				HoadonMau hoadonMau = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = hoadonMau.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(hoadonMau, null);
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
						base.Remove(hoadonMau);
						break;
					}
				}
			}
			return this;
		}
	}
}
