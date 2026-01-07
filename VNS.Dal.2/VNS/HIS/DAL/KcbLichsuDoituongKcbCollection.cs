using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E6 RID: 230
	[Serializable]
	public class KcbLichsuDoituongKcbCollection : ActiveList<KcbLichsuDoituongKcb, KcbLichsuDoituongKcbCollection>
	{
		// Token: 0x06001F28 RID: 7976 RVA: 0x00077840 File Offset: 0x00075A40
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
