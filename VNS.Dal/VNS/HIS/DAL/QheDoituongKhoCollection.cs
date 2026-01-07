using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012E RID: 302
	[Serializable]
	public class QheDoituongKhoCollection : ActiveList<QheDoituongKho, QheDoituongKhoCollection>
	{
		// Token: 0x06002668 RID: 9832 RVA: 0x0008FA1C File Offset: 0x0008DC1C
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
