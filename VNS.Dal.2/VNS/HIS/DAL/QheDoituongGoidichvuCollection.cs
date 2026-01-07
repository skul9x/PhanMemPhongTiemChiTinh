using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B2 RID: 434
	[Serializable]
	public class QheDoituongGoidichvuCollection : ActiveList<QheDoituongGoidichvu, QheDoituongGoidichvuCollection>
	{
		// Token: 0x0600398A RID: 14730 RVA: 0x000D9270 File Offset: 0x000D7470
		public QheDoituongGoidichvuCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheDoituongGoidichvu qheDoituongGoidichvu = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheDoituongGoidichvu.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheDoituongGoidichvu, null);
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
						base.Remove(qheDoituongGoidichvu);
						break;
					}
				}
			}
			return this;
		}
	}
}
