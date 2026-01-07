using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CA RID: 458
	[Serializable]
	public class QheNhomnhanvienQuyensudungCollection : ActiveList<QheNhomnhanvienQuyensudung, QheNhomnhanvienQuyensudungCollection>
	{
		// Token: 0x06003B8C RID: 15244 RVA: 0x000DEC30 File Offset: 0x000DCE30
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
