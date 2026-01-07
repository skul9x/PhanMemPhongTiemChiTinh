using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B6 RID: 438
	[Serializable]
	public class QheDoituongKhoCollection : ActiveList<QheDoituongKho, QheDoituongKhoCollection>
	{
		// Token: 0x060039F9 RID: 14841 RVA: 0x000DA9E0 File Offset: 0x000D8BE0
		public QheDoituongKhoCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheDoituongKho qheDoituongKho = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheDoituongKho.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheDoituongKho, null);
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
						base.Remove(qheDoituongKho);
						break;
					}
				}
			}
			return this;
		}
	}
}
