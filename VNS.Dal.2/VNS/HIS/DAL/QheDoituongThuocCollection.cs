using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BA RID: 442
	[Serializable]
	public class QheDoituongThuocCollection : ActiveList<QheDoituongThuoc, QheDoituongThuocCollection>
	{
		// Token: 0x06003A42 RID: 14914 RVA: 0x000DB490 File Offset: 0x000D9690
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
