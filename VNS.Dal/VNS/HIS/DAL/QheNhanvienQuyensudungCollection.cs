using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013E RID: 318
	[Serializable]
	public class QheNhanvienQuyensudungCollection : ActiveList<QheNhanvienQuyensudung, QheNhanvienQuyensudungCollection>
	{
		// Token: 0x060027B2 RID: 10162 RVA: 0x000931B4 File Offset: 0x000913B4
		public QheNhanvienQuyensudungCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheNhanvienQuyensudung qheNhanvienQuyensudung = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheNhanvienQuyensudung.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheNhanvienQuyensudung, null);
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
						base.Remove(qheNhanvienQuyensudung);
						break;
					}
				}
			}
			return this;
		}
	}
}
