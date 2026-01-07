using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000136 RID: 310
	[Serializable]
	public class QheNhanvienDanhmucCollection : ActiveList<QheNhanvienDanhmuc, QheNhanvienDanhmucCollection>
	{
		// Token: 0x06002720 RID: 10016 RVA: 0x00091C40 File Offset: 0x0008FE40
		public QheNhanvienDanhmucCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheNhanvienDanhmuc qheNhanvienDanhmuc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheNhanvienDanhmuc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheNhanvienDanhmuc, null);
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
						base.Remove(qheNhanvienDanhmuc);
						break;
					}
				}
			}
			return this;
		}
	}
}
