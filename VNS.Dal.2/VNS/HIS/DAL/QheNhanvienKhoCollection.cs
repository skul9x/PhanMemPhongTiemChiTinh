using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C2 RID: 450
	[Serializable]
	public class QheNhanvienKhoCollection : ActiveList<QheNhanvienKho, QheNhanvienKhoCollection>
	{
		// Token: 0x06003AFA RID: 15098 RVA: 0x000DD6C4 File Offset: 0x000DB8C4
		public QheNhanvienKhoCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheNhanvienKho qheNhanvienKho = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheNhanvienKho.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheNhanvienKho, null);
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
						base.Remove(qheNhanvienKho);
						break;
					}
				}
			}
			return this;
		}
	}
}
