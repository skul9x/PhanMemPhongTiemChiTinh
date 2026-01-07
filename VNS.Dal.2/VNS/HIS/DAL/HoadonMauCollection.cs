using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000096 RID: 150
	[Serializable]
	public class HoadonMauCollection : ActiveList<HoadonMau, HoadonMauCollection>
	{
		// Token: 0x06000EC4 RID: 3780 RVA: 0x00030D84 File Offset: 0x0002EF84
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
