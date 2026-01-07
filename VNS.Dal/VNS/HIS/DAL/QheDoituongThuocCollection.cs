using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000132 RID: 306
	[Serializable]
	public class QheDoituongThuocCollection : ActiveList<QheDoituongThuoc, QheDoituongThuocCollection>
	{
		// Token: 0x060026B1 RID: 9905 RVA: 0x000904CC File Offset: 0x0008E6CC
		public QheDoituongThuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheDoituongThuoc qheDoituongThuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheDoituongThuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheDoituongThuoc, null);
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
						base.Remove(qheDoituongThuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
