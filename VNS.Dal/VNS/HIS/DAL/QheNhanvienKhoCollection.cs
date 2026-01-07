using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013A RID: 314
	[Serializable]
	public class QheNhanvienKhoCollection : ActiveList<QheNhanvienKho, QheNhanvienKhoCollection>
	{
		// Token: 0x06002769 RID: 10089 RVA: 0x00092700 File Offset: 0x00090900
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
