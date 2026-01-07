using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017E RID: 382
	[Serializable]
	public class NoitruGiabuonggiuongCollection : ActiveList<NoitruGiabuonggiuong, NoitruGiabuonggiuongCollection>
	{
		// Token: 0x06003395 RID: 13205 RVA: 0x000C45C4 File Offset: 0x000C27C4
		public NoitruGiabuonggiuongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruGiabuonggiuong noitruGiabuonggiuong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruGiabuonggiuong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruGiabuonggiuong, null);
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
						base.Remove(noitruGiabuonggiuong);
						break;
					}
				}
			}
			return this;
		}
	}
}
