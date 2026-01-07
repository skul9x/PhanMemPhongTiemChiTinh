using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C6 RID: 454
	[Serializable]
	public class QheNhanvienQuyensudungCollection : ActiveList<QheNhanvienQuyensudung, QheNhanvienQuyensudungCollection>
	{
		// Token: 0x06003B43 RID: 15171 RVA: 0x000DE178 File Offset: 0x000DC378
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
