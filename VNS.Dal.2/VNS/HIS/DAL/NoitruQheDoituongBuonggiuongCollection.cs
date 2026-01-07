using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000196 RID: 406
	[Serializable]
	public class NoitruQheDoituongBuonggiuongCollection : ActiveList<NoitruQheDoituongBuonggiuong, NoitruQheDoituongBuonggiuongCollection>
	{
		// Token: 0x06003716 RID: 14102 RVA: 0x000D2014 File Offset: 0x000D0214
		public NoitruQheDoituongBuonggiuongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruQheDoituongBuonggiuong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruQheDoituongBuonggiuong, null);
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
						base.Remove(noitruQheDoituongBuonggiuong);
						break;
					}
				}
			}
			return this;
		}
	}
}
