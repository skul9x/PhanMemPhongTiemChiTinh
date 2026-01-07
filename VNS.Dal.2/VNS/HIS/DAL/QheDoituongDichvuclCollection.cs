using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AE RID: 430
	[Serializable]
	public class QheDoituongDichvuclCollection : ActiveList<QheDoituongDichvucl, QheDoituongDichvuclCollection>
	{
		// Token: 0x06003915 RID: 14613 RVA: 0x000D78F8 File Offset: 0x000D5AF8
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
