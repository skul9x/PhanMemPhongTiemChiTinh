using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000146 RID: 326
	[Serializable]
	public class QheThuoctuongduongCollection : ActiveList<QheThuoctuongduong, QheThuoctuongduongCollection>
	{
		// Token: 0x06002841 RID: 10305 RVA: 0x00094620 File Offset: 0x00092820
		public QheThuoctuongduongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				QheThuoctuongduong qheThuoctuongduong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = qheThuoctuongduong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(qheThuoctuongduong, null);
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
						base.Remove(qheThuoctuongduong);
						break;
					}
				}
			}
			return this;
		}
	}
}
