using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012A RID: 298
	[Serializable]
	public class QheDoituongGoidichvuCollection : ActiveList<QheDoituongGoidichvu, QheDoituongGoidichvuCollection>
	{
		// Token: 0x060025F9 RID: 9721 RVA: 0x0008E2AC File Offset: 0x0008C4AC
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
