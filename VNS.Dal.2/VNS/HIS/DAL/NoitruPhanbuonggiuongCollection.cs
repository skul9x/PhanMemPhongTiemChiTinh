using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000186 RID: 390
	[Serializable]
	public class NoitruPhanbuonggiuongCollection : ActiveList<NoitruPhanbuonggiuong, NoitruPhanbuonggiuongCollection>
	{
		// Token: 0x060034A6 RID: 13478 RVA: 0x000C85D0 File Offset: 0x000C67D0
		public NoitruPhanbuonggiuongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruPhanbuonggiuong noitruPhanbuonggiuong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruPhanbuonggiuong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruPhanbuonggiuong, null);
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
						base.Remove(noitruPhanbuonggiuong);
						break;
					}
				}
			}
			return this;
		}
	}
}
