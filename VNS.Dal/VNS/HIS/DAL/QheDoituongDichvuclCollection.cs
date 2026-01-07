using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000126 RID: 294
	[Serializable]
	public class QheDoituongDichvuclCollection : ActiveList<QheDoituongDichvucl, QheDoituongDichvuclCollection>
	{
		// Token: 0x06002587 RID: 9607 RVA: 0x0008CA3C File Offset: 0x0008AC3C
		public QheDoituongDichvuclCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheDoituongDichvucl qheDoituongDichvucl = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheDoituongDichvucl.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheDoituongDichvucl, null);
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
						base.Remove(qheDoituongDichvucl);
						break;
					}
				}
			}
			return this;
		}
	}
}
