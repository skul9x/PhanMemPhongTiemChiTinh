using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A6 RID: 422
	[Serializable]
	public class QheDautheQloiBhytCollection : ActiveList<QheDautheQloiBhyt, QheDautheQloiBhytCollection>
	{
		// Token: 0x06003883 RID: 14467 RVA: 0x000D639C File Offset: 0x000D459C
		public QheDautheQloiBhytCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheDautheQloiBhyt qheDautheQloiBhyt = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheDautheQloiBhyt.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheDautheQloiBhyt, null);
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
						base.Remove(qheDautheQloiBhyt);
						break;
					}
				}
			}
			return this;
		}
	}
}
