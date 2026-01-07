using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000142 RID: 322
	[Serializable]
	public class QheNhomnhanvienQuyensudungCollection : ActiveList<QheNhomnhanvienQuyensudung, QheNhomnhanvienQuyensudungCollection>
	{
		// Token: 0x060027FB RID: 10235 RVA: 0x00093C6C File Offset: 0x00091E6C
		public QheNhomnhanvienQuyensudungCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheNhomnhanvienQuyensudung qheNhomnhanvienQuyensudung = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheNhomnhanvienQuyensudung.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheNhomnhanvienQuyensudung, null);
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
						base.Remove(qheNhomnhanvienQuyensudung);
						break;
					}
				}
			}
			return this;
		}
	}
}
