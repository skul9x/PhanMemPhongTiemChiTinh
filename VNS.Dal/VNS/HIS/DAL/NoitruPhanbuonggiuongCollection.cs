using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FE RID: 254
	[Serializable]
	public class NoitruPhanbuonggiuongCollection : ActiveList<NoitruPhanbuonggiuong, NoitruPhanbuonggiuongCollection>
	{
		// Token: 0x06002121 RID: 8481 RVA: 0x0007DA1C File Offset: 0x0007BC1C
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
