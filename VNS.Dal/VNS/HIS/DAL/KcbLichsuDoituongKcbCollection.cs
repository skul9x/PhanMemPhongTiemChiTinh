using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B2 RID: 178
	[Serializable]
	public class KcbLichsuDoituongKcbCollection : ActiveList<KcbLichsuDoituongKcb, KcbLichsuDoituongKcbCollection>
	{
		// Token: 0x06001727 RID: 5927 RVA: 0x00058754 File Offset: 0x00056954
		public KcbLichsuDoituongKcbCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbLichsuDoituongKcb kcbLichsuDoituongKcb = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbLichsuDoituongKcb.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbLichsuDoituongKcb, null);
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
						base.Remove(kcbLichsuDoituongKcb);
						break;
					}
				}
			}
			return this;
		}
	}
}
